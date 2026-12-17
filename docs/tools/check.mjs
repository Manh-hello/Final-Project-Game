// Run from the project root. Read-only.
import fs from 'node:fs';
import path from 'node:path';
import {execFileSync} from 'node:child_process';
function walk(folder){
 return fs.readdirSync(folder,{withFileTypes:true}).flatMap(d=>{
   const p=folder+'/'+d.name;
   return d.isDirectory()?walk(p):[p];
 });
}
const pages=walk('docs').filter(f=>f.endsWith('.md'));
const tracked=execFileSync('git',['ls-files','-z'],{encoding:'utf8'}).split('\0').filter(p=>p&&!p.startsWith('docs/'));
const targets=new Set(),errors=[];
let links=0;
for(const p of pages){
 const s=fs.readFileSync(p,'utf8');
 if(!s.startsWith('# ')||s.includes('\uFFFD'))errors.push('Định dạng hoặc mã hóa '+p);
 for(const m of s.matchAll(/\]\(([^)\n]+)\)/g)){
  if(/^(https?:|#)/.test(m[1]))continue;
  const target=path.posix.normalize(path.posix.join(path.posix.dirname(p),decodeURIComponent(m[1].split('#')[0])));
  if(!fs.existsSync(target))errors.push(p+' → '+target);
  if(p==='docs/files.md')targets.add(target);
  links++;
 }
}
for(const f of tracked)if(!targets.has(f))errors.push('Thiếu trong files.md '+f);
const untrackedScripts=execFileSync('git',['ls-files','--others','--exclude-standard','-z','--','Assets/Scripts'],{encoding:'utf8'}).split('\0').filter(f=>f.endsWith('.cs'));
const count=ext=>tracked.concat(untrackedScripts).filter(f=>f.endsWith(ext)).length;
if(pages.filter(p=>p.startsWith('docs/scenes/')).length!==count('.unity'))errors.push('Số trang scene không khớp');
if((fs.readFileSync('docs/csharp.md','utf8').match(/^### /gm)||[]).length!==count('.cs'))errors.push('Số mục C# không khớp');
if((fs.readFileSync('docs/prefabs.md','utf8').match(/^\| \[/gm)||[]).length!==count('.prefab'))errors.push('Số prefab không khớp');
console.log({pages:pages.length,links,tracked:tracked.length,scenes:count('.unity'),scripts:count('.cs'),prefabs:count('.prefab'),errors:errors.length});
if(errors.length){console.error(errors.slice(0,25));process.exitCode=1;}
