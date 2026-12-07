using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;
using AcquisitionDate.Services.Interfaces;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal class OrchestrionPlayListSelectWindowHook : OrchestrionEditWindowHook
{
    public OrchestrionPlayListSelectWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }
    
    protected override string AddonName
        => "OrchestrionPlayListSelect";

    protected override int AmountOfListRenderers
        => 26;
}