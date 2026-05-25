param(
    [string]$CorePath = "Game/Core"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $CorePath)) {
    Write-Error "Core path does not exist: $CorePath"
    exit 1
}

$forbiddenPatterns = @(
    "extends Node",
    "extends Node2D",
    "extends Node3D",
    "extends Control",
    "extends CanvasLayer",
    "extends Area2D",
    "extends Area3D",
    "extends CharacterBody",
    "extends RigidBody",
    "extends StaticBody",
    "extends Resource",
    "SceneTree",
    "PackedScene",
    "MultiplayerAPI",
    "MultiplayerSynchronizer",
    "ENetMultiplayerPeer",
    "get_node(",
    "@onready",
    "Input.",
    "RenderingServer",
    "AudioServer",
    "PhysicsServer",
    "using Godot",
    ": Node",
    ": Control",
    "PackedScene",
    "SceneTree",
    "MultiplayerApi"
)

$files = Get-ChildItem -LiteralPath $CorePath -Recurse -File -Include *.gd,*.cs

foreach ($pattern in $forbiddenPatterns) {
    # Core 层必须保持纯规则，不依赖 Godot 场景树、节点、UI、网络或表现 API。
    $matches = $files | Select-String -Pattern $pattern -SimpleMatch
    if ($matches) {
        Write-Host "Game.Core forbidden reference: $pattern" -ForegroundColor Red
        $matches | ForEach-Object {
            Write-Host ("{0}:{1}: {2}" -f $_.Path, $_.LineNumber, $_.Line.Trim())
        }
        exit 1
    }
}

Write-Host "Core boundary check passed: no forbidden Godot scene/network/presentation references found."
