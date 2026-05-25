param(
    [string]$ProjectPath = (Resolve-Path ".").Path
)

$resolvedProject = (Resolve-Path -LiteralPath $ProjectPath).Path
$projectFile = Join-Path $resolvedProject "project.godot"
$godotProcesses = Get-Process godot* -ErrorAction SilentlyContinue

if (-not (Test-Path -LiteralPath $projectFile)) {
    [Console]::Error.WriteLine("project.godot not found: $resolvedProject")
    exit 1
}

if ($godotProcesses) {
    $processList = $godotProcesses | ForEach-Object {
        $path = if ($_.Path) { $_.Path } else { "<unknown path>" }
        "PID $($_.Id): $path"
    }

    Write-Warning "Godot process is running. If it has this project open, close it before export or headless validation if the project reports file-lock issues."
    $processList | ForEach-Object { Write-Warning $_ }
}

Write-Output "Godot project is available: $resolvedProject"
