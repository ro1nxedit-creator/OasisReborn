<#
.SYNOPSIS
    Downloads the embeddable Python runtime the Python plugin needs.

.DESCRIPTION
    Downloads python-<version>-embed-amd64.zip from python.org and unpacks it into
    Data\Python\PyRuntime (next to OasisReborn.App.exe). The Python plugin looks for
    python3XX.dll there.

    The bot is a 64-bit process, so the amd64 build is used (not win32).

.PARAMETER PythonVersion
    The Python version to install. Default: 3.15.2 (pythonnet 3.2.1 supports 3.11 - 3.15).

.PARAMETER DestinationPath
    Where to unpack the runtime. Default: <repo>\Data\Python\PyRuntime

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\download_python.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\download_python.ps1 -PythonVersion 3.14.0
#>
param(
    [string]$PythonVersion = "3.15.2",
    [string]$DestinationPath
)

$ErrorActionPreference = "Stop"

if (-not $DestinationPath) {
    $scriptDirectory = Split-Path -Parent $MyInvocation.MyCommand.Path
    $repositoryRoot = Split-Path -Parent $scriptDirectory
    $DestinationPath = Join-Path $repositoryRoot "Data\Python\PyRuntime"
}

Write-Host "[Python] Using PowerShell $($PSVersionTable.PSVersion)."

$version = [version]$PythonVersion
$runtimeName = "python$($version.Major)$($version.Minor)"
$pythonDll = Join-Path $DestinationPath "$runtimeName.dll"
$pthPath = Join-Path $DestinationPath "$runtimeName._pth"
$zipUrl = "https://www.python.org/ftp/python/$PythonVersion/python-$PythonVersion-embed-amd64.zip"

if (Test-Path -LiteralPath $pythonDll -PathType Leaf) {
    Write-Host "[Python] Python $PythonVersion is already installed at $DestinationPath"
    return
}

Write-Host "[Python] Installing Python $PythonVersion to $DestinationPath..."
Write-Host "[Python] Downloading $zipUrl ..."

$temporaryPath = Join-Path ([System.IO.Path]::GetTempPath()) ("oasisreborn-python-" + [guid]::NewGuid())
$zipPath = Join-Path $temporaryPath "python.zip"
$extractPath = Join-Path $temporaryPath "runtime"

try {
    [System.IO.Directory]::CreateDirectory($temporaryPath) | Out-Null
    Invoke-WebRequest -UseBasicParsing -Uri $zipUrl -OutFile $zipPath

    Write-Host "[Python] Extracting..."
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::ExtractToDirectory($zipPath, $extractPath)

    if (-not (Test-Path -LiteralPath (Join-Path $extractPath $runtimeName + ".dll") -PathType Leaf)) {
        throw "The Python archive does not contain $runtimeName.dll."
    }

    [System.IO.Directory]::CreateDirectory($DestinationPath) | Out-Null
    Copy-Item -Path (Join-Path $extractPath "*") -Destination $DestinationPath -Recurse -Force

    # The runtime manager puts Lib\site-packages on the Python path; create it so pip works.
    [System.IO.Directory]::CreateDirectory((Join-Path $DestinationPath "Lib\site-packages")) | Out-Null

    Write-Host "[Python] Enabling site-packages in $runtimeName._pth..."
    if (Test-Path -LiteralPath $pthPath -PathType Leaf) {
        (Get-Content -LiteralPath $pthPath) -replace '#import site', 'import site' | Set-Content -LiteralPath $pthPath
    }

    Write-Host "[Python] Done. Python $PythonVersion is in $DestinationPath"
} catch {
    Write-Warning "[Python] Failed to install the Python runtime: $($_.Exception.Message)"
    throw
} finally {
    if (Test-Path -LiteralPath $temporaryPath -PathType Container) {
        Remove-Item -LiteralPath $temporaryPath -Recurse -Force
    }
}
