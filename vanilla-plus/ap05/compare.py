#!/usr/bin/env python3
"""Compare AP05 diagnostic records; no world generation or file writes."""
import argparse, json, pathlib
MARK = '[MH AP05 WORLD] '
OWN_MODS = {'mh.realisticplanetmh', 'mh.realisticplanetmh.reference'}
OWN_PATCHES = {'mh.realisticplanetmh.vanillaplus.geometry', 'mh.realisticplanetmh.vanillaplus.ui', 'mh.realisticplanetmh.reference'}
KEYS = ('schema','seed','grid','coverage','angle','rainfall','temperature','population','landmarks','pollution','factions','scenario','gameAssembly','layers','workers')
def records(path):
    with pathlib.Path(path).open(encoding='utf-8-sig', errors='replace') as f:
        return [json.loads(line.split(MARK,1)[1]) for line in f if MARK in line]
def mods(d): return [x for x in d['mods'] if x.lower() not in OWN_MODS]
def patches(d):
    return {p['method']: sorted(set(p['owners'] or []) - OWN_PATCHES) for p in d['patches'] if set(p['owners'] or []) - OWN_PATCHES}
def compare(a,b):
    mismatch = [k for k in KEYS if a.get(k) != b.get(k) or k not in a or k not in b]
    if mods(a)!=mods(b): mismatch.append('mod order')
    if patches(a)!=patches(b): mismatch.append('foreign patch owners')
    if a['mode']!='reference' or b['mode']!='vanilla-plus': mismatch.append('reference / vanilla-plus modes')
    if mismatch: return {'status':'NOT_COMPARABLE','differences':mismatch}
    problems=[]
    for tag,d in [('reference',a),('vanilla-plus',b)]:
        m=d['metrics']
        if d['oldAssemblies']: problems.append(tag+': old RP2/MMF assembly present')
        if any(w['biome'].startswith('RP_') or (w['worker'] or '').startswith('Planets.') for w in d['workers']): problems.append(tag+': RP2 biome/worker declaration')
        if m['invalidIds'] or m['invalidNeighbors'] or m['land']+m['water']!=m['total'] or m['total']<=0: problems.append(tag+': geometry integrity')
        if d['coverage']==1 and m['total']!=10*3**d['grid']+2: problems.append(tag+': full-grid tile count')
        if any(m[k]['invalid'] for k in ('elevation','temperature','rainfall','swampiness')): problems.append(tag+': nonfinite land metric')
        if sum(m['biomes'].values())!=m['land'] or sum(m['hills'].values())!=m['land'] or '<missing>' in m['biomes']: problems.append(tag+': incomplete land histogram')
    ma,mb=a['metrics'],b['metrics']
    changed=[k for k in ('total','land','water','terrainSha256','topologySha256','biomes','hills','roadTiles','riverTiles') if ma[k]!=mb[k]]
    return {'status':'DIFFERENT' if changed or problems else 'MATCH_MEASURED_FIELDS','differences':changed,'problems':problems,
            'note':'Not a complete world equality or mod compatibility proof. Same game build, scenario contents and mod versions must be independently confirmed.'}
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('reference');p.add_argument('mh');p.add_argument('--reference-index',type=int,default=-1);p.add_argument('--mh-index',type=int,default=-1);a=p.parse_args()
    result=compare(records(a.reference)[a.reference_index],records(a.mh)[a.mh_index]);print(json.dumps(result,ensure_ascii=False,indent=2));raise SystemExit(0 if result['status']=='MATCH_MEASURED_FIELDS' else 1)
