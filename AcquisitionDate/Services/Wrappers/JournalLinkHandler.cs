using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using AcquisitionDate.AcquisitionDate.Services.ServiceWrappers.Interfaces;
using AcquisitionDate.Services.Helpers;
using AcquisitionDate.Services.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Services.Wrappers;

internal unsafe class JournalLinkHandler : IJournalLinkHandler
{
    private readonly Dictionary<uint, nint>                      _parents  = [];
    private readonly Dictionary<uint, JournalDetailRegistration> _journals = [];

    private readonly IPetLog Log;
    
    public JournalLinkHandler(IPetLog log)
    {
        Log = log;
    }
    
    public void RegisterParent(uint id, AtkUnitBase* parent)
    {
        Log.Log("Register Parent: " + id);
        
        if (_parents.TryAdd(id, (nint)parent))
        {
            return;
        }
        
        _parents[id] = (nint)parent;
    }

    public void UnregisterParent(uint id)
    {
        Log.Log("Unregister Parent: " + id);
        
        _parents.Remove(id);
    }

    public void RegisterJournal(uint id, JournalDetailRegistration journal)
    {
        Log.Log("Register Journal: " + id);
        
        if (!_journals.TryAdd(id, journal))
        {
            return;
        }
        
        _journals[id] = journal;
    }

    public void UnregisterJournal(uint id)
    {
        Log.Log("Unregister Journal: " + id);
        
        _parents.Remove(id);
    }

    public bool GetParent(uint id, [NotNullWhen(true)] out AtkUnitBase* parent)
    {
        parent = null;
        
        if (!_parents.TryGetValue(id, out nint addonAddress))
        {
            return false;   
        }
        
        parent = (AtkUnitBase*)addonAddress;
        
        return (parent != null);
    }
    
    public bool GetJournal(uint id, [NotNullWhen(true)] out JournalDetailRegistration? journal) 
        => _journals.TryGetValue(id, out journal);

    public bool GetParent(AtkUnitBase* journal, [NotNullWhen(true)] out AtkUnitBase* parent)
    {
        parent = null;
        
        foreach (KeyValuePair<uint, JournalDetailRegistration> keyPair in _journals)
        {
            if (keyPair.Value.JournalDetail != journal)
            {
                continue;
            }
            
            return GetParent(keyPair.Key, out parent);
        }
        
        return false;
    }

    public bool GetJournal(AtkUnitBase* parent, [NotNullWhen(true)] out JournalDetailRegistration? journal)
    {
        journal = null;
        
        nint parentAddress = (nint)parent;
        
        foreach (KeyValuePair<uint, nint> keyPair in _parents)
        {
            if (keyPair.Value != parentAddress)
            {
                continue;
            }
            
            return GetJournal(keyPair.Key, out journal);
        }
        
        return false;
    }
}