// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;

namespace Sample.DirectContext3D.DirectContext;

internal static class GeometryExtensions
{
    public static BoundingBoxXYZ CombineWith(this BoundingBoxXYZ? boxA, BoundingBoxXYZ? boxB)
    {
        if (boxA == null)
            return boxB ?? CreateEmptyBoundingBox();

        if (boxB == null)
            return boxA;

        return new BoundingBoxXYZ
        {
            Transform = Transform.Identity,
            Min = new XYZ(
                Math.Min(boxA.Min.X, boxB.Min.X),
                Math.Min(boxA.Min.Y, boxB.Min.Y),
                Math.Min(boxA.Min.Z, boxB.Min.Z)),
            Max = new XYZ(
                Math.Max(boxA.Max.X, boxB.Max.X),
                Math.Max(boxA.Max.Y, boxB.Max.Y),
                Math.Max(boxA.Max.Z, boxB.Max.Z))
        };
    }

    public static BoundingBoxXYZ GetBoundingBox(this IEnumerable<XYZ> points)
    {
        bool hasPoint = false;
        double minX = double.MaxValue;
        double minY = double.MaxValue;
        double minZ = double.MaxValue;
        double maxX = double.MinValue;
        double maxY = double.MinValue;
        double maxZ = double.MinValue;

        foreach (XYZ point in points)
        {
            hasPoint = true;
            minX = Math.Min(minX, point.X);
            minY = Math.Min(minY, point.Y);
            minZ = Math.Min(minZ, point.Z);
            maxX = Math.Max(maxX, point.X);
            maxY = Math.Max(maxY, point.Y);
            maxZ = Math.Max(maxZ, point.Z);
        }

        if (!hasPoint)
            return CreateEmptyBoundingBox();

        return new BoundingBoxXYZ
        {
            Transform = Transform.Identity,
            Min = new XYZ(minX, minY, minZ),
            Max = new XYZ(maxX, maxY, maxZ)
        };
    }

    public static BoundingBoxXYZ CreateEmptyBoundingBox()
    {
        return new BoundingBoxXYZ
        {
            Transform = Transform.Identity,
            Min = XYZ.Zero,
            Max = XYZ.Zero
        };
    }
}

