using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.DirtySystem.Interfaces;
using AcquisitionDate.Serializiation;
using AcquisitionDate.Services.Interfaces;

namespace AcquisitionDate.Database;

internal class DatableData : IDatableData
{
    private readonly IDatableList[] _allDatableData = new IDatableList[(int)AcquirableDateType.COUNT];

    public ulong  ContentId              { get; private set; }
    public string Name                   { get; private set; } = string.Empty;
    public ushort Homeworld              { get; private set; }
    public string HomeworldName          { get; private set; } = string.Empty;
    public ulong? LodestoneId            { get; private set; } = null;
    public bool   HasSearchedLodestoneId { get; private set; } = false;

    private readonly IAcquisitionServices Services;
    private readonly IDirtySetter         DirtySetter;

    public DatableData(
        IAcquisitionServices services,
        IDirtySetter dirtySetter,
        string name,
        ushort homeworld,
        ulong contentId,
        ulong? lodestoneId,
        IDatableList? achievementList       = null,
        IDatableList? questList             = null,
        IDatableList? minionList            = null,
        IDatableList? mountList             = null,
        IDatableList? facewearList          = null,
        IDatableList? orchestrionList       = null,
        IDatableList? classLVLList          = null,
        IDatableList? cardList              = null,
        IDatableList? fashionList           = null,
        IDatableList? dutyList              = null,
        IDatableList? fishingList           = null,
        IDatableList? fishingSpotList       = null,
        IDatableList? sightList             = null,
        IDatableList? framerList            = null,
        IDatableList? secretRecipeList      = null,
        IDatableList? buddyEquipList        = null,
        IDatableList? unlockLinkList        = null,
        IDatableList? folkloreList          = null)
    {
        Services    = services;
        DirtySetter = dirtySetter;

        SetName(name);
        SetHomeworld(homeworld);
        SetContentId(contentId);
        
        if (lodestoneId != null)
        {
            SetLodestoneId(lodestoneId.Value);
        }

        _allDatableData[(int)AcquirableDateType.Achievement]         = achievementList       ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Quest]               = questList             ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Minion]              = minionList            ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Mount]               = mountList             ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Facewear]            = facewearList          ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Orchestrion]         = orchestrionList       ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.ClassLVL]            = classLVLList          ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Card]                = cardList              ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Fashion]             = fashionList           ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Duty]                = dutyList              ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Fishing]             = fishingList           ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.FishingSpot]         = fishingSpotList       ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Incognita]           = sightList             ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.Framers]             = framerList            ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.SecretRecipeBook]    = secretRecipeList      ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.BuddyEquip]          = buddyEquipList        ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.UnlockLink]          = unlockLinkList        ?? new DatableList(DirtySetter, Services.Configuration);
        _allDatableData[(int)AcquirableDateType.FolkloreTome]        = folkloreList          ?? new DatableList(DirtySetter, Services.Configuration);
    }

    public bool IsReady 
        => LodestoneId != null;
    
    public bool IsLocalPlayer
        => GetIsLocalPlayer();

    public void UpdateEntry(ulong contentId, string name, ushort homeworld)
    {
        SetContentId(contentId);
        SetName(name);
        SetHomeworld(homeworld);

        MarkDirty();
    }

    private void SetHomeworld(ushort homeworld)
    {
        Homeworld     = homeworld;
        HomeworldName = Services.Sheets.GetWorldName(Homeworld) ?? "...";
    }

    private void SetName(string name)
    {
        Name = name;
    }

    private void SetContentId(ulong contentId)
    {
        ContentId = contentId;
    }

    public void SetLodestoneId(ulong lodestoneId)
    {
        LodestoneId            = lodestoneId;
        HasSearchedLodestoneId = true;

        MarkDirty();
    }

    private void MarkDirty() 
        => DirtySetter.NotifyDirtyDatabase();

    public SerializableUser SerializeEntry() 
        => new SerializableUser(this);
    
    public IDatableList GetDateList(AcquirableDateType flag)
        => _allDatableData[(int)flag];
    
    private bool GetIsLocalPlayer()
    {
        if (!PluginHandlers.PlayerState.IsLoaded)
        {
            return false;
        }
        
        return PluginHandlers.PlayerState.ContentId == ContentId;
    }
}
