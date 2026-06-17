// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace Sample.DirectContext3D;

internal sealed class FamilyInstanceSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element element)
    {
        return element is FamilyInstance;
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

