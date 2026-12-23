$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$v = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath
$tp="$v\Common7\IDE\Extensions\TestPlatform"
if (!(Test-Path "$tp\Microsoft.VisualStudio.TestTools.UITest.Playback.Engine.sxs.manifest")){throw "Missing Coded UI Playback engine"}
& "$v\MSBuild\Current\Bin\MSBuild.exe" CodedUI2019Tumasov.sln /t:Build /nologo /v:m /p:UseSharedCompilation=false
if($LASTEXITCODE -ne 0){throw "Build failed"}
$out=New-Item -Force -ItemType Directory -Path PlaybackTumasov
Get-ChildItem CodedUITumasov\bin\Debug -File | Copy-Item -Destination $out
Get-ChildItem "$tp\*UITest*" -File | Copy-Item -Destination $out
Copy-Item "$tp\CUITPlugins" -Destination $out -Recurse -Force
Push-Location $out
try {
$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"; $refs=@('QualityTools.CodedUITestFramework','QualityTools.UnitTestFramework','TestTools.UITest.Common','TestTools.UITest.Extension','TestTools.UITesting','TestTools.UITest.Extension.MSAA') | ForEach-Object {"/r:$tp\Microsoft.VisualStudio.$_.dll"}; 
& $cc /nologo /platform:x86 /win32manifest:Microsoft.VisualStudio.TestTools.UITest.Playback.Engine.sxs.manifest /t:exe /r:CodedUITumasov.dll $refs ..\PlayTumasov.cs
if ($LASTEXITCODE -ne 0){throw "Runner build failed"}
& .\PlayTumasov.exe | Tee-Object ..\EvidenceTumasov\PlaybackTumasov.txt
if ($LASTEXITCODE -ne 0){throw "Playback failed"}
} finally {Pop-Location}
