using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using RevitModelInspector.Inspection;
using RevitModelInspector.ViewModels;

namespace RevitModelInspector.ExternalEvents;

public class FixRoomExternalEventHandler : IExternalEventHandler
{
    private readonly RoomInspectionService _inspectionService;

    private InspectorViewModel? _viewModel;

    private FixRoomRequest? _request;

    public FixRoomExternalEventHandler(RoomInspectionService inspectionService)
    {
        ArgumentNullException.ThrowIfNull(inspectionService);
        _inspectionService = inspectionService;
    }
    
    public void SetViewModel(InspectorViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _viewModel = viewModel;
    }

    public void SetRequest(FixRoomRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        _request = request;
    }

    public void Execute(UIApplication app)
    {
        var request = _request;
        _request = null;
        
        if (request is null)
            return;

        try
        {
            var uiDocument = app.ActiveUIDocument;
            
            if (uiDocument is null)
                return;
            
            var document = uiDocument.Document;
            
            if (!string.Equals(document.Title, request.DocumentTitle, StringComparison.Ordinal))
            {
                TaskDialog.Show("Revit Model Inspector",
                    "Активен другой документ. Обновите список нарушений.");

                return;
            }
            
            if (string.IsNullOrWhiteSpace(request.Name) && string.IsNullOrWhiteSpace(request.Number))
            {
                TaskDialog.Show("Revit Model Inspector",
                    "Укажите имя или номер помещения.");

                return;
            }

            var elementId = new ElementId(request.ElementId);
            
            if (document.GetElement(elementId) is not Room room)
            {
                TaskDialog.Show(
                    "Revit Model Inspector",
                    "Помещение больше не существует.");

                return;
            }

            using var transaction = new Transaction(document, "Исправить данные помещения");
            
            if (transaction.Start() !=  TransactionStatus.Started)
                return;

            var changed = false;

            changed |= SetStringParameter(room, BuiltInParameter.ROOM_NAME, request.Name);
            
            changed |= SetStringParameter(room, BuiltInParameter.ROOM_NUMBER, request.Number);

            if (!changed)
            {
                transaction.RollBack();
                TaskDialog.Show(
                    "Revit Model Inspector",
                    "Изменения не заданы.");

                return;
            }
            
            var status = transaction.Commit();
            
            if (status != TransactionStatus.Committed)
            {
                TaskDialog.Show(
                    "Revit Model Inspector",
                    "Revit не смог сохранить изменения.");

                return;
            }

            var result = _inspectionService.Inspect(document);
            
            _viewModel?.Update(result);
        }
        catch (Exception e)
        {
            TaskDialog.Show("Revit Model Inspector",
                $"Не удалось исправить помещение:\n{e.Message}");
        }
    }

    private bool SetStringParameter(Element element, BuiltInParameter parameterId, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;
        
        var parameter = element.get_Parameter(parameterId);
        
        if (parameter is null)
            throw new InvalidOperationException($"Параметр {parameterId} не найден.");
        
        if (parameter.IsReadOnly)
            throw new InvalidOperationException($"Параметр {parameterId} недоступен для изменения.");
        
        if (parameter.StorageType != StorageType.String)
        {
            throw new InvalidOperationException(
                $"Параметр {parameterId} не является строковым.");
        }
        
        var changed = parameter.Set(value.Trim());

        if (!changed)
        {
            throw new InvalidOperationException($"Не удалось изменить параметр {parameterId}.");
        }

        return true;
    }

    public string GetName()
    {
        return "Fix Model Inspector Room";
    }
}