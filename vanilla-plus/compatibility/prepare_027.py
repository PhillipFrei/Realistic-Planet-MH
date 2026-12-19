import prepare_026
from prepare_026 import p,HERE,edit,shutil
shutil.copyfile(HERE/'PausedOrbit027.cs',p/'PausedOrbitRendering.cs')
shutil.copyfile(HERE/'ZoomDecision.cs',p/'ZoomDecision.cs')
edit(p,'VanillaPlus.csproj',[('<Compile Include="Mountains.cs" />','<Compile Include="Mountains.cs" /><Compile Include="ZoomDecision.cs" />')])
edit(p,'GeometryHooks.cs',[('0.2.6 AP05','0.2.7 AP01')])
edit(p,'VanillaPlusMod.cs',[('Opt-in experiment. Only the inspected game/SOS2 versions; compare off/on during AP04.', 'Experimental: synchronize orbital meshes and refresh missing zoom updates while paused.')])
