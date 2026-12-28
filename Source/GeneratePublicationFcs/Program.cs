using System.Text.Json;
using Meitou.Data.Fcs;
using Meitou.Data;
using Meitou.Data.Gameplay.Construction;
if(args.Length!=4)throw new ArgumentException("GPL core .mod, target .mod, description, vanilla data folder required.");
var original=FcsReader.ReadFile(args[0]);
var delta=new FcsRecord{Type=(int)FcsRecordType.Research,StringId=ResearchGate.DefaultStartId,Name="_Default Start"}; delta.References["enable buildings"]=[new FcsReference("re_uniform_scrubber_storage",0,0,0)];
var description=File.ReadAllText(args[2]).Trim();
if(original.Records.Count!=1)throw new InvalidDataException("Unexpected source count");
var output=new FcsFile{Author="KaizOrenji",Description=description,FileType=original.FileType,Version=2,NextId=original.NextId};
output.Records.AddRange(original.Records);output.Records.Add(delta);
output.Dependencies.AddRange(original.Dependencies);output.References.AddRange(original.References);
FcsWriter.WriteFile(output,args[1]); var read=FcsReader.ReadFile(args[1]);
if(read.Records.Count!=2||!read.Records.Zip(output.Records).All(p=>JsonSerializer.Serialize(p.First)==JsonSerializer.Serialize(p.Second))||!read.Dependencies.SequenceEqual(original.Dependencies)||!read.References.SequenceEqual(original.References)||read.Merge is not null)throw new InvalidDataException("FCS merge or metadata mismatch");
var db=new GameDatabase();
foreach(var file in new[]{"gamedata.base","Newwworld.mod","rebirth.mod","Dialogue.mod"})db.Apply(FcsReader.ReadFile(Path.Combine(args[3],file)),file);
var start=new[]{ResearchGate.DefaultStartId};
var before=ResearchGate.Unlocked(db,start).ToHashSet();
db.Apply(read,"UniformScrubber-Meitou.mod");
var after=ResearchGate.Unlocked(db,start).ToHashSet();
if(!after.Contains("re_uniform_scrubber_storage")||!before.IsSubsetOf(after)||after.Count!=before.Count+1)throw new InvalidDataException("Default Start changed unexpectedly: " + before.Count + " to " + after.Count + " lost:"+string.Join(",",before.Except(after)));
Console.WriteLine(JsonSerializer.Serialize(new{read.Author,Records=read.Records.Count,Dependencies=read.Dependencies.ToArray(),References=read.References.ToArray(),DefaultStartBefore=before.Count,DefaultStartAfter=after.Count,OnlyAdded=after.Except(before).ToArray()}));
var building=db.Find("re_uniform_scrubber_storage") ?? throw new InvalidDataException("Building missing");
var machine=MachineData.From(db,building) ?? throw new InvalidDataException("Native machine definition missing");
Console.WriteLine(JsonSerializer.Serialize(new{machine.Id,machine.Name,machine.HasInventory,machine.StorageWidth,machine.StorageHeight}));
if(!machine.HasInventory||machine.StorageWidth<=0||machine.StorageHeight<=0)throw new InvalidDataException("Native machine has no usable inventory");


