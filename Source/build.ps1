param(
    [Parameter(Mandatory=$true)][string]$GamePath,
    [string]$UnityPath
)
$ErrorActionPreference = 'Stop'
if (!$UnityPath) {
    $UnityPath = (Get-Item 'C:\Program Files\Unity\Hub\Editor\*\Editor\Data' | Select-Object -Last 1).FullName
}
$m=Join-Path $GamePath 'NuclearOption_Data\Managed'
$b=Join-Path $GamePath 'BepInEx\core'
$csc=(Get-Item "$UnityPath\DotNetSdk\sdk\*\Roslyn\bincore\csc.dll" | Select-Object -Last 1).FullName
$dotnet=Join-Path $UnityPath 'DotNetSdk\dotnet.exe'
$refs='mscorlib','System','System.Core','netstandard','Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','UnityEngine.PhysicsModule','UnityEngine.InputLegacyModule','Mirage','Rewired_Core'|ForEach-Object {"/r:$m\$_.dll"}
& $dotnet $csc /nologo /nostdlib /target:library "/out:$PSScriptRoot\AircraftIgnitionHold.dll" $refs "/r:$b\BepInEx.dll" "/r:$b\0Harmony.dll" "$PSScriptRoot\Plugin.cs" "$PSScriptRoot\SwitchPolicy.cs"
if ($LASTEXITCODE) {throw "Compilation failed ($LASTEXITCODE)"}
Write-Host 'Built AircraftIgnitionHold.dll'
