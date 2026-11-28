. "$PSScriptRoot/environment.ps1"
$exe = Join-Path $ProjectRoot 'src/Jijia.Desktop/bin/Release/net10.0-windows/Jijia.Desktop.exe'
if (!(Test-Path $exe)) { & "$PSScriptRoot/build.ps1" }
$process = Start-Process -FilePath $exe -ArgumentList ('"' + $ProjectRoot + '" --tactical-smoke') -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0) { throw "Tactical smoke failed (exit $($process.ExitCode)); see outputs/tactical-smoke-error.txt or startup-error.txt" }
Get-Content (Join-Path $ProjectRoot 'outputs/tactical-smoke.txt')
