$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$v=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -property installationPath;$tp="$v\Common7\IDE\Extensions\TestPlatform";$cc="$v\MSBuild\Current\Bin\Roslyn\csc.exe"; 
$env:VSLANG='1033'
$dst=New-Item -Force -Type Directory RoslynTumasov
$env:COVER_TUMASOV=$dst.FullName
Copy-Item RunTumasovAfter\*Tests.dll,RunTumasovAfter\Microsoft*.dll,BankDbTumasovTests\NumbersTumasov.xml $dst
foreach($part in 'BankTumasov','BankDbTumasov'){
 $file=(Get-ChildItem "$part\*.cs" |Select-Object -First 1).FullName
 & $cc /nologo /target:library /instrument:TestCoverage /debug:portable /out:"$dst\$part.dll" $file ProbeTumasov.cs
 if($LASTEXITCODE){throw "Coverage compile failed"}
}
Push-Location $dst
try {
 & "$tp\vstest.console.exe" BankTumasovTests.dll BankDbTumasovTests.dll /logger:trx
 if($LASTEXITCODE){throw "Coverage tests failed"}
 Get-Content *.hits
} finally {Pop-Location}
$summary=@("Roslyn TestCoverage  |  TestingTumasov","Assembly               Method ID   Probes      Hit / Total")
$total=0;$count=0
foreach($part in 'BankTumasov','BankDbTumasov'){
 foreach($item in (Get-Content "$dst\$part.hits"|Sort-Object)){
  $id,$bits=$item.Split(" ")
  if(!$bits){continue}
  $hit=$bits.Replace("0","").Length
  $total+=$bits.Length;$count+=$hit
  $summary+=("{0,-24} {1,-10} {2,-10} {3} / {4}" -f $part,$id,$bits,$hit,$bits.Length)
 }
}
$summary+="Hit probes in observed methods: $count / $total"
$summary |Tee-Object "$PSScriptRoot\EvidenceTumasov\RoslynReportTumasov.txt"
