using FluentAssertions;
using NUnit.Framework;
using RevitModelInspector.Core.Models;

namespace RevitModelInspector.Core.Tests.Models;

[TestFixture]
public sealed class ElementDataTests
{
    [Test]
    public void Constructor_WhenValuesAreProvided_ShouldStoreThem()
    {
        var element = new ElementData(
            id: 42,
            category: ElementCategory.Room,
            name: "Кухня",
            number: "101");

        element.Should().BeEquivalentTo(new
        {
            Id = 42L,
            Category = ElementCategory.Room,
            Name = "Кухня",
            Number = "101"
        });
    }

    [Test]
    public void Constructor_WhenNameAndNumberAreMissing_ShouldAllowNullValues()
    {
        var element = new ElementData(
            id: 42,
            category: ElementCategory.Room,
            name: null,
            number: null);

        element.Name.Should().BeNull();
        element.Number.Should().BeNull();
    }
}
