[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$KeyFile)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
# Compatible with Windows PowerShell 5.1 and PowerShell 7. Decrypt only after authenticating the full envelope.
$root=Split-Path -Parent $PSScriptRoot
$out=Join-Path $root 'private'
if(Test-Path -LiteralPath $out){throw 'private already exists. Restore into a clean copy to protect local changes.'}
$key=[Convert]::FromBase64String([IO.File]::ReadAllText((Resolve-Path -LiteralPath $KeyFile).Path).Trim())
if($key.Length -ne 64){throw 'Wrong recovery key format.'}
$data=[IO.File]::ReadAllBytes((Join-Path $root 'archive\desktop.sealed'))
if($data.Length -lt 72 -or [Text.Encoding]::ASCII.GetString($data,0,8) -cne 'KKGSAFE1'){throw 'Unsupported archive.'}
$mac=[Security.Cryptography.HMACSHA256]::new([byte[]]$key[32..63])
try { $expected=$mac.ComputeHash($data,0,($data.Length-32)) } finally { $mac.Dispose() }
$diff=0
for($i=0;$i -lt 32;$i++){$diff=$diff -bor ($expected[$i] -bxor $data[$data.Length-32+$i])}
if($diff -ne 0){throw 'Wrong key or damaged archive. Nothing extracted.'}
$aes=[Security.Cryptography.Aes]::Create()
try{
    $aes.Key=[byte[]]$key[0..31]
    $aes.IV=[byte[]]$data[8..23]
    $aes.Mode='CBC'
    $aes.Padding='PKCS7'
    $dec=$aes.CreateDecryptor()
    try{$plain=$dec.TransformFinalBlock($data,24,$data.Length-56)}finally{$dec.Dispose()}
}finally{$aes.Dispose();[Array]::Clear($key,0,$key.Length)}
Add-Type -AssemblyName System.IO.Compression
$mem=[IO.MemoryStream]::new($plain,$false)
$zip=[IO.Compression.ZipArchive]::new($mem,[IO.Compression.ZipArchiveMode]::Read,$false,[Text.Encoding]::UTF8)
$tmp=Join-Path $root ('.restore-'+[Guid]::NewGuid().ToString('N'))
try{
    $null=[IO.Directory]::CreateDirectory($tmp)
    foreach($entry in $zip.Entries){
        $rel=$entry.FullName.Replace('/','\')
        $path=[IO.Path]::GetFullPath([IO.Path]::Combine($tmp,$rel))
        if(!$path.StartsWith($tmp+'\',[StringComparison]::OrdinalIgnoreCase) -or $rel.Contains(':') -or $rel -notmatch '^(original|resources|src)\\'){throw 'Invalid archive path.'}
        $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
        $stream=$entry.Open()
        try{
            $output=[IO.File]::Open($path,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write)
            try{$stream.CopyTo($output)}finally{$output.Dispose()}
        }finally{$stream.Dispose()}
    }
} finally { $zip.Dispose();$mem.Dispose();[Array]::Clear($plain,0,$plain.Length) }
$index=Get-Content -LiteralPath (Join-Path $root 'evidence\archive.json') -Encoding UTF8 -Raw | ConvertFrom-Json
$actual=@(Get-ChildItem -LiteralPath $tmp -File -Recurse)
if($actual.Count -ne $index.Count){throw 'Incorrect number of files in the archive.'}
foreach($item in $index){
    $check=[IO.Path]::GetFullPath([IO.Path]::Combine($tmp,$item.file))
    if(!$check.StartsWith($tmp+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Invalid index path.'}
    if((Get-FileHash -LiteralPath $check -Algorithm SHA256).Hash -ne $item.sha256){throw 'Archive hash mismatch.'}
}
[IO.Directory]::Move($tmp,$out)
"Authenticated and checked $($actual.Count) files. No program launched."
