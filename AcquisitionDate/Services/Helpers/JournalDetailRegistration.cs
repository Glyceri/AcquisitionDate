using AcquisitionDate.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AcquisitionDate.Services.Helpers;

internal unsafe class JournalDetailRegistration
{
    public readonly AtkUnitBase*      JournalDetail;
    public readonly JournalDetailNode JournalDetailNode;
    
    public JournalDetailRegistration(AtkUnitBase* journalDetail, JournalDetailNode journalDetailNode)
    {
        JournalDetail     = journalDetail;
        JournalDetailNode = journalDetailNode;
    }
}