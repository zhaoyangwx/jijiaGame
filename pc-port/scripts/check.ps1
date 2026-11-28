. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try { Invoke-Dotnet run --project tests/Jijia.Checks -c Release -- $ProjectRoot } finally { Pop-Location }
