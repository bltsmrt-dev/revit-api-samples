// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class BufferDataProvider : IBufferDataProvider
{
    private readonly Dictionary<DisplayStyle, BufferData?> _bufferData = new()
    {
        { DisplayStyle.Undefined, null },
        { DisplayStyle.Wireframe, null },
        { DisplayStyle.HLR, null },
        { DisplayStyle.Shading, null },
        { DisplayStyle.ShadingWithEdges, null },
        { DisplayStyle.Rendering, null },
        { DisplayStyle.Realistic, null },
        { DisplayStyle.FlatColors, null },
        { DisplayStyle.RealisticWithEdges, null }
    };

    private BufferDataProvider(Color edgeColor, Color meshColor, double meshTransparency)
    {
        EdgeColor = edgeColor;
        MeshColor = meshColor;
        MeshTransparency = meshTransparency;
    }

    public Color EdgeColor { get; }
    public Color MeshColor { get; }
    public double MeshTransparency { get; }

    public static BufferDataProvider Create(Color color)
    {
        return new BufferDataProvider(color, color, 0);
    }

    public static BufferDataProvider Create(Color edgeColor, Color meshColor, double meshTransparency = 0)
    {
        return new BufferDataProvider(edgeColor, meshColor, meshTransparency);
    }

    public void Add(
        BufferPointsCollection? edgePoints,
        BufferPointsCollection? meshPoints,
        InternalDisplayStyle internalDisplayStyle,
        params DisplayStyle[] revitDisplayStyles)
    {
        if (revitDisplayStyles.Length == 0)
            revitDisplayStyles = new[] { DisplayStyle.Wireframe };

        foreach (DisplayStyle style in revitDisplayStyles)
        {
            if (!_bufferData.TryGetValue(style, out BufferData? bufferData) || bufferData == null)
            {
                bufferData = BufferDataFactory.Create(internalDisplayStyle, MeshTransparency);
                _bufferData[style] = bufferData;
            }

            if (edgePoints != null)
                bufferData.AddLines(edgePoints);

            if (meshPoints != null)
                bufferData.AddMeshes(meshPoints);
        }
    }

    public void Clear()
    {
        foreach (DisplayStyle displayStyle in Enum.GetValues(typeof(DisplayStyle)))
            _bufferData[displayStyle] = null;
    }

    public void Build(DisplayStyle style)
    {
        if (_bufferData.TryGetValue(style, out BufferData? bufferData))
            bufferData?.Build(EdgeColor, MeshColor);
    }

    public void Flush(DisplayStyle style)
    {
        if (_bufferData.TryGetValue(style, out BufferData? bufferData))
            bufferData?.Flush();
    }

    public BoundingBoxXYZ GetBoundingBox()
    {
        BoundingBoxXYZ? boundingBox = null;

        foreach (BufferData? data in _bufferData.Values)
        {
            if (data == null)
                continue;

            boundingBox = boundingBox.CombineWith(data.GetBoundingBox());
        }

        return boundingBox ?? GeometryExtensions.CreateEmptyBoundingBox();
    }
}

