#!/usr/bin/env python3
"""Read-only, offline AP08/AP09 diagnostic. No raw saves or log lines in output."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET

HEADER = re.compile(r'^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d\.\d+\s+(?:TRACE|DEBUG|INFO|WARN|ERROR|FATAL)\b')
MISSING = re.compile(r'Could not load reference to ([\w.]+) named (\S+)')
REF = re.compile(r'\[Ref ([0-9A-Fa-f]+)\]')

def classify_event(lines):
    block = '\n'.join(lines)
    refs = REF.findall(block)
    result = []
    if 'Could not regenerate WorldLayer' in block and 'Site.get_MainSitePartDef' in block and 'WorldDrawLayer_WorldObjects' in block:
        result.append('site_layer_failure')
    if 'Site without any SitePart' in block:
        result.append('empty_site_warning')
    if 'SortByExpandingIconPriority' in block and 'WorldInterfaceOnGUI' in block and 'NullReferenceException' in block:
        result.append('world_gui_sort_failure')
        if 'Faction.get_IsPlayer' in block:
            result.append('world_gui_sort_faction_failure')
    if 'Building_ShipBridge.UpdateUI' in block and 'Building_ShipBridge.Tick' in block and 'NullReferenceException' in block:
        result.append('sos2_bridge_tick_failure')
    if 'Map Preview' in block and 'Save Our Ship 2' in block and 'potential conflict' in block:
        result.append('map_preview_sos2_warning')
    return result, refs

def scan_log(stream):
    missing = Counter()
    categories = Counter()
    refs_by_category = {}
    starts = set()
    measurements = 0
    event = []
    def flush():
        if not event:
            return
        names, refs = classify_event(event)
        for name in names:
            categories[name] += 1
            refs_by_category.setdefault(name, set()).update(refs)
    for line in stream:
        if HEADER.match(line):
            flush()
            event = []
        event.append(line.rstrip('\n'))
        for m in MISSING.finditer(line):
            missing[m.groups()] += 1
        if '[MH AP05 WORLD]' in line:
            measurements += 1
        if 'Geometry and local elevation hooks registered: 4 targets' in line:
            starts.add('geometry_4')
        if '3 UI hooks registered; Vanilla+ only' in line:
            starts.add('ui_3')
    flush()
    return {'missing_def_occurrences': sum(missing.values()),
            'distinct_missing_defs': len(missing),
            'rp_prefixed_missing_defs': sum(name.startswith('RP_') for _, name in missing),
            'missing_by_type': dict(sorted(Counter(t for t, _ in missing).items())),
            'events': dict(sorted(categories.items())),
            'refs_by_category': {k: sorted(v) for k,v in sorted(refs_by_category.items())},
            'mh_registration_markers': sorted(starts),
            'world_measurement_markers': measurements}

def scan_save(save, config):
    root = ET.parse(save).getroot()
    cfg = ET.parse(config).getroot()
    def ids(nodes):
        if nodes is None:
            raise ValueError('Missing mod list; cannot compare')
        return {n.text.strip().lower() for n in nodes if n.text and n.text.strip()}
    saved = ids(root.find('meta/modIds'))
    active = ids(cfg.find('activeMods'))
    sites = [n for n in root.iter('li') if n.get('Class') in ('Site','RimWorld.Planet.Site')]
    empty = [n for n in sites if (n.find('parts') is not None and len(n.find('parts')) == 0)]
    absent = [n for n in sites if n.find('parts') is None]
    return {'saved_mod_count': len(saved), 'active_mod_count': len(active),
            'saved_mods_absent_from_config': len(saved-active),
            'active_mods_absent_from_save': len(active-saved),
            'site_count': len(sites), 'explicit_empty_site_parts': len(empty),
            'sites_missing_parts_node': len(absent)}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--log', required=True, type=Path)
    parser.add_argument('--save', type=Path)
    parser.add_argument('--config', type=Path)
    args = parser.parse_args()
    if bool(args.save) != bool(args.config):
        parser.error('--save and --config must be supplied together')
    with args.log.open(encoding='utf-8', errors='replace') as stream:
        report = {'log': scan_log(stream)}
    if args.save:
        report['save_config'] = scan_save(args.save, args.config)
    print(json.dumps(report, indent=2, sort_keys=True))

if __name__ == '__main__':
    main()
