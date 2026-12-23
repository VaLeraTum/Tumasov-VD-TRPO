$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$vs = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath
$cc="$vs\MSBuild\Current\Bin\Roslyn\csc.exe"
$tp="$vs\Common7\IDE\Extensions\TestPlatform"
$dest=New-Item -ItemType Directory -Force CoverageTumasov
$env:TUMASOV_BRANCH_LOG="$dest\HitsTumasov.txt"
[IO.File]::WriteAllText($env:TUMASOV_BRANCH_LOG,'')
$probe=@"
internal static class ProbeTumasov {
 public static bool HitTumasov(string id, bool result) {
  System.IO.File.AppendAllText(System.Environment.GetEnvironmentVariable("TUMASOV_BRANCH_LOG"),id+"="+result+System.Environment.NewLine);
  return result;
 }
}
"@
$bank = Get-Content BankTumasov\BankAccountTumasov.cs -Raw -Encoding UTF8
$bank=$bank.Replace('if (initial < 0)','if (ProbeTumasov.HitTumasov("Initial",initial < 0))').Replace('if (amount < 0)','if (ProbeTumasov.HitTumasov("Negative",amount < 0))').Replace('if (amount > Balance)','if (ProbeTumasov.HitTumasov("Excess",amount > Balance))')
$ui=Get-Content CalculatorTumasov\CalculatorTumasov.cs -Raw -Encoding UTF8
$ui=$ui.Replace('int a, b;', 'int a, b = 0;').Replace('if (!int.TryParse(FirstTumasov.Text, out a) ||','if (ProbeTumasov.HitTumasov("InvalidInput", !int.TryParse(FirstTumasov.Text, out a) ||').Replace('SecondTumasov.Text, out b))','SecondTumasov.Text, out b)))')
($bank+"$([Environment]::NewLine)"+$probe) | Set-Content "$dest\BankProbeTumasov.cs" -Encoding UTF8
($ui+"$([Environment]::NewLine)"+$probe) | Set-Content "$dest\UiProbeTumasov.cs" -Encoding UTF8
Copy-Item "$tp\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll" $dest
Copy-Item FormTestsTumasov\UiDataTumasov.csv $dest
Copy-Item BankDbTumasovTests\NumbersTumasov.xml $dest
function BuildTumasov([string[]]$paramsTumasov){
 & $cc /nologo @paramsTumasov
 if ($LASTEXITCODE -ne 0){throw 'Tumasov compilation failed'}
}
BuildTumasov @('/target:library',"/out:$dest\BankTumasov.dll","$dest\BankProbeTumasov.cs")
BuildTumasov @('/target:library',"/out:$dest\BankDbTumasov.dll","BankDbTumasov\MathsTumasov.cs")
foreach($part in @('BankTumasov','BankDbTumasov')){
 $test=$part+'Tests'
 $src=(Get-ChildItem -Path $test -Filter *.cs -File | Select-Object -First 1).FullName
 BuildTumasov @('/target:library',"/out:$dest\$test.dll","/reference:$dest\$part.dll","/reference:$dest\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll",$src)
}
BuildTumasov @('/target:winexe',"/out:$dest\CalculatorTumasov.exe","/reference:$dest\BankDbTumasov.dll","$dest\UiProbeTumasov.cs")
BuildTumasov @('/target:exe',"/out:$dest\FormTestsTumasov.exe","/reference:$dest\CalculatorTumasov.exe","/reference:$dest\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll",'FormTestsTumasov\FormTestsTumasov.cs')
Push-Location $dest
try {
 & "$tp\vstest.console.exe" BankTumasovTests.dll BankDbTumasovTests.dll "/Logger:trx;LogFileName=CoverageTumasov.trx" "/ResultsDirectory:$dest"
 if ($LASTEXITCODE -ne 0){throw 'Tumasov test failed'}
 & .\FormTestsTumasov.exe
 if ($LASTEXITCODE -ne 0){throw 'Tumasov form failed'}
 $hits=Get-Content HitsTumasov.txt
 $report=@("TestingTumasov   |   Coverage of explicit if statements","Decision                True    False")
 foreach($id in @('Initial','Negative','Excess','InvalidInput')){
  $a=@($hits | Where-Object {$_ -eq "$id=True"}).Count
  $b=@($hits | Where-Object {$_ -eq "$id=False"}).Count
  $report+=("{0,-23} {1,4}    {2,4}" -f $id,$a,$b)
 }
 $report+=("Outcomes exercised: {0} / 8" -f @($hits | Sort-Object -Unique).Count)
 $report | Tee-Object -FilePath CoverageTumasov.txt
} finally {Pop-Location; Remove-Item Env:TUMASOV_BRANCH_LOG}
