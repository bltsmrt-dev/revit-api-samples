// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;

namespace Sample.DirectContext3D.DirectContext;

internal interface IBufferDataProvider
{
    void Build(DisplayStyle style);
    void Flush(DisplayStyle style);
    BoundingBoxXYZ GetBoundingBox();
}

