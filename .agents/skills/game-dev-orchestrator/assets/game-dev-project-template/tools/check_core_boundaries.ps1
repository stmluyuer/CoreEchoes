param(
    [string]$CorePath = "Assets/_Project/Scripts/Core"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $CorePath)) {
    Write-Error "Core path does not exist: $CorePath"
    exit 1
}

$forbiddenPatterns = @(
    "UnityEngine",
    "Unity.Netcode",
    "Unity.Networking.Transport"
)

$files = Get-ChildItem -LiteralPath $CorePath -Recurse -File -Include *.cs

foreach ($pattern in $forbiddenPatterns) {
    # Core 层必须保持纯 C#，不能引用 Unity、NGO 或 Transport。
    $matches = $files | Select-String -Pattern $pattern -SimpleMatch
    if ($matches) {
        Write-Host "Game.Core forbidden reference: $pattern" -ForegroundColor Red
        $matches | ForEach-Object {
            Write-Host ("{0}:{1}: {2}" -f $_.Path, $_.LineNumber, $_.Line.Trim())
        }
        exit 1
    }
}

Write-Host "Core boundary check passed: no Unity / Netcode / Transport references found."
