# Build the port from source

Requirements: .NET 11 SDK (tested with 11.0.100), and the official [MeitouClient 0.53.0 Windows release](https://github.com/VlcekM/MeitouClient/releases/tag/v0.53.0) extracted locally. The port references the user's own Meitou assemblies and Harmony; none are redistributed. PowerShell from this folder:

```powershell
$meitou = 'C:\path\to\Meitou-0.53.0-win-x64'
dotnet build Source/UniformScrubber/UniformScrubber.csproj -c Release "-p:GameDir=$meitou" "-p:ReferenceDir=$meitou" -p:DebugType=None -p:DebugSymbols=false "-p:PathMap=$PWD=/src"
```

The output is `Source/UniformScrubber/bin/Release/net11.0/UniformScrubber.Meitou.dll`. Package only that assembly, `UniformScrubber-Meitou.mod`, `meitou.json`, README, notices, license and corresponding source. Do not copy the SDK, Meitou assemblies, PDB files, original RE_Kenshi DLL, or any unrelated assets. Create the mod folder with the name `UniformScrubber-Meitou`; install this edition only and enable it on a disposable test profile. The FCS `.mod` is the GPL-covered data from the original mod. It is the game's native editable FCS data format, not a program/DLL.

The release manifest intentionally pins **exactly 0.53.0**. CPU fixture tests against official 0.53.0 runtime libraries passed. The full game and graphics remain unvalidated. Test code is included for examination; the internal CPU fixture reuses the official 0.53 loader and minimal synthetic data. Uniform's optional construction fixture additionally uses a local research patch not included as part of this core release.

The mod folder and FCS filename for publication must be UniformScrubber-Meitou and UniformScrubber-Meitou.mod. No _*.info file is shipped; create a new Workshop item, never update the original author's item. To reproduce the new FCS header, use the GeneratePublicationFcs project with the GPL original binary data as input, output name UniformScrubber-Meitou.mod, and an independent credit-bearing description. It preserves the native data records and strips old editor merge metadata.

```powershell
dotnet run --project Source/GeneratePublicationFcs/GeneratePublicationFcs.csproj -c Release "-p:GameDir=$meitou" -- 'path-to-original-GPL.mod' 'UniformScrubber-Meitou.mod' 'Workshop-description.txt'
```

The publication header contains the complete description from Workshop-description.txt; do not edit the description in FCS. Native records and references are unchanged.
