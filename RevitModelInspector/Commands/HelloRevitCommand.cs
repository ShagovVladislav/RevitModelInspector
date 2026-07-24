using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Commands;

[Transaction(TransactionMode.ReadOnly)]
public sealed class HelloRevitCommand : IExternalCommand
{
    public Result Execute(
        ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        try
        {
            UIDocument? uiDocument =
                commandData.Application.ActiveUIDocument;

            if (uiDocument is null)
            {
                message = "Нет активного документа Revit.";
                return Result.Cancelled;
            }

            Document document = uiDocument.Document;

            using var collector =
                new FilteredElementCollector(document);

            Room[] rooms = collector
                .OfCategory(BuiltInCategory.OST_Rooms)
                .WhereElementIsNotElementType()
                .OfType<Room>()
                .ToArray();

            ElementData[] roomData = rooms
                .Select(room => new ElementData(
                    id: room.Id.Value,
                    category: ElementCategory.Room,
                    name: room.Name,
                    number: room.Number))
                .ToArray();

            var rule = new RequiredRoomFieldsRule();
            IReadOnlyCollection<ModelIssue> issues =
                rule.Check(roomData);

            TaskDialog.Show(
                "Revit Model Inspector",
                $"""
                 Документ: {document.Title}
                 Найдено помещений: {rooms.Length}
                 Найдено нарушений: {issues.Count}
                 """);

            return Result.Succeeded;
        }
        catch (Exception exception)
        {
            message = exception.Message;
            return Result.Failed;
        }
    }
}