// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Sample.DirectContext3D.DirectContext;

namespace Sample.DirectContext3D.Graphics;

internal static class DebugGraphicsBuilder
{
    private const double MinimumArrowLength = 2.5;
    private const double MinimumArrowHeadLength = 0.5;
    private const int ArrowTessellation = 12;

    public static void PopulateProviders(
        FamilyInstance instance,
        DebugGraphicsSettings settings,
        BufferDataProvider fullBoundingBoxProvider,
        BufferDataProvider solidsBoundingBoxProvider,
        BufferDataProvider frontVectorProvider,
        BufferDataProvider rightVectorProvider)
    {
        fullBoundingBoxProvider.Clear();
        solidsBoundingBoxProvider.Clear();
        frontVectorProvider.Clear();
        rightVectorProvider.Clear();

        BoundingBoxXYZ? fullBoundingBox = instance.get_BoundingBox(null);
        BoundingBoxXYZ? solidsBoundingBox = GetSolidsBoundingBox(instance);
        BoundingBoxXYZ? referenceBoundingBox = fullBoundingBox ?? solidsBoundingBox;
        if (referenceBoundingBox == null)
            return;

        XYZ[] referenceCorners = GetBoundingBoxCorners(referenceBoundingBox);
        XYZ center = GetCenter(referenceCorners);
        double diagonal = (referenceBoundingBox.Max - referenceBoundingBox.Min).GetLength();
        double arrowLength = Math.Max(diagonal * 0.45, MinimumArrowLength);

        if (settings.ShowFullBoundingBox && fullBoundingBox != null)
        {
            fullBoundingBoxProvider.Add(
                BuildBoxWireframe(GetBoundingBoxCorners(fullBoundingBox)),
                null,
                InternalDisplayStyle.WireFrame,
                GetAllDisplayStyles());
        }

        if (settings.ShowSolidsBoundingBox && solidsBoundingBox != null)
        {
            solidsBoundingBoxProvider.Add(
                BuildBoxWireframe(GetBoundingBoxCorners(solidsBoundingBox)),
                null,
                InternalDisplayStyle.WireFrame,
                GetAllDisplayStyles());
        }

        if (!settings.ShowAxes)
            return;

        AddVectorArrow(frontVectorProvider, center, instance.FacingOrientation, arrowLength);
        AddVectorArrow(rightVectorProvider, center, instance.HandOrientation, arrowLength);
    }

    private static void AddVectorArrow(BufferDataProvider provider, XYZ start, XYZ direction, double length)
    {
        if (direction.GetLength() < 1e-9)
            return;

        XYZ end = start + direction.Normalize() * length;
        provider.Add(
            null,
            BuildArrowMesh(start, end, CreateArrowOptions(length)),
            InternalDisplayStyle.Solid,
            GetAllDisplayStyles());
    }

    private static BoundingBoxXYZ? GetSolidsBoundingBox(FamilyInstance instance)
    {
        var options = new Options
        {
            ComputeReferences = false,
            DetailLevel = ViewDetailLevel.Fine,
            IncludeNonVisibleObjects = false
        };

        GeometryElement? geometry = instance.get_Geometry(options);
        if (geometry == null)
            return null;

        var points = new List<XYZ>();
        AddSolidBoundingBoxPoints(geometry, Transform.Identity, points);

        return points.Count == 0 ? null : points.GetBoundingBox();
    }

    private static void AddSolidBoundingBoxPoints(GeometryElement geometry, Transform transform, IList<XYZ> points)
    {
        foreach (GeometryObject geometryObject in geometry)
        {
            if (geometryObject is Solid solid)
            {
                AddSolidBoundingBoxPoints(solid, transform, points);
                continue;
            }

            if (geometryObject is GeometryInstance geometryInstance)
            {
                GeometryElement? symbolGeometry = geometryInstance.GetSymbolGeometry();
                if (symbolGeometry == null)
                    continue;

                AddSolidBoundingBoxPoints(symbolGeometry, transform.Multiply(geometryInstance.Transform), points);
            }
        }
    }

    private static void AddSolidBoundingBoxPoints(Solid solid, Transform transform, IList<XYZ> points)
    {
        if (solid.Faces.Size == 0 || solid.Edges.Size == 0)
            return;

        BoundingBoxXYZ? boundingBox = solid.GetBoundingBox();
        if (boundingBox == null)
            return;

        foreach (XYZ point in GetBoundingBoxCorners(boundingBox, transform))
            points.Add(point);
    }

    private static XYZ[] GetBoundingBoxCorners(BoundingBoxXYZ boundingBox, Transform? parentTransform = null)
    {
        XYZ min = boundingBox.Min;
        XYZ max = boundingBox.Max;
        Transform transform = parentTransform ?? Transform.Identity;
        if (boundingBox.Transform != null)
            transform = transform.Multiply(boundingBox.Transform);

        return new[]
        {
            transform.OfPoint(new XYZ(min.X, min.Y, min.Z)),
            transform.OfPoint(new XYZ(max.X, min.Y, min.Z)),
            transform.OfPoint(new XYZ(max.X, max.Y, min.Z)),
            transform.OfPoint(new XYZ(min.X, max.Y, min.Z)),
            transform.OfPoint(new XYZ(min.X, min.Y, max.Z)),
            transform.OfPoint(new XYZ(max.X, min.Y, max.Z)),
            transform.OfPoint(new XYZ(max.X, max.Y, max.Z)),
            transform.OfPoint(new XYZ(min.X, max.Y, max.Z))
        };
    }

    private static XYZ GetCenter(IReadOnlyCollection<XYZ> points)
    {
        XYZ sum = XYZ.Zero;
        foreach (XYZ point in points)
            sum += point;

        return sum * (1.0 / points.Count);
    }

    private static BufferPointsCollection BuildBoxWireframe(IReadOnlyList<XYZ> points)
    {
        return new BufferPointsCollection
        {
            new List<XYZ> { points[0], points[1] },
            new List<XYZ> { points[1], points[2] },
            new List<XYZ> { points[2], points[3] },
            new List<XYZ> { points[3], points[0] },
            new List<XYZ> { points[4], points[5] },
            new List<XYZ> { points[5], points[6] },
            new List<XYZ> { points[6], points[7] },
            new List<XYZ> { points[7], points[4] },
            new List<XYZ> { points[0], points[4] },
            new List<XYZ> { points[1], points[5] },
            new List<XYZ> { points[2], points[6] },
            new List<XYZ> { points[3], points[7] }
        };
    }

    private static BufferPointsCollection BuildArrowMesh(XYZ start, XYZ end, ArrowOptions options)
    {
        XYZ direction = end - start;
        double length = direction.GetLength();
        XYZ directionNormal = direction.Normalize();

        XYZ up = Math.Abs(directionNormal.Z) > 0.99 ? XYZ.BasisX : XYZ.BasisZ;
        XYZ xBasis = directionNormal.CrossProduct(up).Normalize();
        XYZ yBasis = directionNormal.CrossProduct(xBasis).Normalize();

        double shaftLength = Math.Max(0, length - options.HeadLength);
        XYZ shaftEnd = start + directionNormal * shaftLength;

        XYZ[] shaftBasePoints = GetCirclePoints(start, xBasis, yBasis, options.ShaftRadius, options.Tessellation);
        XYZ[] shaftTopPoints = GetCirclePoints(shaftEnd, xBasis, yBasis, options.ShaftRadius, options.Tessellation);
        XYZ[] headBasePoints = GetCirclePoints(shaftEnd, xBasis, yBasis, options.HeadRadius, options.Tessellation);

        var buffer = new BufferPointsCollection();

        for (int i = 0; i < options.Tessellation; i++)
        {
            int next = (i + 1) % options.Tessellation;

            buffer.Add(new List<XYZ> { shaftBasePoints[i], shaftTopPoints[i], shaftTopPoints[next] });
            buffer.Add(new List<XYZ> { shaftBasePoints[i], shaftTopPoints[next], shaftBasePoints[next] });
            buffer.Add(new List<XYZ> { headBasePoints[i], end, headBasePoints[next] });
            buffer.Add(new List<XYZ> { shaftTopPoints[i], headBasePoints[i], headBasePoints[next] });
            buffer.Add(new List<XYZ> { shaftTopPoints[i], headBasePoints[next], shaftTopPoints[next] });
        }

        for (int i = 0; i < options.Tessellation - 2; i++)
            buffer.Add(new List<XYZ> { shaftBasePoints[0], shaftBasePoints[i + 2], shaftBasePoints[i + 1] });

        return buffer;
    }

    private static XYZ[] GetCirclePoints(XYZ center, XYZ xBasis, XYZ yBasis, double radius, int segments)
    {
        XYZ[] points = new XYZ[segments];
        double angleStep = 2 * Math.PI / segments;

        for (int i = 0; i < segments; i++)
        {
            double angle = i * angleStep;
            points[i] = center + xBasis * (Math.Cos(angle) * radius) + yBasis * (Math.Sin(angle) * radius);
        }

        return points;
    }

    private static ArrowOptions CreateArrowOptions(double arrowLength)
    {
        double headLength = Math.Max(arrowLength * 0.25, MinimumArrowHeadLength);

        return new ArrowOptions(
            ShaftRadius: Math.Max(arrowLength * 0.025, 0.05),
            HeadRadius: Math.Max(arrowLength * 0.075, 0.15),
            HeadLength: Math.Min(headLength, arrowLength * 0.75),
            Tessellation: ArrowTessellation);
    }

    private static DisplayStyle[] GetAllDisplayStyles()
    {
        return Enum.GetValues(typeof(DisplayStyle)).Cast<DisplayStyle>().ToArray();
    }

    private readonly record struct ArrowOptions(
        double ShaftRadius,
        double HeadRadius,
        double HeadLength,
        int Tessellation);
}
