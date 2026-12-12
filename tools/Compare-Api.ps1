[CmdletBinding()]
param([string]$SdkRoot = '', [switch]$SdkBuild)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$root=Split-Path -Parent $PSScriptRoot
if(!$SdkRoot){$SdkRoot=$env:DOTNET_ROOT}
if(!$SdkRoot){$SdkRoot=Split-Path -Parent (Get-Command dotnet.exe -ErrorAction Stop).Source}
$reader=Get-ChildItem -Path "$SdkRoot\sdk\*\System.Reflection.MetadataLoadContext.dll" |
    Sort-Object {[version](($_.Directory.Name -split '-')[0])} -Descending | Select-Object -First 1
if(!$reader){throw 'The .NET SDK metadata reader was not found. Supply -SdkRoot.'}
[void][System.Reflection.Assembly]::LoadFrom($reader.FullName)
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$original=Join-Path $root 'private\original\New_KEUMKANG.exe'
$built=Join-Path $root 'build\New_KEUMKANG.exe'
if($SdkBuild){$built=Join-Path $root 'bin\Release\net452\New_KEUMKANG.exe'}
$libraries=@(Get-ChildItem -LiteralPath "$root\private\original" -Filter '*.dll' -File)
$libraries+=@(Get-ChildItem -LiteralPath $fx -Filter '*.dll' -File |
    Where-Object Name -match '^(?:System\b|mscorlib|Microsoft\.VisualBasic|Accessibility|WindowsBase|Microsoft\.CSharp|PresentationFramework|PresentationCore)')
$paths=[string[]]($libraries | ForEach-Object FullName)
function Get-ApiInventory([string]$file){
    $resolver=[System.Reflection.PathAssemblyResolver]::new($paths)
    $ctx=[System.Reflection.MetadataLoadContext]::new($resolver,'mscorlib')
    try{
        # Only MetadataLoadContext is used for the recovered program. No application code or attributes are executed.
        $assembly=$ctx.LoadFromAssemblyPath($file)
        foreach($type in $assembly.GetExportedTypes()){
            foreach($member in $type.GetMembers([Reflection.BindingFlags]'Public,DeclaredOnly,Instance,Static')){
                $type.FullName+' '+$member.MemberType+' '+$member.ToString()
            }
        }
    }finally{$ctx.Dispose()}
}
$before=@(Get-ApiInventory $original)
$after=@(Get-ApiInventory $built)
$diffs=@(Compare-Object $before $after -CaseSensitive)
"Original $($before.Count) public members. Rebuild $($after.Count). Signature differences $($diffs.Count)."
if($before.Count -ne 5920 -or $diffs.Count -ne 0){throw 'The public member surface differs from the baseline.'}
