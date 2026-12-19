import io
import unittest
from diagnose import scan_log, scan_save

class DiagnosticTests(unittest.TestCase):
    def test_distinct_refs_and_events(self):
        log = """2026-01-01 10:00:00.001 ERROR Could not load reference to Verse.ThingDef named RP_Test
2026-01-01 10:00:00.002 ERROR Could not load reference to Verse.ThingDef named RP_Test
2026-01-01 10:00:00.003 ERROR Could not load reference to Other.Def named RP_Test
2026-01-01 10:00:00.004 ERROR Site without any SitePart
2026-01-01 10:00:00.005 ERROR Could not regenerate WorldLayer
[Ref AAAAAAAA]
 at Site.get_MainSitePartDef
 at WorldDrawLayer_WorldObjects
2026-01-01 10:00:00.006 ERROR NullReferenceException
 at Faction.get_IsPlayer
 at SortByExpandingIconPriority
 at WorldInterfaceOnGUI
2026-01-01 10:00:00.007 ERROR NullReferenceException
 at Building_ShipBridge.UpdateUI
 at Building_ShipBridge.Tick
2026-01-01 10:00:00.008 INFO [MH AP05 WORLD]
"""
        r = scan_log(io.StringIO(log))
        self.assertEqual(r['distinct_missing_defs'], 2)
        self.assertEqual(r['missing_def_occurrences'], 3)
        self.assertEqual(r['events'], {'empty_site_warning':1, 'site_layer_failure':1, 'world_gui_sort_failure':1, 'world_gui_sort_faction_failure':1, 'sos2_bridge_tick_failure':1})
        self.assertEqual(r['refs_by_category']['site_layer_failure'], ['AAAAAAAA'])
        self.assertEqual(r['world_measurement_markers'], 1)

    def test_no_cross_event_matching(self):
        log = '''2026-01-01 10:00:00.001 ERROR NullReferenceException
 at Building_ShipBridge.UpdateUI
2026-01-01 10:00:00.002 ERROR at Building_ShipBridge.Tick
'''
        self.assertEqual(scan_log(io.StringIO(log))['events'], {})

    def test_save_comparison_case_and_empty_parts(self):
        save = io.StringIO('<savegame><meta><modIds><li>AbC</li><li>Old</li></modIds></meta><game><li Class="Site"><parts/></li><li Class="Site"><parts><li/></parts></li><li Class="Site"/></game></savegame>')
        config = io.StringIO('<ModsConfigData><activeMods><li>abc</li><li>new</li></activeMods></ModsConfigData>')
        self.assertEqual(scan_save(save,config), {'saved_mod_count':2,'active_mod_count':2,'saved_mods_absent_from_config':1,'active_mods_absent_from_save':1,'site_count':3,'explicit_empty_site_parts':1,'sites_missing_parts_node':1})

if __name__ == '__main__':
    unittest.main()
