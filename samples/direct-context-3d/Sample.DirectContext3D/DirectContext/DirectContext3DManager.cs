// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB.ExternalService;
using Autodesk.Revit.UI;

namespace Sample.DirectContext3D.DirectContext;

internal sealed class DirectContext3DManager
{
    private DirectContext3DServer? _directContextServer;

    public bool DrawingStateActive { get; private set; }
    public UIDocument? DrawingStateTargetDocument { get; private set; }

    public void ActivateDrawingState(UIDocument uiDocument, IEnumerable<IBufferDataProvider>? dataProviders = null)
    {
        if (DrawingStateActive)
            DeactivateDrawingState();

        _directContextServer = new DirectContext3DServer(uiDocument, dataProviders);
        ActivateService();

        DrawingStateTargetDocument = uiDocument;
        DrawingStateActive = true;
        DrawingStateTargetDocument.UpdateAllOpenViews();
    }

    public void AddProvider(IBufferDataProvider provider)
    {
        _directContextServer?.AddProvider(provider);
        DrawingStateTargetDocument?.UpdateAllOpenViews();
    }

    public void RemoveProvider(IBufferDataProvider provider)
    {
        _directContextServer?.RemoveProvider(provider);
        DrawingStateTargetDocument?.UpdateAllOpenViews();
    }

    public void DeactivateDrawingState()
    {
        if (!DrawingStateActive || _directContextServer == null)
            return;

        try
        {
            ExternalServiceRegistry
                .GetService(_directContextServer.GetServiceId())
                .RemoveServer(_directContextServer.GetServerId());
        }
        catch
        {
            // The server may already be gone if Revit is shutting down or the service reset.
        }

        _directContextServer = null;
        DrawingStateActive = false;

        UIDocument? targetDocument = DrawingStateTargetDocument;
        DrawingStateTargetDocument = null;
        targetDocument?.UpdateAllOpenViews();
    }

    private void ActivateService()
    {
        if (_directContextServer == null)
            return;

        var directContextService = (MultiServerService)ExternalServiceRegistry.GetService(_directContextServer.GetServiceId());
        directContextService.AddServer(_directContextServer);
        directContextService.SetActiveServers(new List<Guid> { _directContextServer.GetServerId() });
    }
}

