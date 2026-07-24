using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Rules;

public interface IModelRule
{
    string Id { get; }

    string Name { get; }

    IReadOnlyCollection<ModelIssue> Check(IReadOnlyCollection<ElementData> elements);
}