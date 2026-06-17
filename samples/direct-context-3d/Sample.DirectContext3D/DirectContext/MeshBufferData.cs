// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.DirectContext3D;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class MeshBufferData : BufferDataBase
{
    public override PrimitiveType PrimitiveType => PrimitiveType.TriangleList;

    public override void Build(Color color, double transparency = 0)
    {
        if (EdgeXYZs.Count == 0)
            return;

        FormatBits = VertexFormatBits.Position;
        int vertexBufferSizeInFloats = VertexPosition.GetSizeInFloats() * VertexBufferCount;
        List<int> numVerticesInEdgesBefore = MapVertices(vertexBufferSizeInFloats);

        IndexBufferCount = PrimitiveCount * IndexTriangle.GetSizeInShortInts();
        IndexBuffer = new IndexBuffer(IndexBufferCount);
        IndexBuffer.Map(IndexBufferCount);
        IndexStreamTriangle indexStream = IndexBuffer.GetIndexStreamTriangle();

        int triangleNumber = 0;
        foreach (IList<XYZ> xyzs in EdgeXYZs)
        {
            int startIndex = numVerticesInEdgesBefore[triangleNumber];
            for (int i = 2; i < xyzs.Count; i++)
            {
                indexStream.AddTriangle(new IndexTriangle(
                    startIndex + i - 2,
                    startIndex + i - 1,
                    startIndex + i));
            }

            triangleNumber++;
        }

        IndexBuffer.Unmap();

        VertexFormat = new VertexFormat(FormatBits);
        EffectInstance = new EffectInstance(FormatBits);
        EffectInstance.SetColor(color);
        EffectInstance.SetTransparency(transparency);
    }
}

