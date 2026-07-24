using FluentAssertions;
using NUnit.Framework;
using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Tests.Models;

[TestFixture]
public sealed class ModelIssueTests
{
    [Test]
    public void Constructor_WhenValuesAreProvided_ShouldStoreThem()
    {
        var issue = new ModelIssue(
            ruleId: "ROOM-001",
            elementId: 42,
            severity: IssueSeverity.Warning,
            message: "У помещения отсутствует имя.");

        issue.Should().BeEquivalentTo(new
        {
            RuleId = "ROOM-001",
            ElementId = 42L,
            Severity = IssueSeverity.Warning,
            Message = "У помещения отсутствует имя."
        });
    }

    [Test]
    public void Constructor_WhenRuleIdIsNull_ShouldThrowArgumentNullException()
    {
        var act = () => new ModelIssue(
            ruleId: null!,
            elementId: 42,
            severity: IssueSeverity.Warning,
            message: "У помещения отсутствует имя.");

        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("ruleId");
    }

    [Test]
    public void Constructor_WhenMessageIsNull_ShouldThrowArgumentNullException()
    {
        var act = () => new ModelIssue(
            ruleId: "ROOM-001",
            elementId: 42,
            severity: IssueSeverity.Warning,
            message: null!);

        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("message");
    }
}
