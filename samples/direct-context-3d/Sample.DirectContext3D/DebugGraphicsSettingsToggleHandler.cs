// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.UI;

namespace Sample.DirectContext3D;

internal static class DebugGraphicsSettingsToggleHandler
{
    public static DebugGraphicsSettings Settings { get; } = LoadSettings();

    public static Result ShowDialogAndApply(DebugContextController controller)
    {
        var dialog = new TaskDialog("Direct Context 3D Settings")
        {
            MainInstruction = "Toggle debug graphics",
            MainContent = BuildStateSummary(),
            CommonButtons = TaskDialogCommonButtons.Cancel,
            DefaultButton = TaskDialogResult.Cancel
        };

        dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Toggle Axes");
        dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "Toggle Full Bounding Box");
        dialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink3, "Toggle Solids Bounding Box");

        TaskDialogResult result = dialog.Show();
        bool changed = result switch
        {
            TaskDialogResult.CommandLink1 => ToggleAxes(),
            TaskDialogResult.CommandLink2 => ToggleFullBoundingBox(),
            TaskDialogResult.CommandLink3 => ToggleSolidsBoundingBox(),
            _ => false
        };

        if (changed)
            controller.RefreshActiveGraphics();

        return changed ? Result.Succeeded : Result.Cancelled;
    }

    private static bool ToggleAxes()
    {
        Settings.ShowAxes = !Settings.ShowAxes;
        SaveSettings();
        return true;
    }

    private static bool ToggleFullBoundingBox()
    {
        Settings.ShowFullBoundingBox = !Settings.ShowFullBoundingBox;
        SaveSettings();
        return true;
    }

    private static bool ToggleSolidsBoundingBox()
    {
        Settings.ShowSolidsBoundingBox = !Settings.ShowSolidsBoundingBox;
        SaveSettings();
        return true;
    }

    private static DebugGraphicsSettings LoadSettings()
    {
        return new DebugGraphicsSettings
        {
            ShowAxes = Properties.Settings.Default.ShowAxes,
            ShowFullBoundingBox = Properties.Settings.Default.ShowFullBoundingBox,
            ShowSolidsBoundingBox = Properties.Settings.Default.ShowSolidsBoundingBox
        };
    }

    private static void SaveSettings()
    {
        Properties.Settings.Default.ShowAxes = Settings.ShowAxes;
        Properties.Settings.Default.ShowFullBoundingBox = Settings.ShowFullBoundingBox;
        Properties.Settings.Default.ShowSolidsBoundingBox = Settings.ShowSolidsBoundingBox;
        Properties.Settings.Default.Save();
    }

    private static string BuildStateSummary()
    {
        return string.Join(
            Environment.NewLine,
            $"Axes: {FormatState(Settings.ShowAxes)}",
            $"Full Bounding Box: {FormatState(Settings.ShowFullBoundingBox)}",
            $"Solids Bounding Box: {FormatState(Settings.ShowSolidsBoundingBox)}");
    }

    private static string FormatState(bool enabled)
    {
        return enabled ? "On" : "Off";
    }
}
