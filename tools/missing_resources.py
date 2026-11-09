#!/usr/bin/env python3
"""Conservative resource audit. Dynamic expressions and candidate-unused are NOT deletion proof."""
import re,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
files=[p for p in (root/'Assets').rglob('*') if p.is_file() and 'Resources' in p.parts and p.suffix!='.meta']
index={}
for p in files:
 key='/'.join(p.parts[p.parts.index('Resources')+1:]);key=key.rsplit('.',1)[0];index.setdefault(key,[]).append(str(p.relative_to(root)))
texts={str(p.relative_to(root)):p.read_text(errors='replace') for p in (root/'Assets').rglob('*.cs')}
missing=[];dynamic=[];resolved=[]
modern=dict(re.findall(r'\{"([^"]+)","([^"]+)"\}',texts.get('Assets/_Project/Scripts/UI/ApprovedUiArt.cs','')))
pattern=re.compile(r'(Resources\.Load(?:All)?(?:<[^>]+>)?|ApprovedUiArt\.Get)\s*\(')
def arguments(txt,start):
 depth=1;quoted=False;escape=False
 for end in range(start,len(txt)):
  c=txt[end]
  if quoted:
   if escape:escape=False
   elif c=='\\':escape=True
   elif c=='"':quoted=False
  elif c=='"':quoted=True
  elif c=='(':depth+=1
  elif c==')':
   depth-=1
   if depth==0:return txt[start:end]+')'
 return txt[start:].split('\n')[0]

for file,txt in texts.items():
 for m in pattern.finditer(txt):
  expr=arguments(txt,m.end()).strip();line=txt.count('\n',0,m.start())+1
  # Only an entire literal first argument is statically known. Concatenations go to dynamic.
  lit=re.match(r'"([^"]+)"\s*(?=,|\))',expr)
  row={'file':file,'line':line,'expression':expr[:180]}
  if not lit:dynamic.append(row);continue
  key=lit[1]
  if m[1]=='ApprovedUiArt.Get':
   sliced=bool(re.search(r',\s*true\b',expr));key=modern.get(key,'UiRefresh/'+key) if not sliced else 'UiRefresh/'+key
  row['key']=key
  exists=key in index or ('LoadAll' in m[1] and any(k.startswith(key+'/') for k in index))
  (resolved if exists else missing).append(row)
# Include serialized references and all textual resource manifests, not just literal load sites.
serialized='\n'.join(p.read_text(errors='ignore') for p in (root/'Assets').rglob('*') if p.is_file() and p.suffix in ('.unity','.prefab','.asset','.json','.txt'))
allcode='\n'.join(texts.values());candidates=[]
dynamic_prefixes=set()
for source in [allcode]:
 for prefix in re.findall(r'"([^"\n]*/)[^"\n]*"',source):
  if any(k.startswith(prefix) for k in index):dynamic_prefixes.add(prefix)
for key,paths in sorted(index.items()):
 name=key.split('/')[-1]
 if key in allcode or name in allcode or key in serialized or name in serialized or any(key.startswith(prefix) for prefix in dynamic_prefixes):continue
 usedguid=False
 for file in paths:
  meta=root/(file+'.meta')
  if meta.exists():
   g=re.search(r'^guid: (\w+)',meta.read_text(),re.M)
   if g and g[1] in serialized:usedguid=True
 if not usedguid:candidates.extend(paths)
direct={r['key'] for r in resolved}
no_direct=[p for key,paths in sorted(index.items()) if key not in direct for p in paths]
out={'not_directly_literal_referenced_NOT_unused':no_direct,'missing_literal_loads':missing,'dynamic_calls_require_review':dynamic,'resolved_literal_calls':len(resolved),'candidate_unreferenced_NOT_proven_unused':candidates,'resource_file_count':len(files)}
dest=root/'chat/check';dest.mkdir(parents=True,exist_ok=True)
(dest/'065-resource-audit.json').write_text(json.dumps(out,indent=2,ensure_ascii=False))
lines=['# Resource audit 065','Static literal calls only; dynamic paths explicitly unresolved. Candidate-unreferenced files must NOT be deleted from this report.','',f'Resources: {len(files)}; resolved literal calls: {len(resolved)}; missing literal calls: {len(missing)}; dynamic calls: {len(dynamic)}; candidate-unreferenced: {len(candidates)}','\n## Missing literal loads']
lines += [f"- {r['file']}:{r['line']} → `{r['key']}`" for r in missing]
lines+=['\n## Dynamic calls requiring manual review']+[f"- {r['file']}:{r['line']} `{r['expression']}`" for r in dynamic]
lines+=['\n## Files without direct literal call (may be used dynamically/serialized)']+['- '+p for p in no_direct]
lines+=['\n## Candidate-unreferenced (NOT safe deletion list)']+['- '+p for p in candidates]
(dest/'065-resource-audit.md').write_text('\n'.join(lines)+'\n')
print('\n'.join(lines[:6]));print('\n'.join(f"MISSING {r['file']}:{r['line']} {r['key']}" for r in missing))
