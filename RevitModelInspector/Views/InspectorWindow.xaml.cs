using RevitModelInspector.ViewModels;

namespace RevitModelInspector.Views;

public partial class InspectorWindow
{
    public InspectorWindow(InspectorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}