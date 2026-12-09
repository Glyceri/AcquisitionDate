using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Services.Helpers;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class QuestJournalWindowHook : DateTextHook
{
    private const uint SelectedQuestIdIndex = 1750;
    
    public QuestJournalWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }

    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostRequestedUpdate, "Journal", OnRefresh);
    }

    public override void Dispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnRefresh);
    }
    
    private void OnRefresh(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        AtkUnitBase* addonJournal = (AtkUnitBase*)addonArgs.Addon.Address;
        
        if (addonJournal == null)
        {
            return;
        }
        
        if (!Services.JournalLinkHandler.GetJournal(addonJournal, out JournalDetailRegistration? journalDetail))
        {
            return;
        }
        
        journalDetail.JournalDetailNode.IsVisible = false;
        
        NumberArrayData* numberArrayData = AtkStage.Instance()->GetNumberArrayData(NumberArrayType.Journal);
        
        if (numberArrayData == null)
        {
            return;
        }
        
        if (numberArrayData->Size <= SelectedQuestIdIndex)
        {
            return;
        }
        
        int selectedQuestId = numberArrayData->IntArray[SelectedQuestIdIndex];
        
        if (selectedQuestId < 0)
        {
            return;
        }
        
        Quest? quest = Services.Sheets.GetQuest((uint)selectedQuestId);
        
        if (quest == null)
        {
            return;
        }
        
        bool draw = DrawDateString(journalDetail.JournalDetailNode.DateTextNode, journalDetail.JournalDetailNode.AltNameNode, DrawTextFlags.AllowAlts | DrawTextFlags.DisallowQuestionmarks, AcquirableDateType.Quest, quest.Value.RowId);
        
        journalDetail.JournalDetailNode.IsVisible = draw;
    }
    
    protected override bool HandleConfig(Configuration configuration) 
        => configuration.DrawDatesOnQuestJournal;
}