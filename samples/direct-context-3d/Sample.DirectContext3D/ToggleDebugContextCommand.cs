// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace Sample.DirectContext3D;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public sealed class ToggleDebugContextCommand : IExternalCommand
{
    private static readonly DebugContextController Controller = new();

    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        CommandModifierState modifiers = CommandModifierState.Current;
        if (modifiers.CtrlPressed)
            return DebugGraphicsSettingsToggleHandler.ShowDialogAndApply(Controller);

        return ExecuteDefault(commandData, ref message);
    }

    internal static void StopActiveSession()
    {
        Controller.Stop();
    }

    private static Result ExecuteDefault(ExternalCommandData commandData, ref string message)
    {
        if (Controller.IsActive)
        {
            StopActiveSession();
            return Result.Succeeded;
        }

        UIDocument uiDocument = commandData.Application.ActiveUIDocument;
        if (uiDocument == null)
        {
            message = "No active Revit document was found.";
            return Result.Failed;
        }

        FamilyInstance? selectedInstance = PickFamilyInstance(uiDocument);
        if (selectedInstance == null)
            return Result.Cancelled;

        Controller.Start(commandData.Application, uiDocument, selectedInstance);

        return Result.Succeeded;
    }

    private static FamilyInstance? PickFamilyInstance(UIDocument uiDocument)
    {
        try
        {
            Reference reference = uiDocument.Selection.PickObject(
                ObjectType.Element,
                new FamilyInstanceSelectionFilter(),
                "Select a Revit family instance");

            return uiDocument.Document.GetElement(reference.ElementId) as FamilyInstance;
        }
        catch (Autodesk.Revit.Exceptions.OperationCanceledException)
        {
            return null;
        }
    }
}
