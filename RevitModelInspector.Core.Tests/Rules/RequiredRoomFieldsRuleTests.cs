using FluentAssertions;
using NUnit.Framework;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Core.Tests.Rules;

[TestFixture]
public sealed class RequiredRoomFieldsRuleTests
{
    private readonly RequiredRoomFieldsRule _rule = new();

    [Test]
    public void Check_WhenRoomHasNameAndNumber_ShouldReturnNoIssues()
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            name: "Кухня",
            number: "101");

        var issues = _rule.Check([room]);

        issues.Should().BeEmpty();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Check_WhenRoomNumberIsMissing_ShouldReturnWarning(string? number)
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            name: "Кухня",
            number: number);

        var issue = _rule.Check([room]).Should().ContainSingle().Subject;

        issue.Should().BeEquivalentTo(new
        {
            RuleId = "ROOM-001",
            ElementId = 42L,
            Severity = IssueSeverity.Warning,
            Message = "У помещения отсутствует номер."
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Check_WhenRoomNameIsMissing_ShouldReturnWarning(string? name)
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            name: name,
            number: "101");

        var issue = _rule.Check([room]).Should().ContainSingle().Subject;

        issue.Should().BeEquivalentTo(new
        {
            RuleId = "ROOM-001",
            ElementId = 42L,
            Severity = IssueSeverity.Warning,
            Message = "У помещения отсутствует имя."
        });
    }

    [Test]
    public void Check_WhenRoomNameAndNumberAreMissing_ShouldReturnSingleCombinedIssue()
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            name: null,
            number: null);

        var issue = _rule.Check([room]).Should().ContainSingle().Subject;

        issue.Should().BeEquivalentTo(new
        {
            RuleId = "ROOM-001",
            ElementId = 42L,
            Severity = IssueSeverity.Warning,
            Message = "У помещения отсутствует номер и имя."
        });
    }

    [Test]
    public void Check_WhenElementIsNotRoom_ShouldIgnoreElement()
    {
        var door = CreateElement(
            id: 42,
            category: ElementCategory.Door,
            name: null,
            number: null);

        var issues = _rule.Check([door]);

        issues.Should().BeEmpty();
    }

    [Test]
    public void Check_WhenSeveralElementsAreProvided_ShouldReturnIssuesOnlyForInvalidRooms()
    {
        ElementData[] elements =
        [
            CreateElement(1, ElementCategory.Room, "Кухня", "101"),
            CreateElement(2, ElementCategory.Room, null, "102"),
            CreateElement(3, ElementCategory.Room, "Спальня", " "),
            CreateElement(4, ElementCategory.Door, null, null)
        ];

        var issues = _rule.Check(elements);

        issues.Select(issue => issue.ElementId)
            .Should()
            .Equal(2L, 3L);
    }

    [Test]
    public void Check_WhenElementsAreNull_ShouldThrowArgumentNullException()
    {
        var act = () => _rule.Check(null!);

        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("elements");
    }

    private static ElementData CreateElement(
        long id,
        ElementCategory category,
        string? name,
        string? number)
    {
        return new ElementData(id, category, name, number);
    }
}
