[CmdletBinding()]
param([switch]$SdkBuild)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$original=Join-Path $root 'private\original\New_KEUMKANG.exe'
$built=Join-Path $root 'build\New_KEUMKANG.exe'
if($SdkBuild){$built=Join-Path $root 'bin\Release\net452\New_KEUMKANG.exe'}
if((Get-FileHash -LiteralPath $original).Hash -ne 'F223D7E269FD932FA157E6912FB6176CB03DC82F6728FF23B6FD5051A8C5C938'){throw 'Original does not match the preserved version.'}
function Get-ResourceMap([string]$file){
    $s=[IO.File]::OpenRead($file)
    try{
        $pe=[System.Reflection.PortableExecutable.PEReader]::new($s)
        $md=[System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
        $sec=$pe.GetSectionData($pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress)
        $resourceHashes=@{}
        foreach ($h in $md.ManifestResources){
            $r=$md.GetManifestResource($h)
            $reader=$sec.GetReader([int]$r.Offset,$sec.Length-([int]$r.Offset))
            $n=$reader.ReadInt32()
            $resourceHashes[$md.GetString($r.Name)]=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($reader.ReadBytes($n)))
        }
        $publicTypes=@($md.TypeDefinitions | ForEach-Object {
            $t=$md.GetTypeDefinition($_)
            if(($t.Attributes -band [Reflection.TypeAttributes]::VisibilityMask) -eq [Reflection.TypeAttributes]::Public){$md.GetString($t.Namespace)+'.'+$md.GetString($t.Name)}
        } | Sort-Object)
        return [pscustomobject]@{Hashes=$resourceHashes; Types=$md.TypeDefinitions.Count;Methods=$md.MethodDefinitions.Count;PublicTypes=$publicTypes}
    }finally{if($pe){$pe.Dispose()};$s.Dispose()}
}
$left=Get-ResourceMap $original
$right=Get-ResourceMap $built
if($left.Hashes.Count -ne 249 -or $right.Hashes.Count -ne $left.Hashes.Count){throw 'Unexpected resource count'}
foreach($key in $left.Hashes.Keys){if($left.Hashes[$key] -ne $right.Hashes[$key]){throw "Resource mismatch in $key"}}
$changes=@(Compare-Object $left.PublicTypes $right.PublicTypes)
"Original types/methods $($left.Types)/$($left.Methods); build $($right.Types)/$($right.Methods)."
"Original and build contain 249 identical named resources. $($left.PublicTypes.Count) public top-level types, $($changes.Count) differences."
if($changes.Count -ne 0){$changes | Select-Object -First 8;throw 'Public type names differ'}
$index = Get-Content -LiteralPath "$root\evidence\archive.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$outDir = Split-Path -Parent $built
$verified=0
foreach($row in $index){
    if(!$row.file.StartsWith('original/')){continue}
    $name=$row.file.Substring('original/'.Length)
    $originalPath=Join-Path "$root\private\original" $name
    if((Get-FileHash -LiteralPath $originalPath).Hash -ne $row.sha256){throw "Original file changed: $name"}
    if($name -notin 'New_KEUMKANG.exe','New_KEUMKANG.exe.config'){
        $copy=Join-Path $outDir $name
        if((Get-FileHash -LiteralPath $copy).Hash -ne $row.sha256){throw "Runtime asset mismatch: $name"}
    }
    $verified++
}
if($verified -ne 363){throw 'Original file set incomplete'}
"Verified $verified original files and 361 matching build assets."
