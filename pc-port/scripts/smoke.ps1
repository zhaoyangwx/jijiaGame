. "$PSScriptRoot/environment.ps1"
$exe = Join-Path $ProjectRoot 'src/Jijia.Desktop/bin/Release/net10.0-windows/Jijia.Desktop.exe'
if (!(Test-Path $exe)) { & "$PSScriptRoot/build.ps1" }
$process = Start-Process -FilePath $exe -ArgumentList ('"' + $ProjectRoot + '" --smoke') -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0) { throw "Desktop smoke failed (exit $($process.ExitCode))" }
Get-Content (Join-Path $ProjectRoot 'outputs/desktop-smoke.txt')
