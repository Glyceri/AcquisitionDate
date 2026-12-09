using Lumina.Excel.Sheets;

namespace AcquisitionDate.Services.Interfaces;

internal interface ISheets
{
    Quest[]                  AllQuests                  { get; }
    Item[]                   AllItems                   { get; }
    Achievement[]            AllAchievements            { get; }
    ContentFinderCondition[] AllContentFinderConditions { get; }
    FishParameter[]          AllFishies                 { get; }
    SpearfishingItem[]       AllSpearFishies            { get; }
    ClassJob[]               AllClassJobs               { get; }
    Emote[]                  AllEmotes                  { get; }

    string? GetWorldName(ushort worldId);
    uint? GetWorldId(string worldName);

    Quest? GetQuest(string name, string journalGroup);
    Quest? GetQuest(string name);
    Quest? GetQuest(uint id);
    Achievement? GetAchievement(string name);
    Achievement? GetAchievementById(uint id);
    
    Companion? GetCompanion(uint id);
    Companion? GetCompanionByIcon(uint icon);
    Companion? GetCompanionByName(string name);
    
    Mount? GetMountByName(string name);
    Mount? GetMount(uint id);
    
    Glasses? GetGlassesByName(string name);
    Glasses? GetGlassesById(uint id);
    Glasses? GetGlassesByIconId(uint iconId);
    Ornament? GetOrnamentByName(string name);
    Ornament? GetOrnamentById(uint id);
    Ornament? GetOrnamentByIconId(uint iconId);
    Orchestrion? GetOrchestrionByName(string name);
    Orchestrion? GetOrchestrionById(uint id);
    
    ContentFinderCondition? GetContentFinderCondition(uint id);

    ClassJob? GetClassJob(uint id);
    Adventure? GetAdventureByIndex(uint index);
    Emote? GetEmoteById(uint id);
    JournalCategory? GetJournalCategory(uint index);
}
