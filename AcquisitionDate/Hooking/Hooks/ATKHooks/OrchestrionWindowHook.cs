using AcquisitionDate.Services.Interfaces;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal class OrchestrionWindowHook : OrchestrionEditWindowHook
{
    public OrchestrionWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }
    
    protected override string AddonName
        => "Orchestrion";
    
    protected override int AmountOfListRenderers
        => 20;
}
