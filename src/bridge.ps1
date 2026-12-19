param([Parameter(Mandatory=$true)][string]$Act,[string]$Output="PhantomBridge.dll")
Set-Location $PSScriptRoot
& "$env:WinDir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library "/out:$Output" "/r:$Act" /r:System.Windows.Forms.dll /r:System.Drawing.dll Bridge.cs Tracker.cs ZoneLog.cs
if($LASTEXITCODE){throw "ACT 插件编译失败"}
