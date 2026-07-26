using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;
using RevitModelInspector.Views;
using System.Windows.Interop;
using RevitModelInspector.ExternalEvents;
using RevitModelInspector.Inspection;
using RevitModelInspector.ViewModels;

namespace RevitModelInspector.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class HelloRevitCommand : IExternalCommand
{
    private static InspectorWindow? _inspectorWindow;
    private static RefreshInspectorExternalEventHandler? _refreshHandler;
    private static ExternalEvent? _refreshExternalEvent;
    private static readonly RoomInspectionService InspectionService = new(new RequiredRoomFieldsRule());
    private static ShowElementExternalEventHandler? _showElementHandler;
    private static ExternalEvent? _showElementExternalEvent;
    private static FixRoomExternalEventHandler? _fixRoomHandler;
    private static ExternalEvent? _fixRoomExternalEvent;

    public Result Execute(
        ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        try
        {
            var uiDocument =
                commandData.Application.ActiveUIDocument;

            if (uiDocument is null)
            {
                message = "Нет активного документа Revit.";
                return Result.Cancelled;
            }

            var document = uiDocument.Document;

            var inspection = InspectionService.Inspect(document);

            EnsureExternalEvents();
            var viewModel = new InspectorViewModel(inspection.DocumentTitle, inspection.RoomCount, inspection.Issues,
                RequestRefresh, RequestShowElement, RequestFixRoom);

            _refreshHandler!.SetViewModel(viewModel);
            _fixRoomHandler!.SetViewModel(viewModel);
            _refreshHandler!.SetViewModel(viewModel);
            ShowInspectorWindow(commandData.Application, viewModel);

            return Result.Succeeded;
        }
        catch (Exception exception)
        {
            message = exception.Message;
            return Result.Failed;
        }
    }

    private static void ShowInspectorWindow(UIApplication uiApp, InspectorViewModel viewModel)
    {
        if (_inspectorWindow is not null)
        {
            _inspectorWindow.DataContext = viewModel;
            _inspectorWindow.Activate();
            return;
        }

        _inspectorWindow = new InspectorWindow(viewModel);

        var helper = new WindowInteropHelper(_inspectorWindow)
        {
            Owner = uiApp.MainWindowHandle
        };

        _inspectorWindow.Closed += (_, _) =>
        {
            _inspectorWindow = null;

            _refreshExternalEvent?.Dispose();
            _refreshExternalEvent = null;
            _refreshHandler = null;
            _showElementExternalEvent?.Dispose();
            _showElementExternalEvent = null;
            _showElementHandler = null;
            _fixRoomExternalEvent?.Dispose();
            _fixRoomExternalEvent = null;
            _fixRoomHandler = null;
        };

        _inspectorWindow.Show();
    }

    private static void EnsureExternalEvents()
    {
        if (_refreshExternalEvent is null)
        {
            _refreshHandler =
                new RefreshInspectorExternalEventHandler(
                    InspectionService);

            _refreshExternalEvent =
                ExternalEvent.Create(_refreshHandler);
        }

        if (_showElementExternalEvent is null)
        {
            _showElementHandler =
                new ShowElementExternalEventHandler();

            _showElementExternalEvent =
                ExternalEvent.Create(_showElementHandler);
        }
        
        if (_fixRoomExternalEvent is null)
        {
            _fixRoomHandler =
                new FixRoomExternalEventHandler(
                    InspectionService);

            _fixRoomExternalEvent =
                ExternalEvent.Create(_fixRoomHandler);
        }
    }

    private static void RequestRefresh()
    {
        _refreshExternalEvent?.Raise();
    }

    private static void RequestShowElement(string documentTitle, long elementId)
    {
        if (_showElementHandler is null || _showElementExternalEvent is null)
            return;

        _showElementHandler.SetRequest(documentTitle, elementId);

        _showElementExternalEvent.Raise();
    }
    
    private static void RequestFixRoom(
        string documentTitle,
        long elementId,
        string? name,
        string? number)
    {
        if (_fixRoomHandler is null ||
            _fixRoomExternalEvent is null)
        {
            return;
        }

        var request = new FixRoomRequest(
            DocumentTitle: documentTitle,
            ElementId: elementId,
            Name: name,
            Number: number);

        _fixRoomHandler.SetRequest(request);
        _fixRoomExternalEvent.Raise();
    }
}