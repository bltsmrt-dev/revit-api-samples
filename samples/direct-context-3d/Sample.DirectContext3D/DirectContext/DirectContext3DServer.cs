// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.DirectContext3D;
using Autodesk.Revit.DB.ExternalService;
using Autodesk.Revit.UI;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class DirectContext3DServer : IDirectContext3DServer
{
    private static readonly Guid ServerGuid = new("51722E8A-CB08-45CB-9289-09014621DBAF");
    private readonly List<IBufferDataProvider> _bufferDataProviders;
    private readonly string _targetDocumentKey;

    public DirectContext3DServer(UIDocument uiDocument, IEnumerable<IBufferDataProvider>? dataProviders = null)
    {
        _targetDocumentKey = GetDocumentKey(uiDocument.Document);
        _bufferDataProviders = dataProviders?.ToList() ?? new List<IBufferDataProvider>();
    }

    public Guid GetServerId() => ServerGuid;
    public ExternalServiceId GetServiceId() => ExternalServices.BuiltInExternalServices.DirectContext3DService;
    public string GetVendorId() => "BLTSMRT";
    public string GetApplicationId() => "Sample.DirectContext3D";
    public string GetSourceId() => string.Empty;
    public string GetName() => "Sample DirectContext3D Server";
    public string GetDescription() => "Renders sample DirectContext3D debug graphics.";
    public bool UsesHandles() => false;
    public bool UseInTransparentPass(View view) => true;

    public void AddProvider(IBufferDataProvider provider)
    {
        if (!_bufferDataProviders.Contains(provider))
            _bufferDataProviders.Add(provider);
    }

    public void RemoveProvider(IBufferDataProvider provider)
    {
        _bufferDataProviders.Remove(provider);
    }

    public bool CanExecute(View view)
    {
        if (GetDocumentKey(view.Document) != _targetDocumentKey)
            return false;

        if (view.IsTemplate)
            return false;

        return view.ViewType switch
        {
            ViewType.FloorPlan => true,
            ViewType.EngineeringPlan => true,
            ViewType.AreaPlan => true,
            ViewType.CeilingPlan => true,
            ViewType.Elevation => true,
            ViewType.Section => true,
            ViewType.ThreeD => true,
            _ => false
        };
    }

    public Outline GetBoundingBox(View view)
    {
        if (GetDocumentKey(view.Document) != _targetDocumentKey || _bufferDataProviders.Count == 0)
            return new Outline(XYZ.Zero, XYZ.Zero);

        BoundingBoxXYZ? boundingBox = null;

        foreach (IBufferDataProvider provider in _bufferDataProviders)
            boundingBox = boundingBox.CombineWith(provider.GetBoundingBox());

        boundingBox ??= GeometryExtensions.CreateEmptyBoundingBox();
        return new Outline(boundingBox.Min, boundingBox.Max);
    }

    public void RenderScene(View view, DisplayStyle displayStyle)
    {
        if (GetDocumentKey(view.Document) != _targetDocumentKey)
            return;

        foreach (IBufferDataProvider provider in _bufferDataProviders)
        {
            provider.Build(displayStyle);
            provider.Flush(displayStyle);
        }
    }

    private static string GetDocumentKey(Document document)
    {
        if (!string.IsNullOrWhiteSpace(document.PathName))
            return document.PathName;

        return document.Title;
    }
}

