#!/usr/bin/env python3
"""Read-only acceptance reports for MH 0.2.3; no simulated world results."""
import argparse, json, math, pathlib, re
MARK='[MH AP05 WORLD] '
LEVELS=('Low','Normal','SlightlyHigh','EarthLike','High')
MINIMA=(-1000/3,-500,-2000/3,-2500/3,-10000/9)
KEYS=('seed','grid','coverage','angle','rainfall','temperature','population','landmarks','pollution','factions','scenario','gameAssembly','layers','workers')
OWN_MODS={'mh.realisticplanetmh','mh.realisticplanetmh.reference'}
OWN_PATCHES={'mh.realisticplanetmh.vanillaplus.geometry','mh.realisticplanetmh.vanillaplus.ui','mh.realisticplanetmh.reference'}
MEASURED=('total','land','water','terrainSha256','topologySha256','biomes','hills','roadTiles','riverTiles','elevation','temperature','rainfall','swampiness')
NOTE='Tile shares, not area-weighted. Confirm identical game revision, mod versions/settings, DLCs and scenario contents separately. Not a complete world or save equality test.'
def records(paths):
    out=[]
    for path in paths:
        with pathlib.Path(path).open(encoding='utf-8-sig',errors='replace') as f:
            for i,line in enumerate(f,1):
                if MARK in line:
                    try: out.append(json.loads(line.split(MARK,1)[1]))
                    except ValueError as e: raise ValueError(f'{path}:{i}: incomplete or invalid diagnostic') from e
    return out

def context(a,b):
    differences=[k for k in KEYS if k not in a or k not in b or a[k]!=b[k]]
    def mods(d): return [x for x in d['mods'] if x.lower() not in OWN_MODS]
    def patches(d): return {p['method']:sorted(set(p['owners'] or [])-OWN_PATCHES) for p in d['patches'] if set(p['owners'] or [])-OWN_PATCHES}
    if mods(a)!=mods(b): differences.append('mod order')
    if patches(a)!=patches(b): differences.append('foreign patch owners')
    return differences

def integrity(d, modern):
    m=d['metrics']; issues=[]
    grid=d['grid']; coverage=d['coverage']
    if type(grid) is not int or grid not in range(5,12) or not .05<=coverage<=1 or not math.isclose(d['angle'],coverage*180,abs_tol=.001): issues.append('geometry settings')
    else:
        full=10*3**grid+2
        if not 0<m['total']<=full or coverage==1 and m['total']!=full: issues.append('tile count')
    if m['invalidIds'] or m['invalidNeighbors'] or m['land']<=0 or m['water']<0 or m['land']+m['water']!=m['total']: issues.append('tile integrity')
    if any(m[k]['invalid'] or m[k]['valid']!=m['land'] or any(not isinstance(m[k][x],(float,int)) or not math.isfinite(m[k][x]) for x in ('min','p10','p50','p90','max','mean')) for k in ('elevation','temperature','rainfall','swampiness')): issues.append('invalid land metrics')
    if any(sum(m[k].values())!=m['land'] or '<missing>' in m[k] or any(type(v) is not int or v<0 for v in m[k].values()) for k in ('biomes','hills')): issues.append('invalid histograms')
    if any(not re.fullmatch('[0-9a-f]{64}',m[k]) for k in ('terrainSha256','topologySha256')): issues.append('invalid fingerprints')
    if d['oldAssemblies'] or any(w['biome'].startswith('RP_') or (w['worker'] or '').startswith('Planets.') for w in d['workers']): issues.append('old RP2/MMF')
    if modern:
        s=d['sea']; w=d['water']; level=s['requested']
        if level not in LEVELS or s['effective']!=level or s['appliedCount']!=(0 if level=='Normal' else 1): issues.append('sea application')
        else:
            minimum=MINIMA[LEVELS.index(level)]; scale=(5000-minimum)/5500; bias=minimum+500*scale
            if any(not math.isclose(s[k],v,rel_tol=0,abs_tol=1e-8) for k,v in dict(nativeMin=-500,nativeMax=5000,targetMin=minimum,targetMax=5000,scale=scale,bias=bias).items()): issues.append('sea transform')
        if any(type(w[k]) is not int or w[k]<0 for k in ('total','ocean','lake','otherWater','land','conflicts','missing','invalidElevation','belowZero')) or w['total']!=m['total'] or w['land']!=m['land'] or sum(w[k] for k in ('ocean','lake','otherWater'))!=m['water'] or any(w[k] for k in ('conflicts','missing','invalidElevation')) or w['belowZero']>w['total']: issues.append('water classification')
    return issues

def neutral(a,b):
    if a.get('schema')!=1 or a.get('mode') not in ('vanilla-plus','reference') or b.get('schema')!=2 or b.get('mode')!='vanilla-plus' or (b.get('sea') or {}).get('requested')!='Normal': return {'status':'NOT_COMPARABLE','issues':['require schema-1 baseline and schema-2 Normal']}
    diff=context(a,b)
    if diff: return {'status':'NOT_COMPARABLE','issues':diff}
    issues=integrity(a,False)+integrity(b,True)
    changed=[k for k in MEASURED if a['metrics'][k]!=b['metrics'][k]]
    return {'status':'DIFFERENT' if issues or changed else 'MATCH_MEASURED_FIELDS','issues':issues,'changed':changed,'note':NOTE}

def series(data,seed,grid,coverage):
    rows=[]; issues=[]; matches={}
    for level in LEVELS:
        found=[d for d in data if d.get('schema')==2 and d.get('mode')=='vanilla-plus' and d.get('seed')==seed and d.get('grid')==grid and math.isclose(d.get('coverage',-1),coverage,abs_tol=1e-6) and (d.get('sea') or {}).get('requested')==level]
        if len(found)!=1: issues.append(f'{level}: expected exactly one record, found {len(found)}'); continue
        matches[level]=found[0]
    if issues: return {'status':'INCOMPLETE_OR_AMBIGUOUS','issues':issues}
    base=matches['Normal']; oceans=[]
    for level in LEVELS:
        d=matches[level]; m=d['metrics']; w=d['water']
        mismatch=context(base,d)
        issues.extend(f'{level}: {i}' for i in mismatch+integrity(d,True))
        if m['topologySha256']!=base['metrics']['topologySha256']: issues.append(f'{level}: topology differs')
        n=m['total']; oceans.append(w['ocean'])
        rows.append(dict(level=level, oceanTiles=w['ocean'],oceanPct=100*w['ocean']/n if n else None,lakePct=100*w['lake']/n if n else None,otherWaterPct=100*w['otherWater']/n if n else None,landPct=100*m['land']/n if n else None,belowZero=w['belowZero'],biomes=m['biomes'],hills=m['hills'],rainP50=m['rainfall']['p50'],temperatureP50=m['temperature']['p50'],elevationP50=m['elevation']['p50'],generationMs=d.get('generationMs'),managedBytes=d.get('managedBytes')))
    if oceans!=sorted(oceans) or not oceans[0]<oceans[1]<oceans[-1]: issues.append('ocean counts not ordered or Low/High not distinct from Normal')
    return {'status':'REVIEW_REQUIRED' if issues else 'DIRECTION_CHECK_PASSED','issues':issues,'worlds':rows,'earthLikeDeltaPercentagePoints':None if rows[3]['oceanPct'] is None else rows[3]['oceanPct']-71,'note':NOTE+' Earth-like deviation is descriptive, not a pass/fail target.'}

def choose(data,index):
    if index is None:
        if len(data)!=1: raise ValueError('Specify record index explicitly for multi-record logs')
        return data[0]
    return data[index]
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__); sub=p.add_subparsers(dest='command',required=True)
    n=sub.add_parser('neutral'); n.add_argument('baseline'); n.add_argument('candidate'); n.add_argument('--baseline-index',type=int); n.add_argument('--candidate-index',type=int)
    s=sub.add_parser('series'); s.add_argument('logs',nargs='+'); s.add_argument('--seed',required=True); s.add_argument('--grid',type=int,required=True); s.add_argument('--coverage',type=float,required=True)
    a=p.parse_args()
    try:
        result=neutral(choose(records([a.baseline]),a.baseline_index),choose(records([a.candidate]),a.candidate_index)) if a.command=='neutral' else series(records(a.logs),a.seed,a.grid,a.coverage)
    except (ValueError,TypeError,KeyError,IndexError,ZeroDivisionError,AttributeError) as e: result={'status':'INVALID_INPUT','issues':[str(e)]}
    print(json.dumps(result,ensure_ascii=False,indent=2)); raise SystemExit(0 if result['status'] in ('MATCH_MEASURED_FIELDS','DIRECTION_CHECK_PASSED') else 1)
