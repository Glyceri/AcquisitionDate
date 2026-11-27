using System;
using Dalamud.Game.Addon.Lifecycle;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AcquisitionDate.Services.Interfaces;
using AcquisitionDate.Database.Interfaces;
using Acquisition.PetNicknames.Hooking;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Nodes;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Lumina.Excel.Sheets;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class MinionWindowHook : DateTextHook
{
    private const int SelectedModeIndex   = 493;
    private const int SelectedMinionIndex = 495;
    
    private MinionGuideDateResNode? _minionGuideDateResNode;
    
    public MinionWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }

    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize,      "MinionNoteBook", OnFinalize);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostReceiveEvent, "MinionNoteBook", OnReceiveEvent);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,        "MinionNoteBook", OnSetup);
    }

    protected override void OnDispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnFinalize);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnReceiveEvent);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnSetup);
    }
    
    protected override bool HandleConfig(Configuration configuration) 
        => configuration.DrawDatesOnMinionNotebook;
    
    private void OnSetup(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        _minionGuideDateResNode = new MinionGuideDateResNode();
        _minionGuideDateResNode.AttachNode((AtkUnitBase*)addonArgs.Addon.Address);
    }
    
    private void OnFinalize(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        _minionGuideDateResNode?.Dispose();
        _minionGuideDateResNode = null;
    }
    
    private void OnReceiveEvent(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        if (_minionGuideDateResNode == null)
        {
            return;
        }
     
        _minionGuideDateResNode.IsVisible = false;
        
        AtkUnitBase* minionNoteBook = (AtkUnitBase*)addonArgs.Addon.Address;
        
        if (minionNoteBook == null)
        {
            return;
        }
        
        Span<AtkValue> values       = minionNoteBook->AtkValuesSpan;
        int            valuesLength = values.Length;
        
        if (valuesLength <= SelectedMinionIndex)
        {
            return;
        }
        
        uint selectedMinionIndex = values[SelectedMinionIndex].UInt;
        
        if (selectedMinionIndex >= 30)
        {
            return;
        }
        
        uint starterIndex = 8;
        uint listSpacer   = 8;
        
        if (values[SelectedModeIndex].UInt == 3)
        {
            starterIndex = 251;
            listSpacer   = 8;
        }
        
        uint       selectedMinion = values[(int)(starterIndex + (listSpacer * selectedMinionIndex))].UInt;
        Companion? companion      = Services.Sheets.GetCompanion(selectedMinion);
        
        if (companion == null)
        {
            return;
        }
        
        bool draw = DrawDateString(_minionGuideDateResNode.DateTextNode, DrawTextFlags.None, AcquirableDateType.Minion, companion.Value.RowId);
        
        _minionGuideDateResNode.IsVisible = draw;
    }
    
    // TODO: REMOVE VVV
    
    protected override IDatableList GetList(IDatableData userData) 
        => userData.GetDateList(AcquirableDateType.Minion);

    protected override unsafe void OnHookDetour(BaseNode baseNode, ref AtkUnitBase* baseAddon)
        { }
}
