using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Inspection;

public class RoomInspectionService
{
    private readonly IReadOnlyCollection<IModelRule> _rules;

    public RoomInspectionService(IEnumerable<IModelRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToArray();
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

        var roomData = rooms
            .Select(room => new ElementData(
                room.Id.Value,
                ElementCategory.Room,
                GetStringParameter(room, BuiltInParameter.ROOM_NAME),
                GetStringParameter(room, BuiltInParameter.ROOM_NUMBER),
                room.Location is not null))
            .ToArray();

        var issues = _rules.SelectMany(rule => rule.Check(roomData)).ToArray();
        
        return new ModelInspectionResult(doc.Title, rooms.Length, issues);
    }
    
    private static string? GetStringParameter(Element element, BuiltInParameter parameterId)
    {
        var parameter = element.get_Parameter(parameterId);

        if (parameter is null || parameter.StorageType != StorageType.String)
            return null;

        return parameter.AsString();
    }
}