. "$PSScriptRoot/environment.ps1"
$target = Join-Path $ProjectRoot 'user-data/packs/terrain-lab'
if (!(Test-Path (Join-Path $ProjectRoot 'examples/terrain-lab/pack.json'))) { throw '示例源文件缺失。' }
if (Test-Path $target) { throw "示例已存在：$target。保留现有内容，不覆盖。" }
New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null
Copy-Item -LiteralPath (Join-Path $ProjectRoot 'examples/terrain-lab') -Destination $target -Recurse
Write-Output "已安装扩展包：$target"
