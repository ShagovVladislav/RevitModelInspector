using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitModelInspector.ExternalEvents;

public sealed class ShowElementExternalEventHandler : IExternalEventHandler
{
    private long? _requestedElementId;
    private string? _requestedDocumentTitle;

    public void SetRequest(string documentTitle, long elementId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            documentTitle);

        _requestedDocumentTitle = documentTitle;
        _requestedElementId = elementId;
    }
    
    public void Execute(UIApplication app)
    {
        var requestedDocumentTitle = _requestedDocumentTitle;
        var requestedElementId = _requestedElementId;

        _requestedDocumentTitle = null;
        _requestedElementId = null;
        
        if (requestedDocumentTitle is null || requestedElementId is null)
            return;

        try
        {
            var uiDocument = app.ActiveUIDocument;

            if (uiDocument is null)
                return;

            var document = uiDocument.Document;

            if (!string.Equals(
                    document.Title,
                    requestedDocumentTitle,
                    StringComparison.Ordinal))
            {
                TaskDialog.Show(
                    "Revit Model Inspector",
                    "Активен другой документ. Обновите список нарушений.");

                return;
            }

            var elementId = new ElementId(requestedElementId.Value);

            var element = document.GetElement(elementId);

            if (element is null)
            {
                TaskDialog.Show(
                    "Revit Model Inspector",
                    "Элемент больше не существует. Обновите список нарушений.");

                return;
            }

            uiDocument.Selection.SetElementIds([elementId]);

            uiDocument.ShowElements(elementId);
        }
        catch (Exception e)
        {
            TaskDialog.Show(
                "Revit Model Inspector",
                $"Не удалось показать элемент:\n{e.Message}");
        }
    }

    public string GetName()
    {
        return "Show Model Inspector Element";
    }
}