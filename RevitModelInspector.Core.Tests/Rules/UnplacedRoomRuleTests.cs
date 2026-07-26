using FluentAssertions;
using NUnit.Framework;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Core.Rules;

namespace RevitModelInspector.Core.Tests.Rules;

[TestFixture]
public sealed class UnplacedRoomRuleTests
{
    private readonly UnplacedRoomRule _rule = new();

    [Test]
    public void Check_WhenRoomIsPlaced_ShouldReturnNoIssues()
    {
        var room = CreateElement(
            id: 1,
            category: ElementCategory.Room,
            number: "101",
            isPlaced: true);

        var issues = _rule.Check([room]);

        issues.Should().BeEmpty();
    }

    [Test]
    public void Check_WhenRoomIsUnplaced_ShouldReturnWarning()
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            number: "101",
            isPlaced: false);

        var issue = _rule.Check([room]).Should().ContainSingle().Subject;

        issue.Should().BeEquivalentTo(new
        {
            RuleId = "ROOM-003",
            ElementId = 42L,
            Severity = IssueSeverity.Warning,
            Message = "Помещение не размещено в модели"
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Check_WhenUnplacedRoomNumberIsMissing_ShouldStillReturnWarning(
        string? number)
    {
        var room = CreateElement(
            id: 42,
            category: ElementCategory.Room,
            number: number,
            isPlaced: false);

        var issues = _rule.Check([room]);

        issues.Should().ContainSingle();
    }

    [Test]
    public void Check_WhenNonRoomElementIsUnplaced_ShouldIgnoreElement()
    {
        var door = CreateElement(
            id: 1,
            category: ElementCategory.Door,
            number: "101",
            isPlaced: false);

        var issues = _rule.Check([door]);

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
        string? number,
        bool isPlaced)
    {
        return new ElementData(
            id,
            category,
            name: "Помещение",
            number,
            isPlaced);
    }
}
