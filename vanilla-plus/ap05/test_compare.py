import copy, unittest
from compare import compare
class Tests(unittest.TestCase):
    def setUp(self):
        base=dict(schema=1,seed='paprika',grid=5,coverage=1,angle=180,rainfall='Normal',temperature='Normal',population='Normal',landmarks='Normal',pollution=0,factions=['A'],scenario='Test',gameAssembly='1.7',layers=1,workers=[],oldAssemblies=[],patches=[],metrics=dict(total=2432,land=2,water=2430,invalidIds=0,invalidNeighbors=0,biomes={'Forest':2},hills={'Flat':2},terrainSha256='a',topologySha256='b',roadTiles=0,riverTiles=0,**{k:{'invalid':0,'p50':10} for k in ('elevation','temperature','rainfall','swampiness')}))
        self.a=copy.deepcopy(base);self.a.update(mode='reference',mods=['core','mh.realisticplanetmh.reference']);self.b=copy.deepcopy(base);self.b.update(mode='vanilla-plus',mods=['core','mh.realisticplanetmh'])
    def status(self): return compare(self.a,self.b)['status']
    def test_equal(self): self.assertEqual(self.status(),'MATCH_MEASURED_FIELDS')
    def test_seed(self): self.b['seed']='other';self.assertEqual(self.status(),'NOT_COMPARABLE')
    def test_mod(self): self.b['mods'].append('other');self.assertEqual(self.status(),'NOT_COMPARABLE')
    def test_hash(self): self.b['metrics']['terrainSha256']='z';self.assertEqual(self.status(),'DIFFERENT')
    def test_grid(self): self.b['metrics']['total']=1;self.assertEqual(self.status(),'DIFFERENT')
    def test_old_assembly(self): self.b['oldAssemblies']=['RealisticPlanets2'];self.assertEqual(self.status(),'DIFFERENT')
    def test_invalid(self): self.b['metrics']['rainfall']['invalid']=1;self.assertEqual(self.status(),'DIFFERENT')
    def test_own_patch(self): self.b['patches']=[dict(method='GenerateWorld',owners=['mh.realisticplanetmh.vanillaplus.geometry'])];self.assertEqual(self.status(),'MATCH_MEASURED_FIELDS')
    def test_foreign_patch(self): self.b['patches']=[dict(method='GenerateWorld',owners=['foreign'])];self.assertEqual(self.status(),'NOT_COMPARABLE')
class MatrixTests(unittest.TestCase):
    setUp = Tests.setUp
    def test_matrix_missing(self):
        from matrix import summarize
        self.assertEqual(len(summarize([], [5], ['paprika'])['missingOrAmbiguous']),1)
    def test_matrix_valid(self):
        from matrix import summarize
        self.b.update(generationMs=100,managedBytes=1000)
        result=summarize([self.b],[5],['paprika'])
        self.assertFalse(result['issues']);self.assertFalse(result['missingOrAmbiguous']);self.assertEqual(result['groups']['5']['meanBiomePct'],{'Forest':100})

if __name__=='__main__': unittest.main()
