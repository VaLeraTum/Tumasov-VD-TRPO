Set-Location $PSScriptRoot
$v = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath
if (-not $v) {throw "Visual Studio with MSTest v1 and .NET Framework 4.8 is required."}
$tp="$v\Common7\IDE\Extensions\TestPlatform"
$env:VSLANG='1033'
$ErrorActionPreference='Stop'
$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"
$ev=(Resolve-Path .\EvidenceTumasov).Path
foreach ($mode in @('Before','After')){
 $out=New-Item -ItemType Directory -Force -Path ".\RunTumasov$mode"
 foreach($part in @('BankTumasov','BankDbTumasov')){
  $src=(Get-ChildItem $part -File -Filter *.cs | Select-Object -First 1)
  $code=$src.FullName
  if($mode -eq 'Before'){$code="$ev\$($src.BaseName)Before.cs.txt"}
  & $cc /nologo /target:library /out:"$out\$part.dll" "$code"
  $tests=$part+'Tests'
  $t=(Get-ChildItem $tests -File -Filter *.cs | Select-Object -First 1).FullName
  & $cc /nologo /target:library /out:"$out\$tests.dll" /reference:"$out\$part.dll" /reference:"$tp\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll" "$t"
 }
 Copy-Item "$tp\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll" $out
 Copy-Item .\BankDbTumasovTests\NumbersTumasov.xml $out
 Push-Location $out
 & "$tp\vstest.console.exe" BankTumasovTests.dll BankDbTumasovTests.dll "/Logger:trx;LogFileName=Tumasov$mode.trx" "/ResultsDirectory:$ev" | Tee-Object "$ev\LogTumasov$mode.txt"
 $result=$LASTEXITCODE
 Pop-Location
 if($mode -eq 'After' -and $result -ne 0){throw "Corrected tests failed"}
 [xml]$trx=Get-Content "$ev\Tumasov$mode.trx" -Raw -Encoding UTF8
 $stats=$trx.TestRun.ResultSummary.Counters
 if([int]$stats.total -ne 15 -or ($mode -eq 'Before' -and [int]$stats.failed -ne 7) -or ($mode -eq 'After' -and [int]$stats.passed -ne 15)){throw "Unexpected test result: $mode"}
}
$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"
$tp="$v\Common7\IDE\Extensions\TestPlatform"
$out=New-Item -Force -ItemType Directory -Path RunUITumasov
Copy-Item "$tp\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll" $out
Copy-Item .\FormTestsTumasov\UiDataTumasov.csv $out
Copy-Item .\RunTumasovAfter\BankDbTumasov.dll $out
& $cc /nologo /target:winexe /out:"$out\CalculatorTumasov.exe" /reference:"$out\BankDbTumasov.dll" CalculatorTumasov\CalculatorTumasov.cs
& $cc /nologo /target:exe /out:"$out\FormTestsTumasov.exe" /reference:"$out\CalculatorTumasov.exe" /reference:"$out\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll" FormTestsTumasov\FormTestsTumasov.cs
Push-Location $out
& .\FormTestsTumasov.exe | Tee-Object ..\EvidenceTumasov\UiRunTumasov.txt
if($LASTEXITCODE -ne 0){throw "Form tests failed"}
Pop-Location

