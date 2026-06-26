#!/usr/bin/env python3
"""Normalize project audio assets with ffmpeg loudnorm.

The script performs a measured two-pass loudness normalization for every audio
file under assets/audio. It writes backups under tmp/, rewrites the source audio
files in place, and emits JSON/Markdown reports for review.
"""

from __future__ import annotations

import argparse
import datetime as dt
import json
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path


TARGETS = {
    "music": {"I": -23.0, "LRA": 11.0, "TP": -1.5},
    "sfx": {"I": -18.0, "LRA": 7.0, "TP": -1.0},
    "ui": {"I": -20.0, "LRA": 5.0, "TP": -1.0},
}

FALLBACK_TRUE_PEAKS = {
    "music": -3.0,
    "sfx": -1.0,
    "ui": -6.0,
}

AUDIO_EXTENSIONS = {".wav", ".ogg", ".mp3"}
REPORT_COLUMNS = [
    "path",
    "category",
    "target_i",
    "before_i",
    "after_i",
    "before_tp",
    "after_tp",
    "target_offset",
]


def run(command: list[str]) -> subprocess.CompletedProcess[str]:
    return subprocess.run(
        command,
        check=False,
        encoding="utf-8",
        errors="replace",
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
    )


def require_tool(path: str, label: str) -> str:
    result = run([path, "-version"])
    if result.returncode != 0:
        raise RuntimeError(f"{label} is not runnable: {path}\n{result.stderr}")
    return path


def collect_audio_files(root: Path) -> list[Path]:
    return sorted(
        path
        for path in root.rglob("*")
        if path.is_file() and path.suffix.lower() in AUDIO_EXTENSIONS
    )


def category_for(path: Path) -> str:
    normalized = path.as_posix().lower()
    if "/sfx/ui/" in normalized:
        return "ui"
    if "/music/" in normalized:
        return "music"
    return "sfx"


def extract_loudnorm_json(stderr: str) -> dict[str, str]:
    matches = re.findall(r"\{\s*\"input_i\".*?\}", stderr, flags=re.S)
    if not matches:
        raise RuntimeError(f"Could not parse loudnorm JSON from ffmpeg output:\n{stderr}")
    return json.loads(matches[-1])


def loudnorm_filter(target: dict[str, float], measured: dict[str, str] | None = None) -> str:
    parts = [
        f"I={target['I']}",
        f"LRA={target['LRA']}",
        f"TP={target['TP']}",
    ]
    if measured is not None:
        parts.extend(
            [
                f"measured_I={measured['input_i']}",
                f"measured_LRA={measured['input_lra']}",
                f"measured_TP={measured['input_tp']}",
                f"measured_thresh={measured['input_thresh']}",
                f"offset={measured['target_offset']}",
                "linear=true",
            ]
        )
    parts.append("print_format=json")
    return "loudnorm=" + ":".join(parts)


def analyze(ffmpeg: str, file_path: Path, target: dict[str, float]) -> dict[str, str]:
    result = run(
        [
            ffmpeg,
            "-hide_banner",
            "-nostats",
            "-i",
            str(file_path),
            "-af",
            loudnorm_filter(target),
            "-f",
            "null",
            "-",
        ]
    )
    if result.returncode != 0:
        raise RuntimeError(f"ffmpeg analyze failed for {file_path}\n{result.stderr}")
    return extract_loudnorm_json(result.stderr)


def probe_stream(ffprobe: str, file_path: Path) -> dict[str, object]:
    result = run(
        [
            ffprobe,
            "-v",
            "error",
            "-select_streams",
            "a:0",
            "-show_entries",
            "stream=sample_rate,channels,codec_name",
            "-of",
            "json",
            str(file_path),
        ]
    )
    if result.returncode != 0:
        raise RuntimeError(f"ffprobe failed for {file_path}\n{result.stderr}")
    data = json.loads(result.stdout)
    streams = data.get("streams") or []
    if not streams:
        raise RuntimeError(f"No audio stream found in {file_path}")
    stream = streams[0]
    return {
        "sample_rate": int(stream["sample_rate"]),
        "channels": int(stream["channels"]),
        "codec_name": stream.get("codec_name", ""),
    }


def encode_args(file_path: Path) -> list[str]:
    suffix = file_path.suffix.lower()
    if suffix == ".wav":
        return ["-c:a", "pcm_s16le"]
    if suffix == ".ogg":
        return ["-c:a", "libvorbis", "-q:a", "4"]
    if suffix == ".mp3":
        return ["-c:a", "libmp3lame", "-q:a", "2"]
    raise ValueError(f"Unsupported audio extension: {file_path}")


def normalize(
    ffmpeg: str,
    source: Path,
    output: Path,
    target: dict[str, float],
    measured: dict[str, str],
    stream: dict[str, object],
) -> dict[str, str]:
    command = [
        ffmpeg,
        "-y",
        "-hide_banner",
        "-nostats",
        "-i",
        str(source),
        "-af",
        loudnorm_filter(target, measured),
        "-ar",
        str(stream["sample_rate"]),
        "-ac",
        str(stream["channels"]),
        *encode_args(source),
        str(output),
    ]
    result = run(command)
    if result.returncode != 0:
        raise RuntimeError(f"ffmpeg normalize failed for {source}\n{result.stderr}")
    return extract_loudnorm_json(result.stderr)


def parse_float(value: object) -> float | None:
    try:
        parsed = float(value)
        if parsed in (float("inf"), float("-inf")):
            return None
        return parsed
    except (TypeError, ValueError):
        return None


def is_finite_measurement(value: object) -> bool:
    return parse_float(value) is not None


def peak_gain_db(category: str, measured: dict[str, str]) -> float:
    measured_peak = parse_float(measured.get("input_tp"))
    if measured_peak is None:
        return 0.0
    gain = FALLBACK_TRUE_PEAKS[category] - measured_peak
    return max(-12.0, min(6.0, gain))


def peak_filter(gain_db: float) -> str:
    return f"volume={gain_db:.4f}dB"


def normalize_with_peak_fallback(
    ffmpeg: str,
    source: Path,
    output: Path,
    category: str,
    measured: dict[str, str],
    stream: dict[str, object],
) -> dict[str, object]:
    gain_db = peak_gain_db(category, measured)
    command = [
        ffmpeg,
        "-y",
        "-hide_banner",
        "-nostats",
        "-i",
        str(source),
        "-af",
        peak_filter(gain_db),
        "-ar",
        str(stream["sample_rate"]),
        "-ac",
        str(stream["channels"]),
        *encode_args(source),
        str(output),
    ]
    result = run(command)
    if result.returncode != 0:
        raise RuntimeError(f"ffmpeg peak fallback failed for {source}\n{result.stderr}")
    return {
        "mode": "peak_fallback",
        "gain_db": gain_db,
        "target_true_peak": FALLBACK_TRUE_PEAKS[category],
    }


def format_number(value: object) -> str:
    parsed = parse_float(value)
    if parsed is None:
        return str(value)
    return f"{parsed:.2f}"


def write_reports(
    json_report: Path,
    markdown_report: Path,
    rows: list[dict[str, object]],
    backup_root: Path,
) -> None:
    json_report.parent.mkdir(parents=True, exist_ok=True)
    markdown_report.parent.mkdir(parents=True, exist_ok=True)
    payload = {
        "generated_at": dt.datetime.now(dt.timezone.utc).isoformat(),
        "targets": TARGETS,
        "backup_root": backup_root.as_posix(),
        "items": rows,
    }
    json_report.write_text(json.dumps(payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    lines = [
        "# Audio Loudness Normalization Report",
        "",
        "Generated by `scripts/normalize_audio_loudness.py`.",
        "",
        "Targets:",
        "",
        "| Category | Integrated loudness | Loudness range | True peak |",
        "|---|---:|---:|---:|",
    ]
    for category, target in TARGETS.items():
        lines.append(f"| {category} | {target['I']:.1f} LUFS | {target['LRA']:.1f} LU | {target['TP']:.1f} dBTP |")

    lines.extend(
        [
            "",
            f"Original file backup: `{backup_root.as_posix()}`",
            "",
            "| Path | Category | Before I | After I | Before TP | After TP | Applied offset |",
            "|---|---|---:|---:|---:|---:|---:|",
        ]
    )
    for row in rows:
        before = row["before"]
        after = row["after"]
        lines.append(
            "| "
            + " | ".join(
                [
                    f"`{row['path']}`",
                    str(row["category"]),
                    format_number(before.get("input_i")),
                    format_number(after.get("input_i")),
                    format_number(before.get("input_tp")),
                    format_number(after.get("input_tp")),
                    format_number(before.get("target_offset")),
                ]
            )
            + " |"
        )
    markdown_report.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--ffmpeg", default=os.environ.get("FFMPEG", "ffmpeg"))
    parser.add_argument("--ffprobe", default=os.environ.get("FFPROBE", "ffprobe"))
    parser.add_argument("--audio-root", default="assets/audio")
    parser.add_argument("--dry-run", action="store_true")
    parser.add_argument("--timestamp", default=dt.datetime.now().strftime("%Y%m%d-%H%M%S"))
    args = parser.parse_args()

    repo_root = Path.cwd()
    audio_root = (repo_root / args.audio_root).resolve()
    if not audio_root.exists():
        raise RuntimeError(f"Audio root does not exist: {audio_root}")

    ffmpeg = require_tool(args.ffmpeg, "ffmpeg")
    ffprobe = require_tool(args.ffprobe, "ffprobe")

    backup_root = repo_root / "tmp" / "audio_loudness_backup" / args.timestamp
    work_root = repo_root / "tmp" / "audio_loudness_work" / args.timestamp
    report_root = repo_root / "tmp" / "audio_loudness_reports"
    json_report = report_root / f"{args.timestamp}.json"
    markdown_report = repo_root / "docs" / "production" / "AUDIO_LOUDNESS_REPORT.md"
    (repo_root / "tmp").mkdir(exist_ok=True)
    (repo_root / "tmp" / ".gdignore").write_text("", encoding="utf-8")

    files = collect_audio_files(audio_root)
    if not files:
        raise RuntimeError(f"No audio files found under {audio_root}")

    rows: list[dict[str, object]] = []
    for index, file_path in enumerate(files, start=1):
        rel_path = file_path.relative_to(repo_root).as_posix()
        category = category_for(file_path)
        target = TARGETS[category]
        print(f"[{index}/{len(files)}] {category}: {rel_path}", flush=True)

        stream = probe_stream(ffprobe, file_path)
        before = analyze(ffmpeg, file_path, target)
        after = before
        normalized_stats: dict[str, object] | None = None

        if not args.dry_run:
            backup_path = backup_root / file_path.relative_to(repo_root)
            backup_path.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(file_path, backup_path)

            output_path = work_root / file_path.relative_to(repo_root)
            output_path.parent.mkdir(parents=True, exist_ok=True)
            if is_finite_measurement(before.get("input_i")) and is_finite_measurement(before.get("target_offset")):
                normalized_stats = normalize(ffmpeg, file_path, output_path, target, before, stream)
            else:
                normalized_stats = normalize_with_peak_fallback(
                    ffmpeg,
                    file_path,
                    output_path,
                    category,
                    before,
                    stream,
                )
            shutil.copy2(output_path, file_path)
            after = analyze(ffmpeg, file_path, target)

        row = {
            "path": rel_path,
            "category": category,
            "target": target,
            "stream": stream,
            "before": before,
            "normalization_pass": normalized_stats,
            "after": after,
        }
        rows.append(row)

    if not args.dry_run:
        write_reports(json_report, markdown_report, rows, backup_root)
        print(f"JSON report: {json_report.relative_to(repo_root).as_posix()}")
        print(f"Markdown report: {markdown_report.relative_to(repo_root).as_posix()}")
        print(f"Backup root: {backup_root.relative_to(repo_root).as_posix()}")
    else:
        write_reports(json_report, report_root / f"{args.timestamp}.dry-run.md", rows, backup_root)
        print(f"Dry-run report: {json_report.relative_to(repo_root).as_posix()}")

    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        raise SystemExit(1)
