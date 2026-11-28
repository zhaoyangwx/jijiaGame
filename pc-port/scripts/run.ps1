. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try {
    if (!(Test-Path content/import-report.json) -or !(Test-Path content/original.pack.json) -or !(Test-Path content/catalog.json)) { & "$PSScriptRoot/import.ps1" }
    Invoke-Dotnet run --project src/Jijia.Desktop -c Release -- $ProjectRoot
} finally { Pop-Location }
