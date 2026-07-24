using RevitModelInspector.Core.Models;

namespace RevitModelInspector.ViewModels;

public sealed class InspectorViewModel
{
    public string DocumentTitle { get; }

    public int RoomCount { get; }

    public IReadOnlyCollection<ModelIssue> Issues { get; }

    public int IssueCount => Issues.Count;

    public InspectorViewModel(
        string documentTitle,
        int roomCount,
        IReadOnlyCollection<ModelIssue> issues)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentTitle);
        ArgumentNullException.ThrowIfNull(issues);

        DocumentTitle = documentTitle;
        RoomCount = roomCount;
        Issues = issues.ToArray();
    }
}