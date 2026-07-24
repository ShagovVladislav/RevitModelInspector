using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Rules;

public sealed class RequiredRoomFieldsRule : IModelRule
{
    public string Id => "ROOM-001";

    public string Name => "Обязательные данные помещения";

    public IReadOnlyCollection<ModelIssue> Check(
        IReadOnlyCollection<ElementData> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);

        var issues = new List<ModelIssue>();

        foreach (var element in elements)
        {
            if (element.Category != ElementCategory.Room)
                continue;
            
            var missingFields = new List<string>(capacity: 2);

            if (string.IsNullOrWhiteSpace(element.Number))
                missingFields.Add("номер");

            if (string.IsNullOrWhiteSpace(element.Name))
                missingFields.Add("имя");

            if (missingFields.Count == 0)
                continue;

            issues.Add(new ModelIssue(
                ruleId: Id,
                elementId: element.Id,
                severity: IssueSeverity.Warning,
                message: $"У помещения отсутствует {string.Join(" и ", missingFields)}."));
        }

        return issues;
    }
}