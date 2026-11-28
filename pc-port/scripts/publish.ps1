. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try {
    $releaseDir = 'outputs/app-v0.6.57'
    Invoke-Dotnet publish src/Jijia.Desktop -c Release --self-contained false -o $releaseDir
    Set-Content -LiteralPath (Join-Path $releaseDir 'Play.cmd') -Value @('@echo off', '"%~dp0Jijia.Desktop.exe"') -Encoding ascii
} finally { Pop-Location }



