// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

namespace Sample.DirectContext3D.DirectContext;

internal static class BufferDataFactory
{
    public static BufferData Create(InternalDisplayStyle style, double meshTransparency)
    {
        return style switch
        {
            InternalDisplayStyle.EdgeAndMesh => new BufferData(true, true, meshTransparency),
            InternalDisplayStyle.Solid => new BufferData(false, true, meshTransparency),
            _ => new BufferData(true, false, meshTransparency)
        };
    }
}

