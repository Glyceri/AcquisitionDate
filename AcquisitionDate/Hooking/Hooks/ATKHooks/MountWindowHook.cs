using AcquisitionDate.Services.Interfaces;
using AcquisitionDate.Database.Interfaces;
using Lumina.Excel.Sheets;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal class MountWindowHook : NoteBookWindowHook<Mount>
{
    public MountWindowHook(IDatabase database, IAcquisitionServices services) 
        : base(database, services)
        { }

    protected override string NoteBookAddonName
        => "MountNoteBook";
    
    protected override AcquirableDateType AcquirableDateType
        => AcquirableDateType.Mount;
    
    protected override Mount? GetValue(uint index)
        => Services.Sheets.GetMount(index);
    
    protected override string? GetName(Mount? value)
        => value?.Singular.ExtractText();
    
    protected override bool HandleConfig(Configuration config)
        => config.DrawDatesOnMountNotebook;
}
