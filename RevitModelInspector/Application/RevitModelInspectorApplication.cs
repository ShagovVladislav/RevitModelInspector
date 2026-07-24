using Autodesk.Revit.UI;
using RevitModelInspector.Commands;

namespace RevitModelInspector.Application;

public sealed class RevitModelInspectorApplication : IExternalApplication
{
    private const string TabName = "Model Inspector";
    private const string PanelName = "Проверка модели";
    
    public Result OnStartup(UIControlledApplication application)
    {
        application.CreateRibbonTab(TabName);
        
        var ribbonPanel = application.CreateRibbonPanel(TabName, PanelName);
        
        var assemblyPath = typeof(RevitModelInspectorApplication).Assembly.Location;
        
        var commandClassName = typeof(HelloRevitCommand).FullName;

        var buttonData = new PushButtonData(
            "Open Model Inspector",
            "Проверить \nмодель",
            assemblyPath,
            commandClassName)
        {
            ToolTip = "Проверить BIM-модель на типовые ошибки"
        };
        
        ribbonPanel.AddItem(buttonData);
        
        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        return Result.Succeeded;
    }
}