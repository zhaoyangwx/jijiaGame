param([string]$Primary = '装甲特战队.jar', [string]$Fallback = '装甲前线2.jar')
. "$PSScriptRoot/environment.ps1"
Push-Location $ProjectRoot
try { Invoke-Dotnet run --project src/Jijia.Import -- $RepoRoot $Primary $Fallback } finally { Pop-Location }
