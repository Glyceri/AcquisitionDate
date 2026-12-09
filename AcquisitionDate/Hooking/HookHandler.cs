using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.DirtySystem.Interfaces;
using AcquisitionDate.Hooking.Hooks;
using AcquisitionDate.Hooking.Hooks.ATKHooks;
using AcquisitionDate.Hooking.Hooks.Interfaces;
using AcquisitionDate.Hooking.Interfaces;
using AcquisitionDate.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace AcquisitionDate.Hooking;

internal class HookHandler : IHookHandler
{
    public IUnlocksHook UnlocksHook { get; private set; } = null!;

    private readonly IAcquisitionServices   Services;
    private readonly IDirtyListener         DirtyListener;
    private readonly IDatabase              Database;
    private readonly List<IHookableElement> _hookableElements = [];
    
    public HookHandler(IAcquisitionServices services, IDatabase database, IDirtyListener dirtyListener)
    {
        Services      = services;
        Database      = database;
        DirtyListener = dirtyListener;

        _Register();
        Init();
    }

    private void _Register()
    {
        Register(new JournalDetailHook(Services));  // Should be first because im cringe and lazy
        
        Register(new AchievementWindowHook(Database, Services));
        Register(new QuestJournalWindowHook(Database, Services));
        Register(new CutsceneReplayWindowHook(Database, Services));
        Register(new EorzeaIncognitaWindowHook(Database, Services));
        Register(new CharacterClassWindowHook(Database, Services));
        Register(new FishGuideWindowHook(Database, Services));
        Register(new MountWindowHook(Database, Services));
        Register(new MinionWindowHook(Database, Services));
        Register(new OrnamentWindowHook(Database, Services));
        Register(new GlassSelectWindowHook(Database, Services));
        Register(new OrchestrionWindowHook(Database, Services));
        Register(new OrchestrionInnWindowHook(Database, Services));
        Register(new OrchestrionPlayListSelectWindowHook(Database, Services));
        Register(new ContentsFinderWindowHook(Database, Services));
        Register(new RaidFinderWindowHook(Database, Services));
        Register(UnlocksHook = new UnlocksHook(Services.Sheets, Database, DirtyListener));
    }
    
    private void Init()
    {
        foreach (IHookableElement hookableElement in _hookableElements)
        {
            hookableElement.Init();
        }
    }

    private void Register(IHookableElement element)
    {
        _hookableElements.Add(element);
    }

    public void Dispose()
    {
        foreach (IHookableElement hookableElement in _hookableElements)
        {
            try
            {
                hookableElement.Dispose();
            }
            catch (Exception e)
            {
                PluginHandlers.PluginLog.Error(e, "Failed to dispose of a hook. " + hookableElement.GetType().Name);
            }
        }
    }
}
