using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Inspection;

public sealed record ModelInspectionResult(
    string DocumentTitle,
    int RoomCount,
    IReadOnlyCollection<ModelIssue> Issues);