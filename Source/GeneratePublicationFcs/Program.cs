using System.Text.Json;
using Meitou.Data.Fcs;
if(args.Length!=3)throw new ArgumentException("GPL licensed original .mod, new .mod path, new description required.");
var original=FcsReader.ReadFile(args[0]);
var output=new FcsFile{Author="KaizOrenji",Description=args[2],FileType=original.FileType,Version=1,NextId=original.NextId};
output.Records.AddRange(original.Records);output.Dependencies.AddRange(original.Dependencies);output.References.AddRange(original.References);
FcsWriter.WriteFile(output,args[1]);var read=FcsReader.ReadFile(args[1]);
if(read.Records.Count!=original.Records.Count||!read.Records.Zip(original.Records).All(p=>JsonSerializer.Serialize(p.First)==JsonSerializer.Serialize(p.Second))||!read.Dependencies.SequenceEqual(original.Dependencies)||!read.References.SequenceEqual(original.References)||read.Author!="KaizOrenji"||read.Merge is not null)throw new InvalidDataException("FCS records or publication header mismatch");