#!/usr/bin/env python3
"""AP02 fail-closed stage. Source tree is not a game-loadable mod."""
import argparse
import pathlib
import shutil
import tempfile
import unittest
import xml.etree.ElementTree as ET

HERE = pathlib.Path(__file__).resolve().parent
UPSTREAM = HERE.parent / 'upstream' / 'RP2'
SOURCE_FILES = {'VanillaPlusMod.cs', 'VanillaPlus.csproj'}
PAYLOAD = {'About/About.xml', 'loadFolders.xml', 'LICENSE.md', '1.7/Assemblies/RealisticPlanetMH.dll'}
ABOUT = '''<ModMetaData>
  <name>Realistic Planet MH (AP02 isolation test only)</name>
  <author>Kothliim (RP2 original); MH adaptation</author>
  <packageId>mh.realisticplanetmh</packageId>
  <supportedVersions><li>1.7</li></supportedVersions>
  <description>Internal AP02 isolation test. No custom grid or profile UI yet. Not a release or save migration.</description>
  <incompatibleWith><li>koth.realisticplanets2</li></incompatibleWith>
</ModMetaData>
'''
FOLDERS = '<loadFolders><v1.7><li>/</li><li>1.7</li></v1.7></loadFolders>\n'


def require(ok, message):
    if not ok:
        raise ValueError(message)


def source_policy(source):
    files = {p.name for p in source.iterdir() if p.name not in {'bin', 'obj'}}
    require(files == SOURCE_FILES, 'Unexpected source inputs')
    require(all((source / n).is_file() and not (source / n).is_symlink() for n in files), 'Unsafe source input')
    project = ET.parse(source / 'VanillaPlus.csproj').getroot()
    require(project.attrib == {'Sdk': 'Microsoft.NET.Sdk'}, 'Unexpected SDK')
    for key in ('EnableDefaultItems', 'EnableDefaultCompileItems'):
        require(project.findtext('PropertyGroup/' + key) == 'false', key + ' must be false')
    require([x.attrib for x in project.findall('.//Compile')] == [{'Include': 'VanillaPlusMod.cs'}], 'Compile allowlist changed')
    require([x.attrib for x in project.findall('.//Reference')] == [{'Include': 'Assembly-CSharp'}], 'Reference allowlist changed')
    require(project.findtext('.//Reference/HintPath') == '$(GameRefs)/Assembly-CSharp.dll', 'Unexpected reference path')
    require(project.findtext('.//Reference/Private') == 'false', 'Game assembly must not be copied')
    require(not any(project.findall('.//' + tag) for tag in ('Import', 'ProjectReference', 'PackageReference', 'Exec', 'EmbeddedResource', 'Content')), 'Unexpected build input or execution')


def package_policy(root):
    require(root.name == 'RealisticPlanetMH', 'Wrong mod folder')
    require(not any(p.is_symlink() for p in root.rglob('*')), 'Symlinks not allowed')
    files = {p.relative_to(root).as_posix() for p in root.rglob('*') if p.is_file()}
    require(files == PAYLOAD, 'Unexpected or missing payload: ' + str(files ^ PAYLOAD))
    require((root / 'About/About.xml').read_text() == ABOUT, 'Metadata differs')
    require((root / 'loadFolders.xml').read_text() == FOLDERS, 'Load folders differ')
    require((root / '1.7/Assemblies/RealisticPlanetMH.dll').stat().st_size > 0, 'Empty assembly')


def stage(dll, out, license_file):
    require(not out.exists(), 'Output already exists; use fresh work directory')
    require(out.name == 'RealisticPlanetMH', 'Wrong mod folder')
    require(not out.resolve().is_relative_to(UPSTREAM.resolve()), 'Do not write inside upstream')
    require(not out.resolve().is_relative_to(HERE.resolve()), 'Use separate staging directory')
    source_policy(HERE / 'Source')
    (out / 'About').mkdir(parents=True)
    (out / '1.7/Assemblies').mkdir(parents=True)
    (out / 'About/About.xml').write_text(ABOUT)
    (out / 'loadFolders.xml').write_text(FOLDERS)
    shutil.copyfile(license_file, out / 'LICENSE.md')
    shutil.copyfile(dll, out / '1.7/Assemblies/RealisticPlanetMH.dll')
    package_policy(out)


class IsolationTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.base = pathlib.Path(self.tmp.name)
        self.source = self.base / 'Source'
        shutil.copytree(HERE / 'Source', self.source, ignore=shutil.ignore_patterns('bin', 'obj'))
        self.dll = self.base / 'dummy.dll'
        self.dll.write_bytes(b'package-policy fixture, not a game assembly')
        self.out = self.base / 'RealisticPlanetMH'
        stage(self.dll, self.out, UPSTREAM / 'LICENSE.md')

    def tearDown(self):
        self.tmp.cleanup()

    def test_baseline(self):
        source_policy(self.source)
        package_policy(self.out)

    def test_extra_source(self):
        (self.source / 'Terrain.cs').touch()
        with self.assertRaises(ValueError): source_policy(self.source)

    def test_glob(self):
        p = self.source / 'VanillaPlus.csproj'
        p.write_text(p.read_text().replace('VanillaPlusMod.cs', '**/*.cs'))
        with self.assertRaises(ValueError): source_policy(self.source)

    def test_reference(self):
        p = self.source / 'VanillaPlus.csproj'
        p.write_text(p.read_text().replace('</ItemGroup>', '<Reference Include="RealisticPlanets2"/></ItemGroup>'))
        with self.assertRaises(ValueError): source_policy(self.source)

    def test_default_compile(self):
        p = self.source / 'VanillaPlus.csproj'
        p.write_text(p.read_text().replace('<EnableDefaultCompileItems>false', '<EnableDefaultCompileItems>true'))
        with self.assertRaises(ValueError): source_policy(self.source)

    def test_old_assembly(self):
        (self.out / '1.7/Assemblies/RealisticPlanets2.dll').touch()
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_shim(self):
        (self.out / '1.7/Assemblies/MapModeFramework.dll').touch()
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_def(self):
        p = self.out / '1.7/Defs/BiomeDefs/RP_Steppe.xml'
        p.parent.mkdir(parents=True); p.touch()
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_xml_patch(self):
        p = self.out / '1.7/Patches/Compat.xml'
        p.parent.mkdir(parents=True); p.touch()
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_load_folders(self):
        (self.out / 'loadFolders.xml').write_text('<loadFolders><v1.7><li>upstream/RP2</li></v1.7></loadFolders>')
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_symlink(self):
        (self.out / 'extra').symlink_to(self.dll)
        with self.assertRaises(ValueError): package_policy(self.out)

    def test_no_overwrite(self):
        with self.assertRaises(ValueError): stage(self.dll, self.out, UPSTREAM / 'LICENSE.md')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--stage', nargs=2, type=pathlib.Path, metavar=('DLL', 'OUT'))
    args = p.parse_args()
    if args.stage:
        stage(*args.stage, UPSTREAM / 'LICENSE.md')
        print('PASS AP02 exact package allowlist (4 files); DLL must separately pass IL audit.')
    else:
        unittest.main(argv=[__file__], verbosity=2)
