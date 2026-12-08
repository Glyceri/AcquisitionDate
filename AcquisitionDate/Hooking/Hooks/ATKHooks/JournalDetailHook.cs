using AcquisitionDate.Nodes;
using AcquisitionDate.Services.Helpers;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class JournalDetailHook : HookableElement
{
    private readonly IAcquisitionServices Services;
    
    public JournalDetailHook(IAcquisitionServices services)
    {
        Services = services;
    }
    
    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,   "Journal",        OnSetup);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,   "ContentsFinder", OnSetup);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,   "RaidFinder",     OnSetup);
        
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, "Journal",        OnFinalize);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, "ContentsFinder", OnFinalize);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, "RaidFinder",     OnFinalize);
        
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,   "JournalDetail",  OnJournalDetailSetup);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, "JournalDetail",  OnJournalDetailFinalize);
    }

    public override void Dispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnSetup);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnFinalize);
        
        PluginHandlers.AddonLifecycle.UnregisterListener(OnJournalDetailSetup);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnJournalDetailFinalize);
    }
    
    private void OnSetup(AddonEvent addonEvent, AddonArgs args)
    {
        AtkUnitBase* baseAddon = (AtkUnitBase*)args.Addon.Address;
        
        if (baseAddon == null)
        {
            return;
        }
        
        Services.JournalLinkHandler.RegisterParent(baseAddon->Id, baseAddon);
    }
    
    private void OnFinalize(AddonEvent addonEvent, AddonArgs args)
    {
        AtkUnitBase* baseAddon = (AtkUnitBase*)args.Addon.Address;
        
        if (baseAddon == null)
        {
            return;
        }
        
        Services.JournalLinkHandler.UnregisterParent(baseAddon->Id);
    }
    
    private void OnJournalDetailSetup(AddonEvent addonEvent, AddonArgs args)
    {
        AtkUnitBase* journalDetail = (AtkUnitBase*)args.Addon.Address;
        
        if (journalDetail == null)
        {
            return;
        }
        
        JournalDetailNode journalDetailNode = new JournalDetailNode();
        
        journalDetailNode.AttachNode(journalDetail);
        
        Services.JournalLinkHandler.RegisterJournal(journalDetail->HostId, new JournalDetailRegistration(journalDetail, journalDetailNode));
    }
    
    private void OnJournalDetailFinalize(AddonEvent addonEvent, AddonArgs args)
    {
        AtkUnitBase* journalDetail = (AtkUnitBase*)args.Addon.Address;
        
        if (journalDetail == null)
        {
            return;
        }
        
        Services.JournalLinkHandler.UnregisterJournal(journalDetail->HostId);
    }
}