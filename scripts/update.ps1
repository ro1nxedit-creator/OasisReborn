<#
.SYNOPSIS
    Updates an OasisReborn install to the latest build, downloading only the files that changed.

.DESCRIPTION
    Compares the local manifest.json with the one of the latest build and:
      - downloads OasisReborn-update.zip (small: only the changed files) when the local build is the
        previous one,
      - downloads the full OasisReborn-win-x64.zip when the local build is older than that.

    The User folder (settings, accounts) is never touched.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File update.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File update.ps1 -InstallPath "C:\Games\OasisReborn"
#>
param(
    [string]$InstallPath,
    [string]$Repository = "ro1nxedit-creator/OasisReborn",
    [string]$Tag = "latest"
)

$ErrorActionPreference = "Stop"

if (-not $InstallPath) {
    $InstallPath = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$InstallPath = (Resolve-Path -LiteralPath $InstallPath).Path
$releaseUrl = "https://github.com/$Repository/releases/download/$Tag"

if (Get-Process -Name "OasisReborn.App" -ErrorAction SilentlyContinue) {
    throw "Close OasisReborn first, then run the update again."
}

$localManifestPath = Join-Path $InstallPath "manifest.json"
$localVersion = $null
if (Test-Path -LiteralPath $localManifestPath -PathType Leaf) {
    $localVersion = (Get-Content -LiteralPath $localManifestPath -Raw | ConvertFrom-Json).version
}

Write-Host "[Update] Installed build: $localVersion"

$temporaryPath = Join-Path ([System.IO.Path]::GetTempPath()) ("oasisreborn-update-" + [guid]::NewGuid())
[System.IO.Directory]::CreateDirectory($temporaryPath) | Out-Null

try {
    $remoteManifestPath = Join-Path $temporaryPath "manifest.json"
    Invoke-WebRequest -UseBasicParsing -Uri "$releaseUrl/manifest.json" -OutFile $remoteManifestPath
    $remoteManifest = Get-Content -LiteralPath $remoteManifestPath -Raw | ConvertFrom-Json

    if ($localVersion -eq $remoteManifest.version) {
        Write-Host "[Update] Already up to date ($localVersion)."
        return
    }

    Write-Host "[Update] New build available: $($remoteManifest.version)"

    $applied = $false
    $updateZip = Join-Path $temporaryPath "OasisReborn-update.zip"

    try {
        Invoke-WebRequest -UseBasicParsing -Uri "$releaseUrl/OasisReborn-update.zip" -OutFile $updateZip
    } catch {
        Write-Host "[Update] No incremental package for this build."
    }

    if (Test-Path -LiteralPath $updateZip -PathType Leaf) {
        $updateDirectory = Join-Path $temporaryPath "update"
        Expand-Archive -LiteralPath $updateZip -DestinationPath $updateDirectory -Force

        $infoPath = Join-Path $updateDirectory "update.json"
        if (Test-Path -LiteralPath $infoPath -PathType Leaf) {
            $info = Get-Content -LiteralPath $infoPath -Raw | ConvertFrom-Json

            if ($localVersion -and $info.from -eq $localVersion) {
                Remove-Item -LiteralPath $infoPath -Force
                Write-Host "[Update] Applying the incremental update ($($info.files.Count) file(s))..."

                Copy-Item -Path (Join-Path $updateDirectory "*") -Destination $InstallPath -Recurse -Force
                $applied = $true
            }
        }
    }

    if (-not $applied) {
        Write-Host "[Update] Downloading the full package (large download)..."
        $fullZip = Join-Path $temporaryPath "OasisReborn-win-x64.zip"
        Invoke-WebRequest -UseBasicParsing -Uri "$releaseUrl/OasisReborn-win-x64.zip" -OutFile $fullZip
        Expand-Archive -LiteralPath $fullZip -DestinationPath $InstallPath -Force
    }

    Copy-Item -LiteralPath $remoteManifestPath -Destination $localManifestPath -Force

    Write-Host "[Update] Done: $localVersion -> $($remoteManifest.version)"
} finally {
    if (Test-Path -LiteralPath $temporaryPath -PathType Container) {
        Remove-Item -LiteralPath $temporaryPath -Recurse -Force
    }
}
