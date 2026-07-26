using FluentAssertions;
using NUnit.Framework;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Core.Tests.Rules;

[TestFixture]
public sealed class DuplicateRoomNumberRuleTests
{
    private readonly DuplicateRoomNumberRule _rule = new();

    [Test]
    public void Check_WhenRoomNumbersAreUnique_ShouldReturnNoIssues()
    {
        ElementData[] rooms =
        [
            CreateElement(1, ElementCategory.Room, "Кухня", "101"),
            CreateElement(2, ElementCategory.Room, "Спальня", "102")
        ];

        var issues = _rule.Check(rooms);

        issues.Should().BeEmpty();
    }

    [Test]
    public void Check_WhenTwoRoomsHaveSameNumber_ShouldReturnIssueForEachRoom()
    {
        ElementData[] rooms =
        [
            CreateElement(10, ElementCategory.Room, "Кухня", "101"),
            CreateElement(20, ElementCategory.Room, "Спальня", "101")
        ];

        var issues = _rule.Check(rooms);

        issues.Should().HaveCount(2);
        issues.Select(issue => issue.ElementId)
            .Should()
            .Equal(10L, 20L);
        issues.Should().AllSatisfy(issue =>
        {
            issue.RuleId.Should().Be("ROOM-002");
            issue.Severity.Should().Be(IssueSeverity.Warning);
            issue.Message.Should()
                .Be("Номер помещения \"101\" используется несколькими помещениями.");
        });
    }

    [Test]
    public void Check_WhenNumbersDifferOnlyBySpacesOrCase_ShouldTreatThemAsDuplicates()
    {
        ElementData[] rooms =
        [
            CreateElement(1, ElementCategory.Room, "Первая", " a-101 "),
            CreateElement(2, ElementCategory.Room, "Вторая", "A-101")
        ];

        var issues = _rule.Check(rooms);

        issues.Select(issue => issue.ElementId)
            .Should()
            .Equal(1L, 2L);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Check_WhenSeveralRoomsHaveMissingNumbers_ShouldReturnNoIssues(
        string? number)
    {
        ElementData[] rooms =
        [
            CreateElement(1, ElementCategory.Room, "Первая", number),
            CreateElement(2, ElementCategory.Room, "Вторая", number)
        ];

        var issues = _rule.Check(rooms);

        issues.Should().BeEmpty();
    }

    [Test]
    public void Check_WhenDoorAndRoomHaveSameNumber_ShouldReturnNoIssues()
    {
        ElementData[] elements =
        [
            CreateElement(1, ElementCategory.Room, "Помещение", "101"),
            CreateElement(2, ElementCategory.Door, "Дверь", "101")
        ];

        var issues = _rule.Check(elements);

        issues.Should().BeEmpty();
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
