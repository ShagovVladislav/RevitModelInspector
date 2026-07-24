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

            EnsureRefreshExternalEvent();
            var viewModel = new InspectorViewModel(inspection.DocumentTitle, inspection.RoomCount, inspection.Issues, RequestRefresh);
            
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
        };
        
        _inspectorWindow.Show();
    }

    private static void EnsureRefreshExternalEvent()
    {
        if (_refreshHandler is not null)
            return;
        
        _refreshHandler = new RefreshInspectorExternalEventHandler(InspectionService);
        
        _refreshExternalEvent = ExternalEvent.Create(_refreshHandler);
    }

    private static void RequestRefresh()
    {
        _refreshExternalEvent?.Raise();
    }
}