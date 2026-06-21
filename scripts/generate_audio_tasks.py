#!/usr/bin/env python3
"""Generate local placeholder WAV assets for docs/production/AUDIO_TASKS.md.

The sounds are intentionally synthetic and deterministic. They are meant to
cover the production checklist with self-made, license-clear assets that can be
replaced later by hand-authored audio without changing the planning table.
"""

from __future__ import annotations

import json
import math
import random
import struct
import wave
from dataclasses import dataclass
from pathlib import Path


SAMPLE_RATE = 22_050
ROOT = Path(__file__).resolve().parents[1]
MANIFEST_PATH = ROOT / "assets" / "audio" / "generated_audio_manifest.json"


@dataclass(frozen=True)
class AudioSpec:
    aud_id: str
    title: str
    category: str
    style: str
    path: str
    duration: float
    notes: str


SPECS = [
    AudioSpec("AUD-001", "Main menu BGM", "music", "menu", "assets/audio/music/main_menu_theme.wav", 36.0, "Cold cave title loop."),
    AudioSpec("AUD-002", "Normal combat BGM", "music", "combat", "assets/audio/music/combat_cavern_loop.wav", 72.0, "Pressure loop for shallow mine and red cavern battles."),
    AudioSpec("AUD-003", "Boss battle BGM", "music", "boss", "assets/audio/music/boss_debt_reclaim_loop.wav", 72.0, "Heavier low-frequency boss loop."),
    AudioSpec("AUD-004", "True ending trial BGM", "music", "trial", "assets/audio/music/true_trial_echo_loop.wav", 60.0, "Clearer trial loop with hollow echo."),
    AudioSpec("AUD-005", "Ending screen BGM", "music", "ending", "assets/audio/music/ending_screen_loop.wav", 45.0, "Short ending screen loop."),
    AudioSpec("AUD-006", "UI confirm", "ui", "ui_confirm", "assets/audio/sfx/ui/ui_confirm_gem.wav", 0.38, "Short bright confirm."),
    AudioSpec("AUD-007", "UI cancel/back", "ui", "ui_cancel", "assets/audio/sfx/ui/ui_cancel_stone.wav", 0.42, "Short darker cancel."),
    AudioSpec("AUD-008", "Draw card", "sfx", "draw_card", "assets/audio/sfx/card_draw.wav", 0.55, "Soft paper and frost swipe."),
    AudioSpec("AUD-009", "Play card generic", "sfx", "card_play", "assets/audio/sfx/card_play_generic.wav", 0.48, "Generic card release fallback."),
    AudioSpec("AUD-010", "Ice attack", "sfx", "ice_attack", "assets/audio/sfx/ice_attack.wav", 0.9, "Cold blade and ice crack."),
    AudioSpec("AUD-011", "Defense shield", "sfx", "ice_shield", "assets/audio/sfx/ice_shield.wav", 1.0, "Ice layer forming."),
    AudioSpec("AUD-012", "Reduce heat", "sfx", "heat_down", "assets/audio/sfx/heat_down.wav", 1.2, "Cold wind and temperature drop."),
    AudioSpec("AUD-013", "Draw/AP gain", "sfx", "gain", "assets/audio/sfx/draw_action_gain.wav", 0.7, "Small resource gain sparkle."),
    AudioSpec("AUD-014", "Freeze apply", "sfx", "freeze_apply", "assets/audio/sfx/freeze_apply.wav", 0.75, "Sharp freezing chime."),
    AudioSpec("AUD-015", "Freeze shatter", "sfx", "freeze_shatter", "assets/audio/sfx/freeze_shatter.wav", 0.8, "Ice breaking apart."),
    AudioSpec("AUD-016", "Player hurt", "sfx", "player_hurt", "assets/audio/sfx/player_hurt.wav", 0.55, "Short non-gory impact."),
    AudioSpec("AUD-017", "Enemy hurt", "sfx", "enemy_hurt", "assets/audio/sfx/enemy_hurt.wav", 0.5, "Generic enemy impact."),
    AudioSpec("AUD-018", "Enemy death", "sfx", "enemy_death", "assets/audio/sfx/enemy_death.wav", 1.1, "Enemy collapse and low fade."),
    AudioSpec("AUD-019", "Heat rise prompt", "sfx", "heat_rise", "assets/audio/sfx/heat_rise.wav", 1.0, "Rising low heat wave."),
    AudioSpec("AUD-020", "High heat warning", "sfx", "heat_warning", "assets/audio/sfx/heat_high_warning.wav", 1.25, "Urgent heat danger warning."),
    AudioSpec("AUD-021", "P key low hum", "sfx", "p_hum", "assets/audio/sfx/p_key_low_hum.wav", 5.0, "Core atmosphere hum."),
    AudioSpec("AUD-022", "P key heartbeat", "sfx", "p_heartbeat", "assets/audio/sfx/p_key_heartbeat.wav", 3.4, "Two intensity heartbeat pattern."),
    AudioSpec("AUD-023", "Touch it moment", "sfx", "touch_it", "assets/audio/sfx/touch_it_moment.wav", 1.25, "Pause hit and heavier heartbeat."),
    AudioSpec("AUD-024", "Dark card play", "sfx", "dark_card", "assets/audio/sfx/dark_card_play.wav", 1.0, "Low magma-like card release."),
    AudioSpec("AUD-025", "Heart mark gain", "sfx", "heart_mark", "assets/audio/sfx/heart_mark_gain.wav", 1.1, "Cost mark being burned in."),
    AudioSpec("AUD-026", "Restraint echo gain", "sfx", "restraint_echo", "assets/audio/sfx/restraint_echo_gain.wav", 1.3, "Clear distant echo reward."),
    AudioSpec("AUD-027", "Shop open", "sfx", "shop_open", "assets/audio/sfx/shop_open.wav", 0.75, "Cavern shop opening."),
    AudioSpec("AUD-028", "Shop buy/upgrade/delete", "sfx", "shop_buy", "assets/audio/sfx/shop_purchase_upgrade.wav", 0.68, "Shared shop transaction."),
    AudioSpec("AUD-029", "Event open", "sfx", "event_open", "assets/audio/sfx/event_open.wav", 0.9, "Short event atmosphere."),
    AudioSpec("AUD-030", "Event touch it", "sfx", "event_touch", "assets/audio/sfx/event_touch_it.wav", 1.0, "Event variant of P key touch."),
    AudioSpec("AUD-031", "Boss entrance", "sfx", "boss_enter", "assets/audio/sfx/boss_entrance.wav", 2.0, "Heavy boss reveal."),
    AudioSpec("AUD-032", "Boss reclaim trigger", "sfx", "boss_reclaim", "assets/audio/sfx/boss_reclaim_trigger.wav", 1.5, "Debt reclaim pressure."),
    AudioSpec("AUD-033", "Boss earthcore rebirth", "sfx", "boss_rebirth", "assets/audio/sfx/boss_earthcore_rebirth.wav", 2.2, "Boss first-death rebirth."),
    AudioSpec("AUD-034", "True trial turn chime", "sfx", "trial_chime", "assets/audio/sfx/true_trial_turn_chime.wav", 1.1, "Low whispering trial bell."),
    AudioSpec("AUD-035", "Death ending sting", "sfx", "death_ending", "assets/audio/sfx/ending_death_stinger.wav", 2.0, "Low fade ending sting."),
    AudioSpec("AUD-036", "Incomplete truth ending sting", "sfx", "truth_crack", "assets/audio/sfx/ending_incomplete_truth_stinger.wav", 2.1, "Crack and low truth sting."),
    AudioSpec("AUD-037", "True ending sting", "sfx", "true_ending", "assets/audio/sfx/ending_true_stinger.wav", 2.4, "Clear final echo sting."),
]


def env(index: int, total: int, attack: float, release: float) -> float:
    attack_samples = max(1, int(attack * SAMPLE_RATE))
    release_samples = max(1, int(release * SAMPLE_RATE))
    value = 1.0
    if index < attack_samples:
        value *= index / attack_samples
    remain = total - index - 1
    if remain < release_samples:
        value *= max(0.0, remain / release_samples)
    return value


def wave_value(phase: float, kind: str) -> float:
    if kind == "sine":
        return math.sin(phase)
    if kind == "triangle":
        return 2.0 / math.pi * math.asin(math.sin(phase))
    if kind == "square":
        return 1.0 if math.sin(phase) >= 0.0 else -1.0
    if kind == "saw":
        return 2.0 * ((phase / (2.0 * math.pi)) % 1.0) - 1.0
    return math.sin(phase)


def add_tone(
    buf: list[float],
    start: float,
    duration: float,
    freq: float,
    amp: float,
    *,
    kind: str = "sine",
    attack: float = 0.01,
    release: float = 0.05,
    detune: float = 0.0,
    tremolo: float = 0.0,
) -> None:
    begin = max(0, int(start * SAMPLE_RATE))
    count = max(1, int(duration * SAMPLE_RATE))
    end = min(len(buf), begin + count)
    for i in range(begin, end):
        local = i - begin
        t = local / SAMPLE_RATE
        mod = 1.0
        if tremolo > 0.0:
            mod += 0.18 * math.sin(2.0 * math.pi * tremolo * t)
        phase = 2.0 * math.pi * (freq + detune) * t
        buf[i] += amp * mod * env(local, count, attack, release) * wave_value(phase, kind)


def add_sweep(
    buf: list[float],
    start: float,
    duration: float,
    f0: float,
    f1: float,
    amp: float,
    *,
    kind: str = "sine",
    attack: float = 0.01,
    release: float = 0.08,
) -> None:
    begin = max(0, int(start * SAMPLE_RATE))
    count = max(1, int(duration * SAMPLE_RATE))
    end = min(len(buf), begin + count)
    phase = 0.0
    for i in range(begin, end):
        local = i - begin
        r = local / max(1, count - 1)
        freq = f0 + (f1 - f0) * r
        phase += 2.0 * math.pi * freq / SAMPLE_RATE
        buf[i] += amp * env(local, count, attack, release) * wave_value(phase, kind)


def add_noise(
    buf: list[float],
    rng: random.Random,
    start: float,
    duration: float,
    amp: float,
    *,
    attack: float = 0.01,
    release: float = 0.08,
    smooth: float = 0.8,
) -> None:
    begin = max(0, int(start * SAMPLE_RATE))
    count = max(1, int(duration * SAMPLE_RATE))
    end = min(len(buf), begin + count)
    state = 0.0
    for i in range(begin, end):
        local = i - begin
        state = smooth * state + (1.0 - smooth) * rng.uniform(-1.0, 1.0)
        buf[i] += amp * env(local, count, attack, release) * state


def add_click(buf: list[float], start: float, amp: float, *, freq: float = 110.0, decay: float = 0.18) -> None:
    begin = max(0, int(start * SAMPLE_RATE))
    count = max(1, int(decay * SAMPLE_RATE))
    end = min(len(buf), begin + count)
    for i in range(begin, end):
        local = i - begin
        t = local / SAMPLE_RATE
        buf[i] += amp * math.exp(-t * 18.0) * math.sin(2.0 * math.pi * freq * t)


def normalize(buf: list[float], peak: float = 0.88) -> None:
    current = max((abs(v) for v in buf), default=0.0)
    if current <= 0.00001:
        return
    scale = min(1.0, peak / current)
    for i, value in enumerate(buf):
        buf[i] = max(-0.96, min(0.96, value * scale))


def write_wav(path: Path, buf: list[float]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    normalize(buf)
    with wave.open(str(path), "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(SAMPLE_RATE)
        frames = bytearray()
        for sample in buf:
            frames.extend(struct.pack("<h", int(max(-1.0, min(1.0, sample)) * 32767)))
        wav.writeframes(frames)


def new_buffer(duration: float) -> list[float]:
    return [0.0] * int(duration * SAMPLE_RATE)


def add_chord(buf: list[float], start: float, duration: float, notes: list[float], amp: float, kind: str = "sine") -> None:
    for note in notes:
        add_tone(buf, start, duration, note, amp / max(1, len(notes)), kind=kind, attack=0.2, release=0.5, tremolo=0.18)
        add_tone(buf, start, duration, note * 2.01, amp / (max(1, len(notes)) * 2.5), kind="sine", attack=0.1, release=0.4)


def render_music(spec: AudioSpec, rng: random.Random) -> list[float]:
    buf = new_buffer(spec.duration)
    progressions = {
        "menu": [[146.8, 220.0, 293.7], [130.8, 196.0, 261.6], [164.8, 246.9, 329.6], [123.5, 185.0, 246.9]],
        "combat": [[73.4, 110.0, 146.8], [82.4, 123.5, 164.8], [69.3, 103.8, 138.6], [98.0, 146.8, 196.0]],
        "boss": [[55.0, 82.4, 110.0], [49.0, 73.4, 98.0], [61.7, 92.5, 123.5], [46.2, 69.3, 92.5]],
        "trial": [[196.0, 293.7, 392.0], [174.6, 261.6, 349.2], [220.0, 329.6, 440.0], [146.8, 220.0, 293.7]],
        "ending": [[164.8, 246.9, 329.6], [146.8, 220.0, 293.7], [196.0, 293.7, 392.0], [123.5, 196.0, 261.6]],
    }
    base = progressions[spec.style]
    bar = 6.0 if spec.style in {"menu", "ending"} else 4.0
    for idx, start in enumerate([x * bar for x in range(int(spec.duration / bar) + 1)]):
        chord = base[idx % len(base)]
        add_chord(buf, start, min(bar + 0.2, spec.duration - start), chord, 0.22 if spec.style != "boss" else 0.28, "sine")
        add_tone(buf, start, min(bar, spec.duration - start), chord[0] / 2.0, 0.18 if spec.style != "trial" else 0.1, kind="triangle", attack=0.02, release=0.25)
    for beat in [x * 2.0 for x in range(int(spec.duration / 2.0))]:
        if spec.style in {"combat", "boss"}:
            add_click(buf, beat, 0.28 if spec.style == "boss" else 0.18, freq=54.0 if spec.style == "boss" else 72.0, decay=0.32)
        if spec.style == "trial" and int(beat) % 8 == 0:
            add_sweep(buf, beat, 1.4, 520.0, 880.0, 0.09, attack=0.08, release=0.5)
    for t in [x * 3.0 + 0.8 for x in range(int(spec.duration / 3.0))]:
        if spec.style in {"menu", "trial", "ending"}:
            add_tone(buf, t, 1.2, rng.choice([660.0, 740.0, 880.0, 987.8]), 0.055, attack=0.01, release=0.9)
    add_noise(buf, rng, 0.0, spec.duration, 0.045 if spec.style != "boss" else 0.07, attack=0.8, release=1.0, smooth=0.985)
    return buf


def render_sfx(spec: AudioSpec, rng: random.Random) -> list[float]:
    buf = new_buffer(spec.duration)
    style = spec.style

    if style == "ui_confirm":
        add_tone(buf, 0.0, 0.18, 740.0, 0.34, attack=0.003, release=0.12)
        add_tone(buf, 0.09, 0.24, 1108.0, 0.25, attack=0.003, release=0.15)
    elif style == "ui_cancel":
        add_tone(buf, 0.0, 0.24, 392.0, 0.3, kind="triangle", attack=0.004, release=0.18)
        add_sweep(buf, 0.04, 0.24, 420.0, 260.0, 0.2, kind="triangle")
    elif style == "draw_card":
        add_noise(buf, rng, 0.02, 0.32, 0.28, attack=0.01, release=0.12, smooth=0.72)
        add_sweep(buf, 0.10, 0.34, 650.0, 1050.0, 0.12)
    elif style == "card_play":
        add_noise(buf, rng, 0.0, 0.18, 0.25, attack=0.002, release=0.08, smooth=0.75)
        add_click(buf, 0.16, 0.28, freq=180.0, decay=0.22)
    elif style == "ice_attack":
        add_sweep(buf, 0.0, 0.32, 1400.0, 520.0, 0.26)
        add_noise(buf, rng, 0.24, 0.38, 0.35, attack=0.002, release=0.16, smooth=0.45)
        add_tone(buf, 0.34, 0.38, 980.0, 0.18, release=0.22)
    elif style == "ice_shield":
        for offset, freq in enumerate([330.0, 440.0, 587.0, 784.0]):
            add_tone(buf, 0.08 + offset * 0.08, 0.5, freq, 0.12, attack=0.02, release=0.32)
        add_noise(buf, rng, 0.0, 0.8, 0.12, attack=0.02, release=0.35, smooth=0.92)
    elif style == "heat_down":
        add_sweep(buf, 0.0, 1.0, 760.0, 220.0, 0.22, kind="triangle", release=0.45)
        add_noise(buf, rng, 0.0, 1.1, 0.18, attack=0.03, release=0.5, smooth=0.97)
    elif style == "gain":
        add_tone(buf, 0.0, 0.35, 587.0, 0.18, release=0.25)
        add_tone(buf, 0.16, 0.42, 880.0, 0.18, release=0.25)
        add_tone(buf, 0.28, 0.35, 1174.0, 0.12, release=0.2)
    elif style == "freeze_apply":
        add_sweep(buf, 0.0, 0.26, 900.0, 1500.0, 0.24)
        add_tone(buf, 0.18, 0.45, 1320.0, 0.22, release=0.3)
        add_click(buf, 0.34, 0.18, freq=900.0, decay=0.12)
    elif style == "freeze_shatter":
        for n in range(7):
            add_click(buf, 0.08 + n * 0.045, 0.12, freq=rng.choice([620.0, 820.0, 1050.0, 1320.0]), decay=0.1)
        add_noise(buf, rng, 0.1, 0.48, 0.28, attack=0.002, release=0.18, smooth=0.35)
    elif style == "player_hurt":
        add_click(buf, 0.0, 0.45, freq=92.0, decay=0.35)
        add_sweep(buf, 0.05, 0.3, 180.0, 120.0, 0.18, kind="triangle")
    elif style == "enemy_hurt":
        add_click(buf, 0.0, 0.42, freq=132.0, decay=0.28)
        add_noise(buf, rng, 0.04, 0.28, 0.18, smooth=0.65)
    elif style == "enemy_death":
        add_click(buf, 0.0, 0.4, freq=88.0, decay=0.45)
        add_sweep(buf, 0.1, 0.8, 180.0, 55.0, 0.25, kind="triangle", release=0.35)
        add_noise(buf, rng, 0.25, 0.55, 0.12, smooth=0.8)
    elif style == "heat_rise":
        add_sweep(buf, 0.0, 0.85, 90.0, 280.0, 0.32, kind="saw", release=0.25)
        add_noise(buf, rng, 0.0, 0.9, 0.12, smooth=0.96)
    elif style == "heat_warning":
        for t in [0.0, 0.42, 0.84]:
            add_click(buf, t, 0.42, freq=84.0, decay=0.22)
            add_sweep(buf, t, 0.22, 360.0, 190.0, 0.14, kind="square")
    elif style == "p_hum":
        add_tone(buf, 0.0, spec.duration, 54.0, 0.26, kind="sine", attack=0.4, release=0.5, tremolo=0.9)
        add_tone(buf, 0.0, spec.duration, 108.0, 0.1, kind="triangle", attack=0.4, release=0.5, tremolo=0.45)
        add_noise(buf, rng, 0.0, spec.duration, 0.05, attack=0.4, release=0.5, smooth=0.99)
    elif style == "p_heartbeat":
        for t in [0.25, 0.55, 1.55, 1.82, 2.72, 2.95]:
            add_click(buf, t, 0.52 if t < 2.0 else 0.65, freq=58.0, decay=0.24)
        add_tone(buf, 0.0, spec.duration, 48.0, 0.12, attack=0.1, release=0.25)
    elif style == "touch_it":
        add_click(buf, 0.05, 0.6, freq=48.0, decay=0.42)
        add_tone(buf, 0.18, 0.5, 58.0, 0.22, attack=0.02, release=0.2)
        add_sweep(buf, 0.45, 0.62, 120.0, 42.0, 0.28, kind="saw", release=0.35)
    elif style == "dark_card":
        add_sweep(buf, 0.0, 0.75, 110.0, 56.0, 0.34, kind="saw", release=0.35)
        add_noise(buf, rng, 0.05, 0.65, 0.16, smooth=0.9)
        add_tone(buf, 0.16, 0.48, 220.0, 0.12, kind="triangle")
    elif style == "heart_mark":
        add_click(buf, 0.02, 0.52, freq=62.0, decay=0.3)
        add_sweep(buf, 0.12, 0.78, 180.0, 410.0, 0.22, kind="saw", release=0.35)
        add_tone(buf, 0.42, 0.45, 330.0, 0.1, kind="triangle")
    elif style == "restraint_echo":
        for t, freq in [(0.0, 523.0), (0.2, 784.0), (0.42, 1046.0)]:
            add_tone(buf, t, 0.85, freq, 0.13, attack=0.01, release=0.6)
        add_noise(buf, rng, 0.0, 1.0, 0.04, smooth=0.98)
    elif style == "shop_open":
        add_noise(buf, rng, 0.0, 0.42, 0.18, attack=0.004, release=0.18, smooth=0.82)
        add_tone(buf, 0.14, 0.44, 330.0, 0.15, kind="triangle", release=0.25)
    elif style == "shop_buy":
        add_tone(buf, 0.0, 0.22, 660.0, 0.18, release=0.16)
        add_tone(buf, 0.14, 0.34, 880.0, 0.17, release=0.2)
        add_click(buf, 0.34, 0.2, freq=260.0, decay=0.14)
    elif style == "event_open":
        add_sweep(buf, 0.0, 0.55, 260.0, 520.0, 0.14, kind="triangle", release=0.3)
        add_noise(buf, rng, 0.0, 0.75, 0.1, smooth=0.96)
    elif style == "event_touch":
        add_click(buf, 0.0, 0.44, freq=54.0, decay=0.32)
        add_sweep(buf, 0.18, 0.55, 220.0, 70.0, 0.22, kind="saw", release=0.28)
    elif style == "boss_enter":
        for t in [0.0, 0.48, 1.05]:
            add_click(buf, t, 0.55, freq=46.0, decay=0.42)
        add_sweep(buf, 0.25, 1.45, 72.0, 34.0, 0.34, kind="saw", release=0.5)
        add_noise(buf, rng, 0.0, 1.7, 0.18, smooth=0.95)
    elif style == "boss_reclaim":
        add_click(buf, 0.0, 0.52, freq=58.0, decay=0.3)
        add_sweep(buf, 0.18, 0.96, 280.0, 80.0, 0.25, kind="square", release=0.32)
        add_tone(buf, 0.5, 0.72, 146.0, 0.18, kind="triangle")
    elif style == "boss_rebirth":
        add_sweep(buf, 0.0, 1.15, 45.0, 130.0, 0.36, kind="saw", release=0.4)
        add_click(buf, 0.95, 0.7, freq=50.0, decay=0.5)
        add_sweep(buf, 1.05, 0.9, 180.0, 360.0, 0.22, kind="triangle", release=0.45)
    elif style == "trial_chime":
        add_tone(buf, 0.0, 0.85, 392.0, 0.16, release=0.6)
        add_tone(buf, 0.1, 0.85, 784.0, 0.1, release=0.55)
        add_noise(buf, rng, 0.2, 0.7, 0.04, smooth=0.98)
    elif style == "death_ending":
        add_click(buf, 0.0, 0.45, freq=50.0, decay=0.45)
        add_sweep(buf, 0.22, 1.45, 160.0, 35.0, 0.28, kind="triangle", release=0.65)
    elif style == "truth_crack":
        add_noise(buf, rng, 0.0, 0.45, 0.28, attack=0.002, release=0.2, smooth=0.5)
        add_sweep(buf, 0.38, 1.25, 220.0, 82.0, 0.22, kind="triangle", release=0.55)
        add_tone(buf, 1.0, 0.7, 440.0, 0.08, release=0.45)
    elif style == "true_ending":
        for t, freq in [(0.0, 523.0), (0.22, 784.0), (0.5, 1046.0), (0.85, 1318.0)]:
            add_tone(buf, t, 1.2, freq, 0.12, attack=0.02, release=0.8)
        add_noise(buf, rng, 0.0, 1.8, 0.035, smooth=0.99)
    else:
        add_tone(buf, 0.0, spec.duration, 440.0, 0.2)

    return buf


def render(spec: AudioSpec) -> list[float]:
    rng = random.Random(spec.aud_id)
    if spec.category == "music":
        return render_music(spec, rng)
    return render_sfx(spec, rng)


def write_manifest() -> None:
    MANIFEST_PATH.parent.mkdir(parents=True, exist_ok=True)
    data = {
        "generated_by": "scripts/generate_audio_tasks.py",
        "sample_rate_hz": SAMPLE_RATE,
        "format": "16-bit mono PCM WAV",
        "source": "Programmatic self-made placeholder audio for docs/production/AUDIO_TASKS.md.",
        "items": [
            {
                "id": spec.aud_id,
                "title": spec.title,
                "category": spec.category,
                "style": spec.style,
                "path": spec.path.replace("\\", "/"),
                "duration_seconds": spec.duration,
                "notes": spec.notes,
            }
            for spec in SPECS
        ],
    }
    MANIFEST_PATH.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def main() -> None:
    for spec in SPECS:
        output = ROOT / spec.path
        write_wav(output, render(spec))
        print(f"{spec.aud_id} {output.relative_to(ROOT)}")
    write_manifest()
    print(f"manifest {MANIFEST_PATH.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
