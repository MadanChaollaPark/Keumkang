// Run the .NET inspectors from a local, verified rea-agents 7.1.0 distribution.
// Usage: node tools/Inspect.mjs <rea package root> <exe> <new report path>
import {readFileSync, writeFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {pathToFileURL} from 'node:url'
import {createHash} from 'node:crypto'
const [dir, exe, report] = process.argv.slice(2)
if(!dir || !exe || !report) throw Error('Require REA directory, executable and output filename')
const component = name => import(pathToFileURL(resolve(dir,'dist/dotnet',name+'.js')).href)
const {inspectManagedArtifactBytes} = await component('ManagedArtifactInspector')
const {inspectManagedMembersBytes} = await component('ManagedMemberInspector')
const pkg=JSON.parse(readFileSync(resolve(dir,'package.json'),'utf8'))
if(pkg.name!=='rea-agents'||pkg.version!=='7.1.0') throw Error('This script is tested against rea-agents 7.1.0')
const bytes=readFileSync(exe)
const target={path:basename(exe),sha256:createHash('sha256').update(bytes).digest('hex')}
const maxRepresentationBytes=160000000
const a=inspectManagedArtifactBytes(bytes,target,maxRepresentationBytes)
// The projection stops before method bodies. Do not export literal strings, instructions, or local paths.
const m=inspectManagedMembersBytes(bytes,target,{maxRepresentationBytes,methodLimit:1,userStrings:false})
const info={
  reader:pkg.name+' '+pkg.version, ...target, bytes:bytes.length,
  architecture:a.classification.managed_architecture, framework:a.classification.runtime_family, targetFrameworks:a.target_frameworks,
  managedCoverage:a.coverage.state, coverageScope:'Static PE, CLI metadata, type rows and manifest resources. No runtime tests or full method decoding.',
  cli:a.pe.cli.runtime_version, typeCount:m.types.length, tableCounts:a.metadata.table_row_counts,
  references:a.references.map(r=>({name:r.name,version:r.version})),
  resources:a.resources.map(r=>({name:r.name,sha256:r.data_sha256})).sort((a,b)=>a.name.localeCompare(b.name)),
  types:m.types.map(t=>t.full_name).sort()
}
writeFileSync(report,JSON.stringify(info,null,2)+'\n',{flag:'wx'})
console.log(JSON.stringify({artifact:info.path,coverage:info.managedCoverage,types:info.typeCount,resources:info.resources.length,references:info.references.length}))
