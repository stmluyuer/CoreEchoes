param(
    [ValidateSet("debug", "release")]
    [string]$Mode = "debug",

    [string]$Preset = "Windows Desktop",

    [string]$ProjectPath = (Join-Path $PSScriptRoot ".."),

    [string]$OutputRoot = "exports/windows",

    [string]$AppName = "CoreEchoes",

    [string]$Godot = $env:GODOT_BIN,

    [switch]$SkipBuildSolutions,

    [switch]$ResolveGodotOnly
)

$ErrorActionPreference = "Stop"

$DefaultGodotCandidates = @(
    "L:\Godot\Godot_v4.6.3\Godot_v4.6.3-stable_mono_win64_console.exe",
    "L:\Godot\Godot_v4.6.3\Godot_v4.6.3-stable_mono_win64.exe"
)

function Stop-Script {
    param(
        [string]$Message,
        [int]$ExitCode = 1
    )

    [Console]::Error.WriteLine($Message.Trim())
    exit $ExitCode
}

function Invoke-CheckedCommand {
    param(
        [string]$FilePath,
        [string[]]$Arguments,
        [string]$FailureMessage
    )

    & $FilePath @Arguments
    if ($LASTEXITCODE -ne 0) {
        Stop-Script -Message "$FailureMessage ExitCode=$LASTEXITCODE" -ExitCode $LASTEXITCODE
    }
}

function Resolve-GodotExecutable {
    param(
        [string]$Candidate,
        [string]$ProjectFullPath,
        [string[]]$FallbackCandidates = @()
    )

    if (-not [string]::IsNullOrWhiteSpace($Candidate)) {
        if (Test-Path -LiteralPath $Candidate -PathType Leaf) {
            return (Resolve-Path -LiteralPath $Candidate).Path
        }

        $command = Get-Command $Candidate -ErrorAction SilentlyContinue
        if ($null -ne $command) {
            return $command.Source
        }

        Stop-Script -Message @"
Godot executable was not found: $Candidate

Pass the Godot executable path:
  .\build-windows.bat -Mode debug -Godot "D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64.exe"

Or set it for this PowerShell session:
  `$env:GODOT_BIN = "D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64.exe"
  .\build-windows.bat -Mode debug
"@
    }

    foreach ($commandName in @("godot", "godot.exe")) {
        $command = Get-Command $commandName -ErrorAction SilentlyContinue
        if ($null -ne $command) {
            return $command.Source
        }
    }

    $toolsDir = Join-Path $ProjectFullPath "tools"
    if (Test-Path -LiteralPath $toolsDir -PathType Container) {
        $localGodot = Get-ChildItem -LiteralPath $toolsDir -Recurse -File -Include "godot.exe", "godot*.exe", "Godot*.exe" |
            Sort-Object FullName |
            Select-Object -First 1

        if ($null -ne $localGodot) {
            return $localGodot.FullName
        }
    }

    foreach ($fallbackCandidate in $FallbackCandidates) {
        if (Test-Path -LiteralPath $fallbackCandidate -PathType Leaf) {
            return (Resolve-Path -LiteralPath $fallbackCandidate).Path
        }
    }

    Stop-Script -Message @"
Godot executable was not found.

Fix it with one of these options:
  1. Pass the executable path:
     .\build-windows.bat -Mode debug -Godot "D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64.exe"

  2. Set GODOT_BIN for this PowerShell session:
     `$env:GODOT_BIN = "D:\Tools\Godot\Godot_v4.6.3-stable_mono_win64.exe"
     .\build-windows.bat -Mode debug

  3. Put Godot in the project tools folder:
     tools\godot.exe

  4. Add Godot to PATH as godot.exe

  5. Update the fallback paths in scripts\export-windows.ps1
"@
}

$ProjectFullPath = (Resolve-Path -LiteralPath $ProjectPath).Path
$Godot = Resolve-GodotExecutable -Candidate $Godot -ProjectFullPath $ProjectFullPath -FallbackCandidates $DefaultGodotCandidates

if ($ResolveGodotOnly) {
    Write-Host "Godot: $Godot"
    exit 0
}

$OutputDir = Join-Path $ProjectFullPath (Join-Path $OutputRoot $Mode)
$OutputExe = Join-Path $OutputDir "$AppName.exe"

New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

Write-Host "Project: $ProjectFullPath"
Write-Host "Godot: $Godot"
Write-Host "Preset: $Preset"
Write-Host "Mode: $Mode"
Write-Host "Output: $OutputExe"

if (-not $SkipBuildSolutions) {
    Write-Host "Building C# solution..."
    Invoke-CheckedCommand `
        -FilePath $Godot `
        -Arguments @("--headless", "--path", $ProjectFullPath, "--build-solutions", "--quit") `
        -FailureMessage "Godot C# build failed."
}

$ExportFlag = if ($Mode -eq "debug") { "--export-debug" } else { "--export-release" }

Write-Host "Exporting Windows $Mode build..."
Invoke-CheckedCommand `
    -FilePath $Godot `
    -Arguments @("--headless", "--path", $ProjectFullPath, $ExportFlag, $Preset, $OutputExe) `
    -FailureMessage "Godot export failed."

Write-Host "Done: $OutputExe"
