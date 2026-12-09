using System;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Services.Helpers;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;

namespace AcquisitionDate.Hooking.Hooks.ATKHooks;

internal unsafe class ContentsFinderWindowHook : DateTextHook
{
    private static readonly uint[] RepeatableContentIds =
    [
        195,    // Battlehall     
        756,    // Invitational Parlor
        
        199,    // Lovm, Player Battle (Non-RP)
        197,    // Lovm, Player Battle (RP)
        576,    // Lovm, Master Battle
        577,    // Lovm, Master Battle (Hard)
        578,    // Lovm, Master Battle (Extreme)
        198,    // Lovm, Tournament
        579,    // Lovm, Master Tournament
        
        643,    // Mahjong, Novice (Full Ranked Match)
        644,    // Mahjong, Advanced (Full Ranked Match)
        645,    // Mahjong, Four-Player (Full Match, Kuiten Enabled)
        650,    // Mahjong, Four-PLayer (Full Match, Kuiten Disabled)
        
        766,    // Mahjong, Novice, Quick Ranked Match
        767,    // Mahjong, Advanced, Quick Ranked Match
        768,    // Mahjong, Four-Player (Quick Match, Kuiten Enabled)
        769,    // Mahjong, Four-Player (Quick Match, Kuiten Disabled)
        
        862,    // The Palaistra
        863,    // The Vulcanic Heart
        864,    // Cloud Nine (Don't tell Kev I said this, but I HATE this map)
        923,    // The Clockwork Castletown
        978,    // The Red Sands
        1057,   // The Bayside Battlegrounds (Do tell Kev I said this, I HATE this map)
        1113,   // Archeia Harmonias (My favourite map)
        
        127,    // The Borderland Ruins (Secure)
        130,    // Seal Rock (Seize)
        180,    // The Fields of Glory (Shatter)
        701,    // Onsal Hakair (Danshig Naadam)
        1080,   // Worqor Chirteh (Triumph)
        
        227,    // Astragalos
        599,    // Hidden Gorge
    ];
    
    public ContentsFinderWindowHook(IDatabase database, IAcquisitionServices acquisitionServices) 
        : base(database, acquisitionServices)
        { }

    public override void Init()
    {
        PluginHandlers.AddonLifecycle.RegisterListener(AddonEvent.PostReceiveEvent, "ContentsFinder", OnEvent);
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
        
        AgentContentsFinder* agentContentsFinder = (AgentContentsFinder*)AgentModule.Instance()->GetAgentByInternalId(AgentId.ContentsFinder);
        
        if (agentContentsFinder == null)
        {
            return;
        }
        
        ContentsId contentsId = agentContentsFinder->SelectedDuty;
        
        if (contentsId.ContentType == ContentsType.Roulette)
        {
            return;
        }
        
        if (RepeatableContentIds.Contains(contentsId.Id))
        {
            return;
        }
        
        ContentFinderCondition? cfCondition = Services.Sheets.GetContentFinderCondition(contentsId.Id);
        
        if (cfCondition == null)
        {
            return;
        }
        
        uint contentId = cfCondition.Value.Content.RowId;
        bool draw      = DrawDateString(registration.JournalDetailNode.DateTextNode, registration.JournalDetailNode.AltNameNode, DrawTextFlags.AllowAlts, AcquirableDateType.Duty, contentId);

        registration.JournalDetailNode.IsVisible = draw;
    }
    
    protected override bool HandleConfig(Configuration config) 
        => config.DrawDatesOnDutyFinder;
}