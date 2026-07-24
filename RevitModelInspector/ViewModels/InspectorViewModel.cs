using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using RevitModelInspector.Core.Models;
using RevitModelInspector.Inspection;

namespace RevitModelInspector.ViewModels;

public sealed class InspectorViewModel : INotifyPropertyChanged
{
    private string _documentTitle;
    private int _roomCount;

    public string DocumentTitle
    {
        get => _documentTitle;
        private set
        {
            if (_documentTitle == value)
                return;

            _documentTitle = value;
            OnPropertyChanged();
        }
    }

    public int RoomCount
    {
        get => _roomCount;
        private set
        {
            if (_roomCount == value)
                return;

            _roomCount = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<ModelIssue> Issues { get; }

    public int IssueCount => Issues.Count;

    public ICommand RefreshCommand { get; }

    public InspectorViewModel(
        string documentTitle,
        int roomCount,
        IReadOnlyCollection<ModelIssue> issues,
        Action requestRefresh)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentTitle);
        ArgumentNullException.ThrowIfNull(issues);
        ArgumentNullException.ThrowIfNull(requestRefresh);

        _documentTitle = documentTitle;
        _roomCount = roomCount;

        Issues = new ObservableCollection<ModelIssue>(issues);

        RefreshCommand = new DelegateCommand(requestRefresh);
    }

    public void Update(ModelInspectionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        DocumentTitle = result.DocumentTitle;
        RoomCount = result.RoomCount;

        Issues.Clear();

        foreach (var issue in result.Issues)
        {
            Issues.Add(issue);
        }

        OnPropertyChanged(nameof(IssueCount));
    }

    public event PropertyChangedEventHandler?
        PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}