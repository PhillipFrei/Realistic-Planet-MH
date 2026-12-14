import copy, tempfile, pathlib, unittest
from sea_compare import *
def world(level='Normal',schema=2,mode='vanilla-plus'):
    n=21872; ocean=4000+LEVELS.index(level)*1000; lake=100; water=ocean+lake; land=n-water
    q=dict(valid=land,invalid=0,min=1,p10=2,p50=3,p90=4,max=5,mean=3)
    d=dict(schema=schema,mode=mode,seed='paprika',grid=7,coverage=1,angle=180,rainfall='Normal',temperature='Normal',population='Normal',landmarks='Normal',pollution=0,factions=['A'],scenario='Test',gameAssembly='1.7',layers=1,workers=[],mods=['Core','mh.realisticplanetmh'],patches=[],oldAssemblies=[],metrics=dict(total=n,land=land,water=water,invalidIds=0,invalidNeighbors=0,roadTiles=1,riverTiles=2,biomes={'TemperateForest':land},hills={'Flat':land},terrainSha256='a'*64,topologySha256='b'*64,**{k:dict(q) for k in ('elevation','temperature','rainfall','swampiness')}))
    if schema==2:
        m=MINIMA[LEVELS.index(level)]; a=(5000-m)/5500
        d.update(sea=dict(requested=level,effective=level,appliedCount=int(level!='Normal'),nativeMin=-500,nativeMax=5000,targetMin=m,targetMax=5000,scale=a,bias=m+500*a),water=dict(total=n,ocean=ocean,lake=lake,otherWater=0,land=land,conflicts=0,missing=0,invalidElevation=0,belowZero=ocean))
    return d
class CompareTests(unittest.TestCase):
    def test_neutral(self): self.assertEqual(neutral(world(schema=1),world())['status'],'MATCH_MEASURED_FIELDS')
    def test_reference(self): self.assertEqual(neutral(world(schema=1,mode='reference'),world())['status'],'MATCH_MEASURED_FIELDS')
    def test_non_normal(self): self.assertEqual(neutral(world(schema=1),world('Low'))['status'],'NOT_COMPARABLE')
    def test_seed(self):
        b=world();b['seed']='other';self.assertEqual(neutral(world(schema=1),b)['status'],'NOT_COMPARABLE')
    def test_mods(self):
        b=world();b['mods'].append('foreign');self.assertEqual(neutral(world(schema=1),b)['status'],'NOT_COMPARABLE')
    def test_patch(self):
        b=world();b['patches']=[dict(method='abc',owners=['foreign'])];self.assertEqual(neutral(world(schema=1),b)['status'],'NOT_COMPARABLE')
    def test_hash(self):
        b=world();b['metrics']['terrainSha256']='c'*64;self.assertEqual(neutral(world(schema=1),b)['status'],'DIFFERENT')
    def test_neutral_bad_application(self):
        b=world();b['sea']['appliedCount']=1;self.assertEqual(neutral(world(schema=1),b)['status'],'DIFFERENT')
    def test_nonfinite(self):
        b=world();b['metrics']['elevation']['mean']=float('nan');self.assertIn('invalid land metrics',integrity(b,True))
    def test_water_conflict(self):
        b=world();b['water']['conflicts']=1;self.assertIn('water classification',integrity(b,True))
    def test_wrong_transform(self):
        b=world('Low');b['sea']['bias']=0;self.assertIn('sea transform',integrity(b,True))
    def test_series(self): self.assertEqual(series([world(x) for x in LEVELS],'paprika',7,1)['status'],'DIRECTION_CHECK_PASSED')
    def test_missing(self): self.assertEqual(series([world()],'paprika',7,1)['status'],'INCOMPLETE_OR_AMBIGUOUS')
    def test_duplicate(self): self.assertEqual(series([world(x) for x in LEVELS]+[world()],'paprika',7,1)['status'],'INCOMPLETE_OR_AMBIGUOUS')
    def test_topology(self):
        a=[world(x) for x in LEVELS];a[0]['metrics']['topologySha256']='c'*64;self.assertEqual(series(a,'paprika',7,1)['status'],'REVIEW_REQUIRED')
    def test_order(self):
        a=[world(x) for x in LEVELS];a[0]['water']['ocean']=9000;self.assertIn('ocean counts not ordered or Low/High not distinct from Normal',series(a,'paprika',7,1)['issues'])
    def test_mismatch_series(self):
        a=[world(x) for x in LEVELS];a[0]['temperature']='Hot';self.assertEqual(series(a,'paprika',7,1)['status'],'REVIEW_REQUIRED')
    def test_record_selection(self):
        with self.assertRaises(ValueError): choose([world(),world()],None)
    def test_truncated(self):
        with tempfile.TemporaryDirectory() as t:
            p=pathlib.Path(t)/'log';p.write_text(MARK+'{\n');
            with self.assertRaises(ValueError): records([p])
if __name__=='__main__': unittest.main()
