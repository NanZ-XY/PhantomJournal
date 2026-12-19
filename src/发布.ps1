param([Parameter(Mandatory=$true)][string]$Act)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$version = [regex]::Match((Get-Content Book.cs -Raw),'AssemblyVersion\("(\d+\.\d+\.\d+)\.0"\)').Groups[1].Value
if (!$version) { throw '请先设置版本号' }
$release = "../发布/v$version"
$record = "../版本记录/v$version"
if ((Test-Path $release) -or (Test-Path $record)) {throw '已有同名版本，请先递增版本号。'}
$stage = New-Item -ItemType Directory -Path "../原始资料/测试/$([guid]::NewGuid())"
& ./bridge.ps1 -Act $Act -Output "$($stage.FullName)/PhantomBridge.dll"
& ./build.ps1
if ($LASTEXITCODE -ne 0) { throw '编译失败' }
Move-Item -LiteralPath 幻武手记.exe -Destination $stage.FullName
$exe = Join-Path $stage.FullName '幻武手记.exe'
$p=Start-Process -FilePath $exe -WorkingDirectory $stage.FullName -ArgumentList '--test' -WindowStyle Hidden -PassThru -Wait
if ($p.ExitCode -ne 0 -or !(Test-Path "$($stage.FullName)/preview.png")) {throw '测试失败，未发布'}
New-Item -ItemType Directory -Path $record,$release | Out-Null
Move-Item -LiteralPath "$($stage.FullName)/preview.png" -Destination $record
foreach($image in "light.png","handoff.png","ore.png","wax.png","stage775.png","skip.png","clay.png","knife.png","disp.png","final.png","waning.png","eclipse.png"){Move-Item -LiteralPath "$($stage.FullName)/$image" -Destination $record}
Move-Item -LiteralPath $exe -Destination $release
Move-Item -LiteralPath "$($stage.FullName)/mini.png" -Destination $record
New-Item -ItemType Directory -Path "$release/ACT插件" | Out-Null
Move-Item -LiteralPath "$($stage.FullName)/PhantomBridge.dll" -Destination "$release/ACT插件"
Copy-Item -LiteralPath "安装说明.txt" -Destination "$release/ACT插件"
Get-ChildItem $release -Recurse -File | ForEach-Object { (Get-FileHash $_.FullName).Hash+"  "+$_.Name } | Set-Content "$record/SHA256.txt"
Copy-Item -LiteralPath $PSScriptRoot -Destination "$record/源码" -Recurse
