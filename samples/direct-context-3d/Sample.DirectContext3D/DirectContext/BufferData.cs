// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.DirectContext3D;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class BufferData
{
    private const double FullyOpaque = 0;
    private readonly LineBufferData? _lineBufferData;
    private readonly MeshBufferData? _meshBufferData;

    public BufferData(bool useLines, bool useMeshes, double meshTransparency)
    {
        if (useLines)
            _lineBufferData = new LineBufferData();

        if (useMeshes)
            _meshBufferData = new MeshBufferData();

        Transparency = meshTransparency;
    }

    public double Transparency { get; }

    public void AddLines(BufferPointsCollection points)
    {
        if (points.Count == 0)
            return;

        _lineBufferData?.Add(points);
    }

    public void AddMeshes(BufferPointsCollection points)
    {
        if (points.Count == 0)
            return;

        _meshBufferData?.Add(points);
    }

    public void Build(Color edgeColor, Color meshColor)
    {
        bool isTransparentPass = DrawContext.IsTransparentPass();
        bool hasLineBufferData = _lineBufferData != null;

        if (hasLineBufferData && !isTransparentPass)
            _lineBufferData?.Build(edgeColor);

        if (_meshBufferData == null)
            return;

        if (hasLineBufferData && isTransparentPass)
            _meshBufferData.Build(meshColor, Transparency);
        else if (!hasLineBufferData && !isTransparentPass)
            _meshBufferData.Build(meshColor, FullyOpaque);
    }

    public void Flush()
    {
        bool isTransparentPass = DrawContext.IsTransparentPass();
        bool hasLineBufferData = _lineBufferData != null;

        if (hasLineBufferData && !isTransparentPass)
            _lineBufferData?.Flush();

        if (_meshBufferData == null)
            return;

        if ((hasLineBufferData && isTransparentPass) || (!hasLineBufferData && !isTransparentPass))
            _meshBufferData.Flush();
    }

    public BoundingBoxXYZ GetBoundingBox()
    {
        BoundingBoxXYZ? boundingBox = null;

        if (_lineBufferData != null)
            boundingBox = boundingBox.CombineWith(_lineBufferData.EdgeXYZs.GetBoundingBox());

        if (_meshBufferData != null)
            boundingBox = boundingBox.CombineWith(_meshBufferData.EdgeXYZs.GetBoundingBox());

        return boundingBox ?? GeometryExtensions.CreateEmptyBoundingBox();
    }
}

