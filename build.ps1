param(
    [string]$Configuration = "Release",
    [string]$BarotraumaDir = "",
    [switch]$NoDeploy
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot

function Find-BarotraumaDir {
    param([string]$ExplicitPath)

    $candidates = [System.Collections.Generic.List[string]]::new()
    if ($ExplicitPath) { $candidates.Add($ExplicitPath) }
    if ($env:BAROTRAUMA_DIR) { $candidates.Add($env:BAROTRAUMA_DIR) }

    $steamRoots = @()
    $steamPath = (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
    if ($steamPath) { $steamRoots += $steamPath }
    $installPath = (Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam' -ErrorAction SilentlyContinue).InstallPath
    if ($installPath) { $steamRoots += $installPath }
    $steamRoots += 'C:\Program Files (x86)\Steam'

    foreach ($steamRoot in $steamRoots | Select-Object -Unique) {
        if (-not (Test-Path -LiteralPath $steamRoot)) { continue }

        $candidates.Add((Join-Path $steamRoot 'steamapps\common\Barotrauma'))

        $libraryFile = Join-Path $steamRoot 'steamapps\libraryfolders.vdf'
        if (Test-Path -LiteralPath $libraryFile) {
            foreach ($line in Get-Content -LiteralPath $libraryFile) {
                if ($line -match '^\s*"path"\s+"(.+)"\s*$') {
                    $libraryRoot = $Matches[1].Replace('\\', '\')
                    $candidates.Add((Join-Path $libraryRoot 'steamapps\common\Barotrauma'))
                }
            }
        }
    }

    foreach ($candidate in $candidates | Select-Object -Unique) {
        $hasGameAssembly =
            (Test-Path -LiteralPath (Join-Path $candidate 'Barotrauma.exe')) -or
            (Test-Path -LiteralPath (Join-Path $candidate 'Barotrauma.dll'))
        if ($hasGameAssembly) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }

    throw "Barotrauma installation was not found. Pass -BarotraumaDir with the game directory."
}

$BarotraumaDir = Find-BarotraumaDir -ExplicitPath $BarotraumaDir
Write-Host "Barotrauma: $BarotraumaDir"

$projects = @(
    (Join-Path $root "WindowsClient.csproj"),
    (Join-Path $root "WindowsServer.csproj"),
    (Join-Path $root "LinuxClient.csproj"),
    (Join-Path $root "LinuxServer.csproj"),
    (Join-Path $root "MacClient.csproj"),
    (Join-Path $root "MacServer.csproj")
)

foreach ($project in $projects) {
    $arguments = @(
        "build",
        $project,
        "-c", $Configuration,
        "-p:Platform=AnyCPU",
        "/p:BarotraumaDir=$BarotraumaDir"
    )

    if (-not $NoDeploy) {
        $arguments += "/p:DeployToGame=true"
    }

    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed for $project"
    }
}

$packageDir = Join-Path $root "artifacts/Better Singularity Reactor Automatic Control"
$zipPath = Join-Path $root "artifacts/Better Singularity Reactor Automatic Control.zip"

if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

Compress-Archive -Path $packageDir -DestinationPath $zipPath -CompressionLevel Optimal

Write-Host ""
Write-Host "Mod package: $packageDir"
Write-Host "Zip archive: $zipPath"
