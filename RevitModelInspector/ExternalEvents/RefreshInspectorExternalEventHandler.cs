using Autodesk.Revit.UI;
using RevitModelInspector.Inspection;
using RevitModelInspector.ViewModels;

namespace RevitModelInspector.ExternalEvents;

public sealed class RefreshInspectorExternalEventHandler
    : IExternalEventHandler
{
    private readonly RoomInspectionService
        _inspectionService;

    private InspectorViewModel?
        _viewModel;

    public RefreshInspectorExternalEventHandler(
        RoomInspectionService inspectionService)
    {
        ArgumentNullException.ThrowIfNull(inspectionService);
        _inspectionService = inspectionService;
    }

    public void SetViewModel(InspectorViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _viewModel = viewModel;
    }

    public void Execute(UIApplication application)
    {
        try
        {
            var uiDocument = application.ActiveUIDocument;

            if (uiDocument is null) return;

            var result = _inspectionService.Inspect(uiDocument.Document);

            _viewModel?.Update(result);
        }
        catch (Exception exception)
        {
            TaskDialog.Show(
                "Revit Model Inspector",
                $"Не удалось обновить данные:\n{exception.Message}");
        }
    }

    public string GetName()
    {
        return "Refresh Revit Model Inspector";
    }
}