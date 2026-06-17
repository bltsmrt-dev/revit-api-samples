// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Sample.DirectContext3D.DirectContext;
using Sample.DirectContext3D.Graphics;

namespace Sample.DirectContext3D;

internal sealed class DebugContextController
{
    private readonly DirectContext3DManager _directContextManager = new();

    private UIApplication? _uiApplication;
    private UIDocument? _uiDocument;
    private Document? _document;
    private ElementId? _selectedElementId;
    private BufferDataProvider? _fullBoundingBoxProvider;
    private BufferDataProvider? _solidsBoundingBoxProvider;
    private BufferDataProvider? _frontVectorProvider;
    private BufferDataProvider? _rightVectorProvider;
    private bool _refreshPending;
    private bool _stopPending;
    private bool _eventsSubscribed;

    public bool IsActive => _directContextManager.DrawingStateActive;

    public void Start(UIApplication uiApplication, UIDocument uiDocument, FamilyInstance instance)
    {
        if (IsActive)
            Stop();

        _uiApplication = uiApplication;
        _uiDocument = uiDocument;
        _document = uiDocument.Document;
        _selectedElementId = instance.Id;

        _fullBoundingBoxProvider = BufferDataProvider.Create(new Color(255, 102, 0));
        _solidsBoundingBoxProvider = BufferDataProvider.Create(new Color(49, 145, 34));
        _frontVectorProvider = BufferDataProvider.Create(new Color(30, 130, 255));
        _rightVectorProvider = BufferDataProvider.Create(new Color(255, 70, 70));

        DebugGraphicsBuilder.PopulateProviders(
            instance,
            DebugGraphicsSettingsToggleHandler.Settings,
            _fullBoundingBoxProvider,
            _solidsBoundingBoxProvider,
            _frontVectorProvider,
            _rightVectorProvider);

        _directContextManager.ActivateDrawingState(
            uiDocument,
            new IBufferDataProvider[]
            {
                _fullBoundingBoxProvider,
                _solidsBoundingBoxProvider,
                _frontVectorProvider,
                _rightVectorProvider
            });

        SubscribeEvents();
        Application.SetButtonActive(true);
    }

    public void Stop()
    {
        UnsubscribeEvents();

        _refreshPending = false;
        _stopPending = false;
        _selectedElementId = null;
        _fullBoundingBoxProvider = null;
        _solidsBoundingBoxProvider = null;
        _frontVectorProvider = null;
        _rightVectorProvider = null;

        _directContextManager.DeactivateDrawingState();

        _uiApplication = null;
        _uiDocument = null;
        _document = null;

        Application.SetButtonActive(false);
    }

    public void RefreshActiveGraphics()
    {
        if (IsActive)
            Refresh();
    }

    private void Refresh()
    {
        if (_document == null || _selectedElementId == null ||
            _fullBoundingBoxProvider == null || _solidsBoundingBoxProvider == null ||
            _frontVectorProvider == null || _rightVectorProvider == null)
        {
            Stop();
            return;
        }

        if (_document.GetElement(_selectedElementId) is not FamilyInstance instance)
        {
            Stop();
            return;
        }

        DebugGraphicsBuilder.PopulateProviders(
            instance,
            DebugGraphicsSettingsToggleHandler.Settings,
            _fullBoundingBoxProvider,
            _solidsBoundingBoxProvider,
            _frontVectorProvider,
            _rightVectorProvider);

        _uiDocument?.UpdateAllOpenViews();
    }

    private void SubscribeEvents()
    {
        if (_eventsSubscribed || _uiApplication == null)
            return;

        _uiApplication.Application.DocumentChanged += OnDocumentChanged;
        _uiApplication.Idling += OnIdling;
        _eventsSubscribed = true;
    }

    private void UnsubscribeEvents()
    {
        if (!_eventsSubscribed || _uiApplication == null)
            return;

        _uiApplication.Application.DocumentChanged -= OnDocumentChanged;
        _uiApplication.Idling -= OnIdling;
        _eventsSubscribed = false;
    }

    private void OnDocumentChanged(object? sender, DocumentChangedEventArgs e)
    {
        if (_document == null || _selectedElementId == null)
            return;

        if (!IsTrackedDocument(e.GetDocument()))
            return;

        if (e.GetDeletedElementIds().Contains(_selectedElementId))
        {
            _stopPending = true;
            return;
        }

        if (e.GetModifiedElementIds().Contains(_selectedElementId))
            _refreshPending = true;
    }

    private void OnIdling(object? sender, IdlingEventArgs e)
    {
        if (_stopPending)
        {
            Stop();
            return;
        }

        if (!_refreshPending)
            return;

        _refreshPending = false;
        Refresh();
    }

    private bool IsTrackedDocument(Document changedDocument)
    {
        if (_document == null)
            return false;

        if (ReferenceEquals(changedDocument, _document))
            return true;

        if (!string.IsNullOrWhiteSpace(changedDocument.PathName) &&
            string.Equals(changedDocument.PathName, _document.PathName, StringComparison.OrdinalIgnoreCase))
            return true;

        return string.IsNullOrWhiteSpace(changedDocument.PathName) &&
               string.IsNullOrWhiteSpace(_document.PathName) &&
               string.Equals(changedDocument.Title, _document.Title, StringComparison.OrdinalIgnoreCase);
    }
}
