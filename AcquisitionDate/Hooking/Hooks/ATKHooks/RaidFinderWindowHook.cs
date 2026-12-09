using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Services.Helpers;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class RaidFinderWindowHook : DateTextHook
{
    public RaidFinderWindowHook(IDatabase database, IAcquisitionServices acquisitionServices) 
        : base(database, acquisitionServices)
        { }
    
    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostReceiveEvent, "RaidFinder", OnEvent);
    }

    public override void Dispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnEvent);
    }
    
    private void OnEvent(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        AtkUnitBase* addon = (AtkUnitBase*)addonArgs.Addon.Address;
        
        if (addon == null)
        {
            return;
        }
        
        if (!Services.JournalLinkHandler.GetJournal(addon, out JournalDetailRegistration? registration))
        {
            return;
        }
        
        registration.JournalDetailNode.IsVisible = false;
        
        AgentRaidFinder* agentContentsFinder = (AgentRaidFinder*)AgentModule.Instance()->GetAgentByInternalId(AgentId.RaidFinder);
        
        if (agentContentsFinder == null)
        {
            return;
        }
        
        bool draw = DrawDateString(registration.JournalDetailNode.DateTextNode, registration.JournalDetailNode.AltNameNode, DrawTextFlags.AllowAlts, AcquirableDateType.Duty, (uint)agentContentsFinder->InterfaceSub.SelectedDutyId);
        
        registration.JournalDetailNode.IsVisible = draw;
    }

    protected override bool HandleConfig(Configuration config) 
        => config.DrawDatesOnDutyFinder;
}