// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace Sample.DirectContext3D;

public sealed class Application : IExternalApplication
{
    private const string PanelName = "debug";

    internal static PushButton? ToggleButton { get; private set; }

    public Result OnStartup(UIControlledApplication application)
    {
        RibbonPanel panel = GetOrCreateAddInsPanel(application, PanelName);

        var buttonData = new PushButtonData(
            "cmdToggleDebugDirectContext3D",
            "Start\r\nDC3D",
            Assembly.GetExecutingAssembly().Location,
            typeof(ToggleDebugContextCommand).FullName)
        {
            ToolTip = "Select a family instance and display DirectContext3D debug graphics.",
            Image = LoadIcon(),
            LargeImage = LoadIcon()
        };

        ToggleButton = (PushButton)panel.AddItem(buttonData);

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        ToggleDebugContextCommand.StopActiveSession();
        ToggleButton = null;
        return Result.Succeeded;
    }

    internal static void SetButtonActive(bool active)
    {
        if (ToggleButton == null)
            return;

        ToggleButton.ItemText = active ? "Stop\r\nDC3D" : "Start\r\nDC3D";
    }

    private static RibbonPanel GetOrCreateAddInsPanel(UIControlledApplication application, string panelName)
    {
        RibbonPanel? panel = application.GetRibbonPanels().FirstOrDefault(p => p.Name == panelName);
        return panel ?? application.CreateRibbonPanel(panelName);
    }

    private static BitmapImage? LoadIcon()
    {
        string? assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (assemblyDirectory == null)
            return null;

        string iconPath = Path.Combine(assemblyDirectory, "Resources", "icon.png");
        if (!File.Exists(iconPath))
            return null;

        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(iconPath, UriKind.Absolute);
        image.EndInit();
        image.Freeze();

        return image;
    }
}
