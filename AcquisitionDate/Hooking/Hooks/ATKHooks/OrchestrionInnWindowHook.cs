using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;
using AcquisitionDate.Services.Interfaces;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal class OrchestrionInnWindowHook : OrchestrionEditWindowHook
{
    public OrchestrionInnWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }
    
    protected override string AddonName
        => "OrchestrionINN";

    protected override int AmountOfListRenderers
        => 20;
}