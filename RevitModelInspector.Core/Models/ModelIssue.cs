namespace RevitModelInspector.Core.Models;

public sealed class ModelIssue
{
    public string RuleId { get; }

    public long ElementId { get; }

    public IssueSeverity Severity { get; }

    public string Message { get; }

    public ModelIssue(
        string ruleId,
        long elementId,
        IssueSeverity severity,
        string message)
    {
        RuleId = ruleId
            ?? throw new ArgumentNullException(nameof(ruleId));

        ElementId = elementId;
        Severity = severity;

        Message = message
            ?? throw new ArgumentNullException(nameof(message));
    }
}