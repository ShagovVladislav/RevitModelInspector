using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;
using RevitModelInspector.Views;
using System.Windows.Interop;
using RevitModelInspector.ViewModels;

namespace RevitModelInspector.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class HelloRevitCommand : IExternalCommand
{
    private static InspectorWindow? _inspectorWindow;
    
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

            using var collector =
                new FilteredElementCollector(document);

            var rooms = collector
                .OfCategory(BuiltInCategory.OST_Rooms)
                .WhereElementIsNotElementType()
                .OfType<Room>()
                .ToArray();

            var roomData = rooms
                .Select(room => new ElementData(
                    id: room.Id.Value,
                    category: ElementCategory.Room,
                    name: room.Name,
                    number: room.Number))
                .ToArray();

            var rule = new RequiredRoomFieldsRule();
            var issues = rule.Check(roomData);

            var viewModel = new InspectorViewModel(document.Title, rooms.Length, issues);
            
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

        _inspectorWindow.Closed += (_, _) => _inspectorWindow = null;
        
        _inspectorWindow.Show();
    }
}