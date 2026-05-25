param(
    [string]$UnityExe = $env:UNITY_EXE,
    [string]$ProjectPath = (Resolve-Path ".").Path,
    [string]$BuildMethod = "[NAMESPACE].Editor.BuildWindowsPlayer",
    [string]$OutputPath = "build\Windows\[PROJECT_NAME].exe",
    [string]$LogPath = "Logs\WindowsBuild.log"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($UnityExe) -or -not (Test-Path -LiteralPath $UnityExe)) {
    throw "Unity executable not found. Set UNITY_EXE or pass -UnityExe."
}

New-Item -ItemType Directory -Force -Path (Split-Path -Path $OutputPath -Parent) | Out-Null
New-Item -ItemType Directory -Force -Path (Split-Path -Path $LogPath -Parent) | Out-Null

$args = @(
    "-batchmode",
    "-quit",
    "-nographics",
    "-projectPath", $ProjectPath,
    "-executeMethod", $BuildMethod,
    "-buildOutput", $OutputPath,
    "-logFile", $LogPath
)

$process = Start-Process -FilePath $UnityExe -ArgumentList $args -Wait -PassThru -WindowStyle Hidden

if ($process.ExitCode -ne 0) {
    throw "Unity build failed with exit code $($process.ExitCode). See $LogPath."
}

Write-Output "Windows build succeeded: $OutputPath"

