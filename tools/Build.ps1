[CmdletBinding()]
param([string]$SdkRoot = '', [string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
# The build calls only Microsoft's C# compiler. No NuGet restore, app startup or DB connection.
$project = (Resolve-Path -LiteralPath $ProjectRoot).Path
if(!$SdkRoot){ $SdkRoot=$env:DOTNET_ROOT }
if(!$SdkRoot){ $SdkRoot=Split-Path -Parent (Get-Command dotnet.exe -ErrorAction Stop).Source }
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO='true'
$env:DOTNET_CLI_UI_LANGUAGE='en-US'
$env:DOTNET_ROOT=(Resolve-Path -LiteralPath $SdkRoot).Path
$compiler = Get-ChildItem -Path "$SdkRoot\sdk\*\Roslyn\bincore\csc.dll" | Sort-Object {[version](($_.Directory.Parent.Parent.Name -split '-')[0])} -Descending | Select-Object -First 1
if(!$compiler){ throw 'Install a .NET SDK with Roslyn or specify -SdkRoot.' }
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$runtime=Join-Path $project 'private\original'
$resources=Join-Path $project 'private\resources'
if(!(Test-Path -LiteralPath "$runtime\New_KEUMKANG.exe")){throw 'First restore the private files with tools/Restore.ps1.'}
$cs=@(Get-ChildItem -Path "$project\src","$project\private\src" -Recurse -File -Filter *.cs | Sort-Object FullName)
$res=@(Get-ChildItem -LiteralPath $resources -File | Sort-Object Name)
if($cs.Count -lt 399 -or $res.Count -ne 249){throw 'Incomplete source or resource set. Restore into a fresh checkout.'}
$dest=Join-Path $project 'build'
$null=New-Item -Path $dest -ItemType Directory -Force
$env:DOTNET_CLI_HOME="$dest\.cli"
$lines = @('/nologo','/nostdlib+','/t:winexe','/platform:anycpu32bitpreferred','/optimize+','/langversion:7.3','/utf8output','/codepage:65001','/unsafe','/deterministic','/warn:4',('/out:"'+$dest+'\New_KEUMKANG.exe"'))
foreach($name in 'mscorlib','System','System.Core','System.Drawing','System.Windows.Forms','System.Xml','System.Data','System.Data.DataSetExtensions','Microsoft.VisualBasic'){
    $lines+='/r:"'+$fx+'\'+$name+'.dll"'
}
foreach($name in 'Microsoft.WindowsAPICodePack.Shell','MySql.Data','NPOI','NPOI.OOXML','NPOI.OpenXml4Net','NPOI.OpenXmlFormats','CrystalDecisions.CrystalReports.Engine','CrystalDecisions.Shared','CrystalDecisions.ReportSource','CrystalDecisions.Windows.Forms'){
    $lines+='/r:"'+$runtime+'\'+$name+'.dll"'
}
foreach($f in $res){$lines+='/resource:"'+$f.FullName+'",'+$f.Name}
$lines+='"'+$project+'\tools\Framework.cs"'
foreach($f in $cs){$lines+='"'+$f.FullName+'"'}
[IO.File]::WriteAllLines("$dest\compile.rsp",[string[]]$lines,[Text.UTF8Encoding]::new($true))
& "$SdkRoot\dotnet.exe" $compiler.FullName "@$dest\compile.rsp" > "$dest\compiler.log"
if($LASTEXITCODE -ne 0){Get-Content "$dest\compiler.log" | Select-String 'error CS' | Select-Object -First 10;throw "Compiler failed. See build\compiler.log."}
Copy-Item -LiteralPath "$project\src\app.config" -Destination "$dest\New_KEUMKANG.exe.config" -Force
Get-ChildItem -LiteralPath $runtime -File -Filter *.dll | Copy-Item -Destination $dest -Force
Copy-Item -LiteralPath "$runtime\KoinoSupporter.ico" -Destination $dest -Force
foreach($name in 'img','report'){
    $to = Join-Path $dest $name
    $null = New-Item -ItemType Directory -Force -Path $to
    Get-ChildItem -LiteralPath (Join-Path $runtime $name) | Copy-Item -Destination $to -Recurse -Force
}
"Build succeeded. $($cs.Count) source files, $($res.Count) resources, $(@(Select-String 'warning CS' "$dest\compiler.log").Count) warnings. No application started."
