// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.DirectContext3D;

namespace Sample.DirectContext3D.DirectContext;

internal abstract class BufferDataBase
{
    protected BufferDataBase()
    {
        EdgeXYZs = new BufferPointsCollection();
    }

    public abstract PrimitiveType PrimitiveType { get; }
    public BufferPointsCollection EdgeXYZs { get; }
    public VertexFormatBits FormatBits { get; protected set; }
    public int PrimitiveCount { get; protected set; }
    public int VertexBufferCount { get; protected set; }
    public int IndexBufferCount { get; protected set; }
    public VertexBuffer? VertexBuffer { get; protected set; }
    public IndexBuffer? IndexBuffer { get; protected set; }
    public VertexFormat? VertexFormat { get; protected set; }
    public EffectInstance? EffectInstance { get; protected set; }

    public virtual void Add(BufferPointsCollection points)
    {
        EdgeXYZs.AddRange(points);
        PrimitiveCount += points.Count;

        foreach (IList<XYZ> pointList in points)
            VertexBufferCount += pointList.Count;
    }

    public abstract void Build(Color color, double transparency = 0);

    public virtual void Flush()
    {
        if (VertexBuffer == null || IndexBuffer == null || VertexFormat == null || EffectInstance == null)
            return;

        DrawContext.FlushBuffer(
            VertexBuffer,
            VertexBufferCount,
            IndexBuffer,
            IndexBufferCount,
            VertexFormat,
            EffectInstance,
            PrimitiveType,
            0,
            PrimitiveCount);
    }

    protected List<int> MapVertices(int vertexBufferSizeInFloats)
    {
        var numVerticesInEdgesBefore = new List<int> { 0 };

        VertexBuffer = new VertexBuffer(vertexBufferSizeInFloats);
        VertexBuffer.Map(vertexBufferSizeInFloats);
        VertexStreamPosition vertexStream = VertexBuffer.GetVertexStreamPosition();

        foreach (IList<XYZ> xyzs in EdgeXYZs)
        {
            foreach (XYZ vertex in xyzs)
                vertexStream.AddVertex(new VertexPosition(vertex));

            numVerticesInEdgesBefore.Add(numVerticesInEdgesBefore.Last() + xyzs.Count);
        }

        VertexBuffer.Unmap();
        return numVerticesInEdgesBefore;
    }
}

