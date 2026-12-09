using Dalamud.Interface.Utility;
using Dalamud.Bindings.ImGui;
using System.Numerics;
using AcquisitionDate.Translation;


namespace AcquisitionDate.Windows.Windows;

internal class AcquisitionConfigWindow : AcquisitionWindow
{
    public AcquisitionConfigWindow(WindowHandler windowHandler, Configuration configuration)
        : base(windowHandler, configuration, Translator.GetLine("Config.Title"))
        { }

    protected override Vector2 MinSize 
        => new Vector2(400, 200);
    
    protected override Vector2 MaxSize 
        => new Vector2(400, 1200);
    
    protected override Vector2 DefaultSize 
        => new Vector2(400, 500);

    protected override bool HasHeaderBar 
        => true;
    
    protected override void OnDraw()
    {
        if (ImGui.CollapsingHeader(Translator.GetLine("Config.Header.GeneralSettings")))
        {
            DrawMenu(Translator.GetLine("Config.DateFormat"), Configuration.DateFormatString, ref Configuration.DateType, 120);
            DrawMenu(Translator.GetLine("Config.PluginLanguage"), Configuration.Languages, ref Configuration.AcquisitionLanuage, 120);
           
            DrawCheckboxRaw(Translator.GetLine("Config.ShowPlaceholderDates") + " [??/??/????]", ref Configuration.ShowPlaceholderDates);
            DrawCheckbox("Config.DrawAlts", ref Configuration.ShowDatesFromAlts);

            ImGui.BeginDisabled(!Configuration.ShowDatesFromAlts);
            ImGui.Indent();
            DrawCheckbox("Config.DrawAltsLowest", ref Configuration.AlwaysShowLowestAlt);
            ImGui.Unindent();
            ImGui.EndDisabled();
        }

        if (ImGui.CollapsingHeader(Translator.GetLine("Config.Header.UISettings")))
        {
            DrawCheckbox("Config.Kofi",   ref Configuration.showKofiButton);
            DrawCheckbox("Config.Toggle", ref Configuration.quickButtonsToggle);
        }

        if (ImGui.CollapsingHeader(Translator.GetLine("Config.Header.NativeSettings")))
        {
            DrawCheckbox("Config.DrawDatesOnAchievements",    ref Configuration.DrawDatesOnAchievements);
            DrawCheckbox("Config.DrawDatesOnLevelScreen",     ref Configuration.DrawDatesOnLevelScreen);
            DrawCheckbox("Config.DrawDatesOnCutsceneReplay",  ref Configuration.DrawDatesOnCutsceneReplay);
            DrawCheckbox("Config.DrawDatesOnEorzeaIncognita", ref Configuration.DrawDatesOnEorzeaIncognita);
            DrawCheckbox("Config.DrawDatesOnFishGuide",       ref Configuration.DrawDatesOnFishGuide);
            DrawCheckbox("Config.DrawDatesOnGlassesSelect",   ref Configuration.DrawDatesOnGlassesSelect);
            DrawCheckbox("Config.DrawDatesOnMinionNotebook",  ref Configuration.DrawDatesOnMinionNotebook);
            DrawCheckbox("Config.DrawDatesOnMountNotebook",   ref Configuration.DrawDatesOnMountNotebook);
            DrawCheckbox("Config.DrawDatesOnOrchestrion",     ref Configuration.DrawDatesOnOrchestrion);
            DrawCheckbox("Config.DrawDatesOnFashionSelect",   ref Configuration.DrawDatesOnFashionSelect);
            DrawCheckbox("Config.DrawDatesOnQuestJournal",    ref Configuration.DrawDatesOnQuestJournal);
            DrawCheckbox("Config.DrawDatesOnDutyFinder",      ref Configuration.DrawDatesOnDutyFinder);
        }

        if (ImGui.CollapsingHeader(Translator.GetLine("Debug")))
        {
            bool keyComboPressed = ImGui.IsKeyDown(ImGuiKey.LeftCtrl) && ImGui.IsKeyDown(ImGuiKey.LeftShift);

            ImGui.BeginDisabled(!keyComboPressed && !Configuration.debugModeActive);
            DrawCheckboxRaw("Enable Debug Mode.",          ref Configuration.debugModeActive);
            DrawCheckboxRaw("Open Debug Window On Start.", ref Configuration.openDebugWindowOnStart);
            ImGui.EndDisabled();
        }
    }

    private void DrawCheckbox(string translatorLine, ref bool value)
            => DrawCheckboxRaw(Translator.GetLine(translatorLine), ref value);
    
    private void DrawCheckboxRaw(string line, ref bool value)
    {
        if (!ImGui.Checkbox(line, ref value))
        {
            return;
        }
        
        Configuration.Save();
    }
    
    private void DrawMenu(string title, string[] elements, ref int configurationInt, float width = 0)
    {
        if (configurationInt < 0 || configurationInt >= elements.Length)
        {
            configurationInt = 0;
        }

        if (width <= 0)
        {
            width = ImGui.GetContentRegionAvail().X;
        }
        else
        {
            width = width * ImGuiHelpers.GlobalScale;
        }

        ImGui.SetNextItemWidth(width);

        if (!ImGui.BeginCombo(title, elements[configurationInt], ImGuiComboFlags.PopupAlignLeft))
        {
            return;
        }
        
        for (int i = 0; i < elements.Length; i++)
        {
            if (!ImGui.Selectable(elements[i], i == configurationInt, ImGuiSelectableFlags.AllowDoubleClick))
            {
                continue;
            }
            
            configurationInt = i;
            Configuration.Save();
        }

        ImGui.EndCombo();
    }
}
