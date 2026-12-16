param([Parameter(Mandatory=$true)][string]$GameDir)
$ErrorActionPreference='Stop'
if((Get-Content "$GameDir\BeatSaberVersion.txt" -Raw).Trim() -ne '1.47.0_38915'){throw 'Expected 1.47.0_38915'}
$m="$GameDir\Beat Saber_Data\Managed"
$refs=@("$m\IPA.Loader.dll","$GameDir\Libs\0Harmony.dll") + @('mscorlib','System','System.Core','netstandard','HMLib','Main','BeatSaber.Haptics','UnityEngine.CoreModule','UnityEngine.XRModule' | ForEach-Object {"$m\$_.dll"})
New-Item -ItemType Directory -Force "$PSScriptRoot\bin" | Out-Null
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /noconfig /nostdlib /target:library "/out:$PSScriptRoot\bin\HapticsTweakerVive.dll" "/resource:$PSScriptRoot\manifest.json,HapticsTweakerVive.manifest.json" ($refs | ForEach-Object {"/reference:$_"}) "$PSScriptRoot\HapticsTweakerVive.cs"
if($LASTEXITCODE){throw 'Compilation failed'}
