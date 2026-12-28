# Build and verify 0.1.1
Requires .NET 11 SDK, original GPL-covered UniformScrubber .mod reference, Meitou 0.27.0 and local Kenshi data (read-only). No upstream DLL or artwork is shipped.

PowerShell from this folder:
```powershell
$meitou = 'C:\path\to\Meitou-0.27.0'
$vanilla = 'C:\path\to\Kenshi\data'
$original = 'C:\path\to\GPL-original\UniformScrubber.mod'
dotnet run --project Source/GeneratePublicationFcs/GeneratePublicationFcs.csproj -c Release "-p:GameDir=$meitou" "-p:ReferenceDir=$meitou" -- $original UniformScrubber-Meitou.mod Workshop-description.txt $vanilla
dotnet build Source/UniformScrubber/UniformScrubber.csproj -c Release "-p:GameDir=$meitou" "-p:ReferenceDir=$meitou" -p:DebugType=None -p:DebugSymbols=false "-p:PathMap=$PWD=/src"
```
Copy only the generated data file, plug-in assembly and meitou.json into Fixture/Ports-experimentaux/UniformScrubber-Meitou for verification.
```powershell
dotnet run --project Source/Verification/Verification.csproj -c Release "-p:GameDir=$meitou" "-p:ReferenceDir=$meitou" -- $meitou Fixture $vanilla
```
The generator authors one minimal additive research record; it checks against the actual installed vanilla FCS data that no existing default-start unlock disappears and the chest is the only addition. The optional historical separate delta is not part of this package. Distribute only the generated .mod, exact plugin DLL, manifest, complete corresponding source, GPL license, README and notices. No upstream DLL or assets.
