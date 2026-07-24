using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Inspection;

public class RoomInspectionService
{
    private readonly IModelRule _rule;

    public RoomInspectionService(IModelRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rule = rule;
    }

    public ModelInspectionResult Inspect(Document doc)
    {
        ArgumentNullException.ThrowIfNull(doc);

        using var collector = new FilteredElementCollector(doc);

        var rooms = collector
            .OfCategory(BuiltInCategory.OST_Rooms)
            .WhereElementIsNotElementType()
            .OfType<Room>()
            .ToArray();

        var roomData = rooms.Select(room => 
            new ElementData(room.Id.Value, ElementCategory.Room, room.Name, room.Number))
            .ToArray();

        var issues = _rule.Check(roomData);
        
        return new ModelInspectionResult(doc.Title, rooms.Length, issues);
    }
}