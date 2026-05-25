param(
    [string]$ProjectPath = (Resolve-Path ".").Path
)

$resolvedProject = (Resolve-Path -LiteralPath $ProjectPath).Path
$lockFile = Join-Path $resolvedProject "Temp\UnityLockfile"
$unityProcesses = Get-Process Unity -ErrorAction SilentlyContinue

if (Test-Path -LiteralPath $lockFile) {
    [Console]::Error.WriteLine("Unity project appears to be open already: $resolvedProject. Close the existing Editor before running batchmode tests.")
    exit 2
}

if ($unityProcesses) {
    $processList = $unityProcesses | ForEach-Object {
        $path = if ($_.Path) { $_.Path } else { "<unknown path>" }
        "PID $($_.Id): $path"
    }

    Write-Warning "Unity process is running. If it has this project open, batchmode will fail."
    $processList | ForEach-Object { Write-Warning $_ }
}

Write-Output "Unity project is available for batchmode: $resolvedProject"
