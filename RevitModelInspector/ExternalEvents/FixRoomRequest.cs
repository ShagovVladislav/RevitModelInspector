namespace RevitModelInspector.ExternalEvents;

public sealed record FixRoomRequest(string DocumentTitle, long ElementId, string? Name, string? Number);