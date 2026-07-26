namespace RevitModelInspector.Core.Models;

public sealed class ElementData
{
    public long Id { get; }

    public ElementCategory Category { get; }

    public string? Name { get; }

    public string? Number { get; }
    
    public bool IsPlaced { get; }

    public ElementData(
        long id,
        ElementCategory category,
        string? name,
        string? number,
        bool isPlaced = true)
    {
        Id = id;
        Category = category;
        Name = name;
        Number = number;
        IsPlaced = isPlaced;
    }
}