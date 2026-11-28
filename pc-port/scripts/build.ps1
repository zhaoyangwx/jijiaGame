. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try {
    Invoke-Dotnet build src/Jijia.Desktop/Jijia.Desktop.csproj -c Release
    Invoke-Dotnet build src/Jijia.Import/Jijia.Import.csproj -c Release
    Invoke-Dotnet build tests/Jijia.Checks/Jijia.Checks.csproj -c Release
} finally { Pop-Location }
