using AcquisitionDate.Services.Interfaces;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;
using Lumina.Excel.Sheets;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal class MinionWindowHook : NoteBookWindowHook<Companion>
{
    public MinionWindowHook(IDatabase database, IAcquisitionServices services) 
        : base(database, services)
        { }

    protected override string NoteBookAddonName
        => "MinionNoteBook";
    
    protected override AcquirableDateType AcquirableDateType
        => AcquirableDateType.Minion;
    
    protected override Companion? GetValue(uint index)
        => Services.Sheets.GetCompanion(index);

    protected override string? GetName(Companion? value)
        => value?.Singular.ExtractText();

    protected override bool HandleConfig(Configuration config)
        => config.DrawDatesOnMinionNotebook;
}
