param(
    [string]$GodotExe = $env:GODOT_EXE,
    [string]$ProjectPath = (Resolve-Path ".").Path,
    [string]$Preset = "Windows Desktop",
    [string]$OutputPath = "build\Windows\[PROJECT_NAME].exe",
    [string]$LogPath = "Logs\GodotWindowsExport.log"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($GodotExe) -or -not (Test-Path -LiteralPath $GodotExe)) {
    throw "Godot executable not found. Set GODOT_EXE or pass -GodotExe."
}

if (-not (Test-Path -LiteralPath (Join-Path $ProjectPath "project.godot"))) {
    throw "project.godot not found under ProjectPath: $ProjectPath"
}

New-Item -ItemType Directory -Force -Path (Split-Path -Path $OutputPath -Parent) | Out-Null
New-Item -ItemType Directory -Force -Path (Split-Path -Path $LogPath -Parent) | Out-Null

$args = @(
    "--headless",
    "--path", $ProjectPath,
    "--export-release", $Preset,
    $OutputPath
)

$process = Start-Process -FilePath $GodotExe -ArgumentList $args -Wait -PassThru -WindowStyle Hidden -RedirectStandardOutput $LogPath -RedirectStandardError "$LogPath.err"

if ($process.ExitCode -ne 0) {
    throw "Godot export failed with exit code $($process.ExitCode). See $LogPath and $LogPath.err."
}

Write-Output "Godot Windows export succeeded: $OutputPath"

