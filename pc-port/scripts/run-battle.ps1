. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try {
    if (!(Test-Path content/original.pack.json)) { & "$PSScriptRoot/import.ps1" }
    Invoke-Dotnet run --project src/Jijia.Desktop -c Release -- $ProjectRoot --battle
} finally { Pop-Location }
