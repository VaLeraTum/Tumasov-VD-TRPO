$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$v=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath;$tp="$v\Common7\IDE\Extensions\TestPlatform";$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"; 
$env:VSLANG='1033'
$env:PLAY_TUMASOV="$PSScriptRoot\PlaybackTumasov"
$ev="$PSScriptRoot\EvidenceTumasov"
Push-Location $env:PLAY_TUMASOV
try {
 & $cc /nologo /target:library /r:Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll ..\UiRowsTumasov.cs
 if($LASTEXITCODE){throw "Compile error"}
 & "$tp\vstest.console.exe" UiRowsTumasov.dll "/Logger:trx;LogFileName=RowsTumasov.trx" "/ResultsDirectory:$ev" | Tee-Object "$ev\RowsTumasov.txt"
 if($LASTEXITCODE){throw "Interface test failed"}
} finally {Pop-Location}
