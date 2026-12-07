using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Nodes;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks.Bases;

internal abstract unsafe class OrchestrionEditWindowHook : DateTextHook
{
    protected OrchestrionEditWindowHook(IDatabase database, IAcquisitionServices acquisitionServices)
        : base(database, acquisitionServices)
        { }
    
    public sealed override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostDraw, AddonName, OnDraw);
    }

    public override void Dispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnDraw);    
    }
    
    protected abstract string AddonName            { get; }
    protected abstract int    AmountOfListRenderers { get; }
    
    protected override bool HandleConfig(Configuration configuration) 
        => configuration.DrawDatesOnOrchestrion;
    
    private void OnDraw(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        AtkUnitBase* unitBase = (AtkUnitBase*)addonArgs.Addon.Address;
        
        if (unitBase == null)
        {
            return;
        }
        
        AtkComponentList* cList = unitBase->GetComponentListById(27);
        
        if (cList == null)
        {
            return;
        }

        for (int i = 0; i < AmountOfListRenderers; i++)
        {
            AtkComponentListItemRenderer* renderer = cList->GetItemRenderer(i);
            
            if (renderer == null)
            {
                continue;
            }
            
            AtkResNode* baseResNode = renderer->GetNodeById(OrchestrionDateResNode.NODE_ID);
            
            if (baseResNode == null)
            {
                new OrchestrionDateResNode()
                    .AttachNode(renderer->AtkResNode);
            }
            
            baseResNode = renderer->GetNodeById(OrchestrionDateResNode.NODE_ID);
            
            if (baseResNode == null)
            {
                continue;
            }
            
            baseResNode->ToggleVisibility(false);
            
            AtkTextNode* dateTextNode = renderer->GetTextNodeById(OrchestrionDateResNode.DATE_TEXT_NODE_ID);
            
            if (dateTextNode == null)
            {
                continue;
            }
            
            AtkTextNode* songTextNode = renderer->GetTextNodeById(6);
            
            if (songTextNode == null)
            {
                continue;
            }
            
            if (!songTextNode->OriginalTextPointer.HasValue)
            {
                continue;
            }
            
            Orchestrion? orchestrion = Services.Sheets.GetOrchestrionByName(songTextNode->OriginalTextPointer.ExtractText());
            
            if (orchestrion == null)
            {
                continue;
            }
            
            bool draw = DrawDateString(dateTextNode, DrawTextFlags.DisallowQuestionmarks, AcquirableDateType.Orchestrion, orchestrion.Value.RowId);
            
            baseResNode->ToggleVisibility(draw);
            songTextNode->SetYFloat(draw ? 4 : 0);
        }
    }
}