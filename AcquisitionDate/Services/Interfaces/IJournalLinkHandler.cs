using System.Diagnostics.CodeAnalysis;
using AcquisitionDate.Services.Helpers;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Services.Interfaces;

internal unsafe interface IJournalLinkHandler
{
    void RegisterParent(uint id, AtkUnitBase* parent);
    void UnregisterParent(uint id);
    
    void RegisterJournal(uint id, JournalDetailRegistration journal);
    void UnregisterJournal(uint id);
    
    bool GetParent(uint id, [NotNullWhen(true)] out AtkUnitBase* parent);
    bool GetJournal(uint id, [NotNullWhen(true)] out JournalDetailRegistration? journal);
    
    bool GetParent(AtkUnitBase* journal, [NotNullWhen(true)] out AtkUnitBase* parent);
    bool GetJournal(AtkUnitBase* parent, [NotNullWhen(true)] out JournalDetailRegistration? journal);
}