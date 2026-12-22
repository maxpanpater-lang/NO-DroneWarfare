param([Parameter(Mandatory=$true)][string]$Game)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
 New-Item -ItemType Directory -Force BepInEx\plugins\DroneWarfare | Out-Null
 $csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
 $m="$Game\NuclearOption_Data\Managed"
 $refs=@('mscorlib','System','System.Core','netstandard','UnityEngine','UnityEngine.CoreModule','UnityEngine.PhysicsModule','UnityEngine.IMGUIModule','UnityEngine.InputLegacyModule','UnityEngine.ImageConversionModule','UnityEngine.AudioModule','UnityEngine.TextRenderingModule','UnityEngine.UIModule','UnityEngine.UI','Mirage','Assembly-CSharp') | ForEach-Object {"/r:$m\$_.dll"}
 & $csc /nologo /out:Checks.exe Source\Profiles.cs Source\Match.cs Source\Designation.cs TestMissions\Checks.cs
 if($LASTEXITCODE){throw 'Checks compile'}
 & .\Checks.exe
 if($LASTEXITCODE){throw 'Checks failed'}
 & $csc /nologo /target:library /noconfig /nostdlib /optimize+ /out:BepInEx\plugins\DroneWarfare\DroneWarfare.dll @refs "/r:$Game\BepInEx\core\BepInEx.dll" Source\*.cs
 if($LASTEXITCODE){throw 'Build failed'}
} finally {Pop-Location}


