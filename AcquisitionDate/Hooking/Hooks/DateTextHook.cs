using FFXIVClientStructs.FFXIV.Component.GUI;
using System;
using AcquisitionDate.Database.Enums;
using AcquisitionDate.Database.Interfaces;
using AcquisitionDate.Database.Structs;
using AcquisitionDate.Services.Interfaces;
using Dalamud.Utility;

namespace AcquisitionDate.Hooking.Hooks;

internal abstract unsafe class DateTextHook : HookableElement
{
    protected readonly IDatabase            Database;
    protected readonly IAcquisitionServices Services;

    public DateTextHook(IDatabase database, IAcquisitionServices acquisitionServices)
    {
        Database = database;
        Services = acquisitionServices;
    }

    protected abstract bool HandleConfig(Configuration config);

    protected bool DrawDateString(AtkTextNode* dateTextNode, DrawTextFlags textFlags, AcquirableDateType dateType, uint listId)
        => DrawDateString(dateTextNode, null, textFlags, dateType, listId);
    
    protected bool DrawDateString(AtkTextNode* dateTextNode, AtkTextNode* altTextNode, DrawTextFlags textFlags, AcquirableDateType dateType, uint listId)
        => DrawDateString(dateTextNode, altTextNode, null, textFlags, dateType, listId);
    
    protected bool DrawDateString(AtkTextNode* dateTextNode, AtkTextNode* altTextNode, AtkTextNode* altHomeWorldNode, DrawTextFlags textFlags, AcquirableDateType dateType, uint listId)
    {
        if (dateTextNode == null)
        {
            return false;
        }
        
        dateTextNode->SetText(string.Empty);
        
        if (altTextNode != null)
        {
            altTextNode->SetText(string.Empty);
        }
        
        if (altHomeWorldNode != null)
        {
            altHomeWorldNode->SetText(string.Empty);
        }
        
        bool configSaysVisible = HandleConfig(Services.Configuration);
        
        if (!configSaysVisible)
        {
            return false;
        }
        
        TypedDatabaseEntry[] dateList = Database.GetDateLists(dateType);

        if (!Services.StringBuilder.CreateDateString(dateList, listId, textFlags, out string? dateString, out string? nameString, out string? homeworldNameString))
        {
            return false;
        }
        
        if (dateString.IsNullOrWhitespace())
        {
            return false;
        }
        
        if (altTextNode == null && nameString != null)
        {
            return false;
        }
        
        dateTextNode->SetText(dateString);
        
        if (nameString.IsNullOrWhitespace() || homeworldNameString.IsNullOrWhitespace())
        {
            return true;
        }
        
        if (altTextNode != null)
        {
            if (altHomeWorldNode == null)
            {
                altTextNode->SetText($"({nameString}@{homeworldNameString})");
            }
            else
            {
                altTextNode->SetText(nameString);
                altHomeWorldNode->SetText(homeworldNameString);
            }
        }
        
        return true;
    }
}

[Flags]
public enum DrawTextFlags
{
    None                  = 0,
    DisallowQuestionmarks = 1 << 0,
    AllowAlts             = 1 << 1,
    DisallowEarlyAlts     = 1 << 2,
}