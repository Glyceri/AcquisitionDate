using System;
using Acquisition.PetNicknames.Hooking;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Nodes;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;

internal abstract unsafe class NoteBookWindowHook<T> : DateTextHook
    where T : struct, IExcelRow<T>
{
    private const int SelectedModeIndex   = 493;
    private const int SelectedMinionIndex = 495;
    
    private NoteBookDateResNode? _noteBookDateResNode;
    
    protected abstract string             NoteBookAddonName { get; }
    protected abstract AcquirableDateType AcquirableDateType { get; }
    
    public NoteBookWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }

    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, NoteBookAddonName, OnFinalize);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostRefresh, NoteBookAddonName, OnReceiveEvent);
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostSetup,   NoteBookAddonName, OnSetup);
    }

    protected override void OnDispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnFinalize);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnReceiveEvent);
        PluginHandlers.AddonLifecycle.UnregisterListener(OnSetup);
    }
    
    protected abstract T? GetValue(uint index);
    protected abstract string? GetName(T? value);
    
    protected override bool HandleConfig(Configuration configuration) 
        => configuration.DrawDatesOnMinionNotebook;
    
    private void OnSetup(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        _noteBookDateResNode = new NoteBookDateResNode();
        _noteBookDateResNode.AttachNode((AtkUnitBase*)addonArgs.Addon.Address);
    }
    
    private void OnFinalize(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        _noteBookDateResNode?.Dispose();
        _noteBookDateResNode = null;
    }
    
    private void OnReceiveEvent(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        if (_noteBookDateResNode == null)
        {
            return;
        }
     
        _noteBookDateResNode.IsVisible = false;
        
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
        
        uint selectedElement = values[(int)(starterIndex + (listSpacer * selectedMinionIndex))].UInt;
        T?   element         = GetValue(selectedElement);
        
        Services.PetLog.LogInfo("Selected Element: " + GetName(element));
        
        if (element == null)
        {
            return;
        }
        
        bool draw = DrawDateString(_noteBookDateResNode.DateTextNode, DrawTextFlags.None, AcquirableDateType, element.Value.RowId);
        
        _noteBookDateResNode.IsVisible = draw;
    }
    
    // TODO: REMOVE VVV
    
    protected override IDatableList GetList(IDatableData userData) 
        => userData.GetDateList(AcquirableDateType);

    protected override void OnHookDetour(BaseNode baseNode, ref AtkUnitBase* baseAddon)
        { }
}
