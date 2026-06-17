// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class BufferPointsCollection : List<IList<XYZ>>
{
    public BoundingBoxXYZ GetBoundingBox()
    {
        return this.SelectMany(points => points).GetBoundingBox();
    }
}

