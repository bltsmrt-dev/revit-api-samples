# Direct Context 3D Sample

A minimal Revit add-in that demonstrates DirectContext3D by rendering transient debug graphics for a selected `FamilyInstance`.

## What This Demonstrates

- Creating a button on Revit's built-in Add-Ins tab.
- Prompting the user to select a `FamilyInstance`.
- Registering and deactivating an `IDirectContext3DServer`.
- Building DirectContext3D line and triangle buffers.
- Drawing a selected instance's full bounding box.
- Drawing an optional solids-derived bounding box.
- Drawing the instance front vector from `FamilyInstance.FacingOrientation`.
- Drawing the instance right vector from `FamilyInstance.HandOrientation`.
- Ctrl-clicking the ribbon button to toggle debug graphics settings.
- Listening for `DocumentChanged` and safely refreshing graphics during `Idling`.
- Shutting the tool down when the selected element is deleted.

## Supported Versions

- Revit 2025
- Revit 2026
- .NET 8

## Setup

Autodesk Revit API assemblies are not included. Copy these files into the sample before building:

```text
Sample.DirectContext3D/RevitDLLs/2025/RevitAPI.dll
Sample.DirectContext3D/RevitDLLs/2025/RevitAPIUI.dll
Sample.DirectContext3D/RevitDLLs/2026/RevitAPI.dll
Sample.DirectContext3D/RevitDLLs/2026/RevitAPIUI.dll
```

## Build

```powershell
dotnet build .\Sample.DirectContext3D.sln -c "Debug 2025"
dotnet build .\Sample.DirectContext3D.sln -c "Debug 2026"
```

Debug builds copy the add-in files to the matching `%AppData%\Autodesk\Revit\Addins\<version>` folder.

## Usage

1. Open Revit 2025 or Revit 2026.
2. Open a model containing at least one family instance.
3. Go to Add-Ins > debug > Start DC3D.
4. Select a family instance.
5. Move or rotate the selected instance to see the graphics update.
6. Ctrl-click Start DC3D or Stop DC3D to toggle axes, full bounding box, or solids bounding box display.
7. Delete the selected instance to see the tool shut itself off.
8. Click Stop DC3D to manually deactivate the server.

## Notes

This sample is intentionally small and self-contained. It includes a simplified DirectContext3D buffer/server implementation adapted from production project patterns for educational use.
