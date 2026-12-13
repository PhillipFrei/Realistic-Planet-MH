#!/usr/bin/env python3
"""Summarize measured world distributions by grid and seed, without artificial biome quotas."""
import argparse, json, statistics
from compare import records
SEEDS=('paprika','MH-Grid-02','MH-Grid-03')
def summarize(data, grids, seeds):
    groups={}; missing=[]; issues=[]
    for grid in grids:
        group=[]
        for seed in seeds:
            matches=[r for r in data if r.get('schema')==1 and r.get('mode')=='vanilla-plus' and r.get('grid')==grid and r.get('coverage')==1 and r.get('seed')==seed and r.get('rainfall')=='Normal' and r.get('temperature')=='Normal']
            if len(matches)!=1:
                missing.append({'grid':grid,'seed':seed,'records':len(matches)});continue
            r=matches[0];m=r['metrics'];land=m['land']
            if m['total']!=10*3**grid+2 or m['invalidIds'] or m['invalidNeighbors'] or land<=0 or m['water']+land!=m['total'] or any(m[k]['invalid'] for k in ('rainfall','temperature','elevation','swampiness')) or '<missing>' in m['biomes'] or sum(m['biomes'].values())!=land or sum(m['hills'].values())!=land or r['oldAssemblies'] or any(w['biome'].startswith('RP_') or (w['worker'] or '').startswith('Planets.') for w in r['workers']):
                issues.append({'grid':grid,'seed':seed,'problem':'integrity check failed'});continue
            group.append({'seed':seed,'landPct':100*land/m['total'],'biomes':{k:100*v/land for k,v in m['biomes'].items()},'hills':{k:100*v/land for k,v in m['hills'].items()},'rainP50':m['rainfall']['p50'],'temperatureP50':m['temperature']['p50'],'generationMs':r['generationMs'],'managedBytes':r['managedBytes']})
        def means(key):
            names=sorted({k for r in group for k in r[key]});return {k:statistics.mean(r[key].get(k,0) for r in group) for k in names}
        groups[str(grid)]={'worlds':group,'meanBiomePct':means('biomes'),'meanHillinessPct':means('hills')}
    return {'groups':groups,'missingOrAmbiguous':missing,'issues':issues,'note':'Descriptive distributions only. Manually verify all other settings, mod/DLC/scenario versions, gameplay and memory before releasing a grid.'}
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('logs',nargs='+');p.add_argument('--grids',nargs='+',type=int,default=list(range(5,12)));p.add_argument('--seeds',nargs='+',default=list(SEEDS));a=p.parse_args();d=summarize([r for path in a.logs for r in records(path)],a.grids,a.seeds);print(json.dumps(d,ensure_ascii=False,indent=2));raise SystemExit(1 if d['missingOrAmbiguous'] or d['issues'] else 0)
