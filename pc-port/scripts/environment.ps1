$ErrorActionPreference = 'Stop'
$script:ProjectRoot = Split-Path $PSScriptRoot -Parent
$script:RepoRoot = Split-Path $script:ProjectRoot -Parent
$localRoot = Join-Path $script:ProjectRoot '.local'
New-Item -ItemType Directory -Force "$localRoot/tmp", "$localRoot/dotnet", "$localRoot/nuget" | Out-Null
$env:TEMP = Join-Path $localRoot 'tmp'
$env:TMP = $env:TEMP
$env:DOTNET_CLI_HOME = Join-Path $localRoot 'dotnet'
$env:NUGET_PACKAGES = Join-Path $localRoot 'nuget'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$portableDotnet = Join-Path $script:RepoRoot 'work/tools/dotnet10/dotnet.exe'
if (Test-Path $portableDotnet) {
    $script:DotnetPath = $portableDotnet
    $env:DOTNET_ROOT = Split-Path $portableDotnet -Parent
    $env:DOTNET_ROOT_X64 = $env:DOTNET_ROOT
} else { $script:DotnetPath = (Get-Command dotnet -ErrorAction Stop).Source }

function Invoke-Dotnet {
    & $script:DotnetPath @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed (exit $LASTEXITCODE)" }
}
