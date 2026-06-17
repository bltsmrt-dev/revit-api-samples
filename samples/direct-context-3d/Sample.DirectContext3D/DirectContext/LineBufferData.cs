// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.DirectContext3D;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class LineBufferData : BufferDataBase
{
    public override PrimitiveType PrimitiveType => PrimitiveType.LineList;

    public override void Build(Color color, double transparency = 0)
    {
        if (EdgeXYZs.Count == 0)
            return;

        FormatBits = VertexFormatBits.Position;
        int vertexBufferSizeInFloats = VertexPosition.GetSizeInFloats() * VertexBufferCount;
        List<int> numVerticesInEdgesBefore = MapVertices(vertexBufferSizeInFloats);

        IndexBufferCount = PrimitiveCount * IndexLine.GetSizeInShortInts();
        IndexBuffer = new IndexBuffer(IndexBufferCount);
        IndexBuffer.Map(IndexBufferCount);
        IndexStreamLine indexStream = IndexBuffer.GetIndexStreamLine();

        int edgeNumber = 0;
        foreach (IList<XYZ> xyzs in EdgeXYZs)
        {
            int startIndex = numVerticesInEdgesBefore[edgeNumber];
            for (int i = 1; i < xyzs.Count; i++)
                indexStream.AddLine(new IndexLine(startIndex + i - 1, startIndex + i));

            edgeNumber++;
        }

        IndexBuffer.Unmap();

        VertexFormat = new VertexFormat(FormatBits);
        EffectInstance = new EffectInstance(FormatBits);
        EffectInstance.SetColor(color);
        EffectInstance.SetTransparency(transparency);
    }
}

