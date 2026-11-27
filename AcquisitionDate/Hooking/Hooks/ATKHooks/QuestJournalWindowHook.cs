using System.Runtime.InteropServices;
using Acquisition.PetNicknames.Hooking;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class QuestJournalWindowHook : DateTextHook
{
    public QuestJournalWindowHook(IDatabase database, IAcquisitionServices services)
        : base(database, services)
        { }

    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostRequestedUpdate, "Journal", OnRefresh);
    }

    protected override void OnDispose()
    {
        PluginHandlers.AddonLifecycle.UnregisterListener(OnRefresh);
    }
    
    private void OnRefresh(AddonEvent addonEvent, AddonArgs addonArgs)
    {
        AgentQuestJournal* questJournal = (AgentQuestJournal*)AgentModule.Instance()->GetAgentByInternalId(AgentId.QuestJournal);
        
        if (questJournal == null)
        {
            return;
        }
        
        if (!questJournal->IsDisplayingCompletedQuests)
        {
            if (questJournal->SelectedQuestType != 1)
            {
                return;
            }
            
            // TODO: Draw text using: questJournal->SelectedQuestId (Disallow ????, but do allow alts)
        }
        else
        {
            // TODO: Already finished. (I dont know how to get the selected quest type from here yet...
        }
        
        MyAgentQuestJournal* myAgentQuestJournal = (MyAgentQuestJournal*)questJournal;
        
        Services.PetLog.LogFatal((nint)questJournal);
        
        Services.PetLog.LogFatal("Quest Type: " + questJournal->SelectedQuestType); // 1 = normal quests, 2 = leves,
        Services.PetLog.LogFatal("Completed Quest Type: " + myAgentQuestJournal->CompletedQuestType); // 1 = normal quests, 2 = leves,
        Services.PetLog.LogFatal("Quest Id: " + questJournal->SelectedQuestId);
        Services.PetLog.LogFatal("Genre: " + questJournal->SelectedGenreIndex);
    }

    [StructLayout(LayoutKind.Explicit)]
    struct MyAgentQuestJournal
    {
        [FieldOffset(172)]
        public uint CompletedQuestType;
    }
    
    protected override bool HandleConfig(Configuration configuration) 
        => configuration.DrawDatesOnQuestJournal;

    // TODO: Remove VVVV
    
    protected override IDatableList GetList(IDatableData userData)
        => userData.GetDateList(AcquirableDateType.Quest);

    protected override void OnHookDetour(BaseNode baseNode, ref AtkUnitBase* baseaddon)
    { }
}