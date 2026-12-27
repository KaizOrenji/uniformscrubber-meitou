using Meitou.Data.Fcs;
using Meitou.Game.Ui;
using Meitou.Localisation;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Production;

namespace KenshiPorts.UniformScrubber;

/// <summary>Independent implementation of SpaceWesus's documented storage behaviour.</summary>
public sealed class ScrubberMod : IMod, IUiExtension
{
    public string Id => "uniform-scrubber-text";

    public void Initialize(ModContext context)
    {
        if (context.Data.Find(ScrubberSystem.StorageRecord) is not { Type: FcsRecordType.Building })
            throw new InvalidDataException("The original UniformScrubber building record is missing.");

        context.AddSystem("scrubber", _ => new ScrubberSystem(), SystemAnchor.End);
        if (context.Language.Equals("fr_FR", StringComparison.OrdinalIgnoreCase))
            context.AddUi(this);
        context.Log("Uniform Scrubber storage enabled.");
    }

    public void Register(UiRegistration registration) => registration.AddText(text =>
        text.Kind == ShownTextKind.Record && text.Key == ScrubberSystem.StorageRecord
            ? text.Field switch
            {
                "name" => "Coffre de nettoyage des uniformes",
                "description" => "Coffre pour v�tements et armures.",
                _ => null
            }
            : null);
}

/// <summary>Works only in the serial phase; the engine saves the changed Uniform field. No mod-specific state is kept.</summary>
public sealed class ScrubberSystem : ITickSystem
{
    public const string StorageRecord = "re_uniform_scrubber_storage";

    public void SlowWorld(World world)
    {
        bool changed = false;
        var machines = world.Machines.All;
        for (int i = 0; i < machines.Count; i++) changed |= Scrub(machines[i]) > 0;
        if (changed) world.Machines.Touch();
    }

    /// <summary>Returns how many armour instances were cleaned. Dyes, stolen ownership, quality and quantities are preserved.</summary>
    public static int Scrub(Machine machine)
    {
        if (machine.Data.Id != StorageRecord || machine.Storage is null) return 0;

        int count = 0;
        foreach (var item in machine.Storage.Items)
        {
            if (item.Type != FcsRecordType.Armour || item.Uniform.Length == 0) continue;
            item.Uniform = "";
            count++;
        }
        return count;
    }
}
