using System.Numerics;
using Dalamud.Utility;

namespace DeepDungeonDex.Windows;
public partial class Main
{
    public void DrawDeepDungeonData()
    {
        ImGui.TextUnformatted($"{_currentMob.Name}{(_config.Debug ? $" ({_targetId})" : "")}");
        ImGui.TextUnformatted($"{_locale.GetLocale(_currentMob.Aggro.ToString())}\t");
        ImGui.SameLine();
        PrintTextWithColor(_locale.GetLocale(_currentMob.Threat.ToString()), _currentMob.Threat.GetColor());
        ImGui.NewLine();
        ImGui.TextUnformatted(_locale.GetLocale("Vulns"));
        ImGui.SameLine();
        // TODO: Redo notes and Vulns to have access to SeString rendering and attack/floor specific resistances
        DrawDDWeakness(_currentMob.Weakness);
        if (!string.IsNullOrWhiteSpace(_currentMob.JoinedProcessedDescription))
        {
            ImGui.NewLine();
            ImGui.TextUnformatted(_locale.GetLocale("Notes") + ":\n");
            var wrapWidth = 400 * Math.Max(Font.Font.BuiltFontScale, 1f) - ImGui.GetStyle().WindowPadding.X * 2;
            if (_currentMob.ProcessedDescription.Length == 0 || Math.Abs(wrapWidth - _currentMob.LastProcessedWidth) > float.Epsilon)
                _currentMob.ProcessDescription(wrapWidth);
            foreach (var s in _currentMob.ProcessedDescription)
            {
                // TODO: change this to handle SeString to handle direct lookups of values
                ImGui.TextUnformatted(s);
            }
        }

        if (_config.ClickThrough)
        {
            ImGui.NewLine();
            ImGui.TextUnformatted(_locale.GetLocale("DataButtonsHidden"));
            return;
        }

        switch (_currentMob.IsGenerated)
        {
            // ReSharper disable once InvertIf
            case true when ImGui.Button(_locale.GetLocale("CreateDataIssue")):
                Util.OpenLink(IssueUrl);
                break;
            case false when ImGui.Button(_locale.GetLocale("CorrectDataIssue")):
            {
                var url = $"{IssueUrl}&text={Uri.EscapeDataString($"Current Weakness: {_currentMob.Weakness:F}")}";
                Util.OpenLink(url);
                break;
            }
        }
    }

    private void DrawDDWeakness(Weakness weakness)
    {
        DrawWeaknessIcon(15004, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Stun);
        ImGui.SameLine();
        DrawWeaknessIcon(15002, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Heavy);
        ImGui.SameLine();
        DrawWeaknessIcon(15009, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Slow);
        ImGui.SameLine();
        DrawWeaknessIcon(15013, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Sleep);
        ImGui.SameLine();
        DrawWeaknessIcon(15003, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Bind);

        // ReSharper disable once InvertIf
        if ((_currentMob.Id is not (>= 7262 and <= 7610) && _clientState.TerritoryType is >= 561 and <= 565 or >= 593 and <= 607) || weakness.HasFlag(Weakness.Undead))
        {
            ImGui.SameLine();
            DrawWeaknessIcon(15461, Font.Font.BuiltFontScale * 0.5f, weakness, Weakness.Undead);
        }
    }
}
