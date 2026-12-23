$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$v=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath;$tp="$v\Common7\IDE\Extensions\TestPlatform";$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"; 
$env:VSLANG='1033'

$fw="$env:windir\Microsoft.NET\Framework\v4.0.30319\WPF"
$refs=@('PresentationCore','PresentationFramework','WindowsBase') | ForEach-Object {"/r:$fw\$_.dll"}
Push-Location PlaybackTumasov
try {
 & $cc /nologo /t:winexe /define:ORIGINAL /out:InitialWpfTumasov.exe $refs ..\WpfAppTumasov.cs
 & $cc /nologo /t:winexe /out:NewWpfTumasov.exe $refs ..\WpfAppTumasov.cs
 $refs+="/r:UiaComWrapper.dll"
 $refs+=@('QualityTools.CodedUITestFramework','QualityTools.UnitTestFramework','TestTools.UITest.Common','TestTools.UITest.Extension','TestTools.UITesting') | ForEach-Object {"/r:$tp\Microsoft.VisualStudio.$_.dll"}
 & $cc /nologo /platform:x86 /out:RunWpfTumasov.exe /win32manifest:Microsoft.VisualStudio.TestTools.UITest.Playback.Engine.sxs.manifest /t:exe $refs ..\WpfMapTumasov.cs
 if($LASTEXITCODE){throw 'WPF build failed'}
 $log="..\EvidenceTumasov\WpfResultTumasov.txt"
 "WpfChecksTumasov / Coded UI Playback" | Set-Content $log
 foreach($row in @('InitialWpfTumasov.exe button1Tumasov immediate 1','InitialWpfTumasov.exe button1Tumasov wait 0','NewWpfTumasov.exe button1Tumasov wait 2','NewWpfTumasov.exe buttonATumasov wait 0')){
   $file,$id,$mode,$expected=$row.Split(' ')
   & .\RunWpfTumasov.exe $file $id $mode | Tee-Object -FilePath $log -Append
   if($LASTEXITCODE -ne [int]$expected){throw "Unexpected result $row"}
 }
} finally {Pop-Location}


