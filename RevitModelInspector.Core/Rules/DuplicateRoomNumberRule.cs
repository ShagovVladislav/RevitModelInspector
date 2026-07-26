using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Rules;

public sealed class DuplicateRoomNumberRule : IModelRule
{
    public string Id => "ROOM-002";

    public string Name => "Повторяющиеся номера помещений";

    public IReadOnlyCollection<ModelIssue> Check(IReadOnlyCollection<ElementData> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);

        var duplicates = elements
            .Where(element =>
                element.Category == ElementCategory.Room &&
                !string.IsNullOrWhiteSpace(element.Number))
            .GroupBy(
                element => element.Number!.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group)
            .Select(element => new ModelIssue(
                ruleId: Id,
                elementId: element.Id,
                severity: IssueSeverity.Warning,
                message:
                    $"Номер помещения \"{element.Number!.Trim()}\" используется несколькими помещениями."))
            .ToArray();

        return duplicates;
    }
}
