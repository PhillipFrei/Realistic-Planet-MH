"""AP11d package, same whitelist and original notices as 0.2.12."""
import argparse, pathlib
import package_0212 as previous
previous.NAMES[previous.MAIN]='RealisticPlanetMH-0.2.13-experimental-RW1.7.zip'
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('main',type=pathlib.Path)
p.add_argument('prepared',type=pathlib.Path)
p.add_argument('output',type=pathlib.Path)
a=p.parse_args()
previous.require(not a.output.exists(), 'Use a fresh output directory')
previous.require(not a.output.resolve().is_relative_to(previous.ROOT.resolve()), 'Do not write inside repository or reference directories')
data=previous.payload(previous.MAIN,a.main,a.prepared)
about=previous.MAIN+'/About/About.xml'
data[about]=data[about].replace(b'0.2.12',b'0.2.13').replace(b'Experimental AP11 build:',b'Experimental AP11d build: RP2 random coverage, tilt, mountain and optional GL cave values restored. Inactive preset values remain visible.')
notice=previous.MAIN+'/LICENSE.md'
data[notice]=data[notice].replace(b'AP11, MH 0.2.12',b'AP11d, MH 0.2.13',1)
previous.test_negative(data)
a.output.mkdir(parents=True)
previous.write_zip(a.output,previous.MAIN,data)
