using System.Numerics;
using System.Reflection;
using HarmonyLib;
using KenshiPorts.UniformScrubber;
using Meitou.Content;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Data.Gameplay.Combat;
using Meitou.Data.Gameplay.Construction;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Combat;
using Meitou.Simulation.Items;
using Meitou.Simulation.Population;
using Meitou.Simulation.Production;

static class Checks
{
    static int _passed;

    static void Check(bool result, string message)
    {
        if (!result) throw new Exception("FAIL: " + message);
        _passed++;
        Console.WriteLine("PASS: " + message);
    }

    public static void Run(string root,string vanillaData)
    {
        var db = new GameDatabase(); foreach(var file in new[]{"gamedata.base","Newwworld.mod","rebirth.mod","Dialogue.mod"})db.Apply(FcsReader.ReadFile(Path.Combine(vanillaData,file)),file); var before=ResearchGate.Unlocked(db,[ResearchGate.DefaultStartId]).ToHashSet();
        var infos = new List<ModInfo>();
        foreach (var name in new[] { "UniformScrubber-Meitou" })
        {
            string file = Path.Combine(root, "Ports-experimentaux", name, name + ".mod");
            db.Apply(FcsReader.ReadFile(file), name + ".mod");
            infos.Add(new ModInfo(name, file, ModSource.Local));
        }
        var runtimeVersion = typeof(ModHost).Assembly.GetName().Version!;
        Console.WriteLine($"Runtime loader: {typeof(ModHost).Assembly.Location}; version {runtimeVersion}");
        var host = ModHost.Load(new ModHostOptions(infos, db, new PopulationData { Db = db, Sites = [], Factions = [] }, () => null,
            GameVersion: new CodeModVersion(runtimeVersion.Major, runtimeVersion.Minor, runtimeVersion.Build)));
        Check(host.Mods.Count == 1 && host.Notices.Count == 0, "Official Meitou 0.27.0 loader loads UniformScrubber");

        var after=ResearchGate.Unlocked(db,[ResearchGate.DefaultStartId]).ToHashSet();
        Check(before.IsSubsetOf(after)&&after.Count==before.Count+1&&after.Contains(ScrubberSystem.StorageRecord),"Integrated research delta unlocks only the dedicated chest and removes no vanilla construction");
        var building=db.Find(ScrubberSystem.StorageRecord)?? throw new InvalidDataException("Missing dedicated chest");
        var native=MachineData.From(db,building)?? throw new InvalidDataException("Missing machine");
        Check(native.HasInventory&&native.StorageWidth==18&&native.StorageHeight==22,"Actual native building definition yields usable 18x22 storage");
        Uniform(native);
        Console.WriteLine($"ALL {_passed} CHECKS PASSED; graphics and full saves were not exercised.");
    }

    static void Uniform(MachineData native)
    {
        var armour = new ItemInstance { Record = "armour", Type = FcsRecordType.Armour, Uniform = "holy-nation", ColourId = "blue",
            Quality = 73, Quantity = 2, Level = 20, Section = "main", StolenFrom = 7 };
        var plain = new ItemInstance { Record = "plain", Type = FcsRecordType.Armour };
        var weapon = new ItemInstance { Record = "weapon", Type = FcsRecordType.Weapon, Uniform = "keep" };
        var grid = new Inventory();
        grid.Items.AddRange([armour, plain, weapon]);
        var machine = new Machine { Site = "test", Data = native, Storage = grid };
        Check(ScrubberSystem.Scrub(machine) == 1 && armour.Uniform == "", "Only tagged armour is cleaned in the exact building ID");
        Check(armour.ColourId == "blue" && armour.Quality == 73 && armour.Quantity == 2 && armour.Level == 20,
            "Dye, quality, quantity and armour level are preserved");
        Check(armour.StolenFrom == 7, "Cleaning a uniform does not erase its stolen-goods mark");
        Check(weapon.Uniform == "keep" && plain.Uniform == "", "Weapons and already clean armour are preserved");
        Check(ScrubberSystem.Scrub(machine) == 0, "Repeated scrubbing has no extra effect");
        armour.Uniform = "must-stay";
        var other = new Machine { Site = "other", Data = new MachineData { Id = "ordinary-chest", Name = "Uniform Scrubber Storage" }, Storage = grid };
        Check(ScrubberSystem.Scrub(other) == 0 && armour.Uniform == "must-stay", "An ordinary chest with the same display name is not affected");
        using var world = new World(new WorldSettings { PublishSnapshots = false }, new FlatGround());
        typeof(MachineRegistry).GetMethod("Add", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.Invoke(world.Machines, [machine]);
        long version = world.Machines.Version;
        new ScrubberSystem().SlowWorld(world);
        Check(armour.Uniform == "" && world.Machines.Version == version + 1, "Serial world phase updates the machine snapshot version");
        new ScrubberSystem().SlowWorld(world);
        Check(world.Machines.Version == version + 1, "No snapshot invalidation when nothing changes");
        var savedKit = typeof(World).Assembly.GetType("Meitou.Simulation.Saving.SavedKit")!;
        var saveMethod = savedKit.GetMethod("FromInventory", BindingFlags.Public | BindingFlags.Static)!;
        var saved = (System.Collections.IEnumerable)saveMethod.Invoke(null, [grid])!;
        var first = saved.Cast<object>().First();
        Check((string?)first.GetType().GetProperty("Uniform")!.GetValue(first) == "", "The engine's save payload retains the cleaned uniform flag");
    }

    sealed class FlatGround : IWalkability
    {
        public float GroundHeight(float x, float z) => 0;
        public bool IsWalkable(float x, float z) => true;
        public PathResult FindPath(Vector3 from, Vector3 to) => new([from, to]);
    }
}



