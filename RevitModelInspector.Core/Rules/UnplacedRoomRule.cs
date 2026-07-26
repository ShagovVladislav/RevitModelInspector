using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Rules;

public class UnplacedRoomRule : IModelRule
{
    public string Id => "ROOM-003";
    public string Name => "Неразмещённые помещения";
    public IReadOnlyCollection<ModelIssue> Check(IReadOnlyCollection<ElementData> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);

        var issues = elements.Where(element => element.Category == ElementCategory.Room)
            .Where(element => !element.IsPlaced)
            .Select(element => new ModelIssue(Id, element.Id, IssueSeverity.Warning, "Помещение не размещено в модели"))
            .ToArray();
        
        return issues;
    }
}