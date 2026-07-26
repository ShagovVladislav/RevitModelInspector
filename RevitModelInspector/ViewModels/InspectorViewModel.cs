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
    private ModelIssue? _selectedIssue;
    private string _newRoomName = string.Empty;
    private string _newRoomNumber = string.Empty;
    private readonly DelegateCommand _showElementCommand;
    private readonly DelegateCommand _fixRoomCommand;
    
    public string NewRoomName
    {
        get => _newRoomName;
        set
        {
            if (_newRoomName == value)
                return;

            _newRoomName = value;

            OnPropertyChanged();
            _fixRoomCommand.RaiseCanExecuteChanged();
        }
    }

    public string NewRoomNumber
    {
        get => _newRoomNumber;
        set
        {
            if (_newRoomNumber == value)
                return;

            _newRoomNumber = value;

            OnPropertyChanged();
            _fixRoomCommand.RaiseCanExecuteChanged();
        }
    }

    public ICommand FixRoomCommand => _fixRoomCommand;
    
    public ModelIssue? SelectedIssue
    {
        get => _selectedIssue;
        set
        {
            if (ReferenceEquals(_selectedIssue, value))
                return;

            _selectedIssue = value;

            OnPropertyChanged();
            NewRoomName = string.Empty;
            NewRoomNumber = string.Empty;

            _showElementCommand.RaiseCanExecuteChanged();
            _fixRoomCommand.RaiseCanExecuteChanged();
        }
    }

    public ICommand ShowElementCommand => _showElementCommand;
    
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
        Action requestRefresh,
        Action<string, long> requestShowElement,
        Action<string, long, string?, string?> requestFixRoom)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentTitle);
        ArgumentNullException.ThrowIfNull(issues);
        ArgumentNullException.ThrowIfNull(requestRefresh);
        ArgumentNullException.ThrowIfNull(requestShowElement);
        ArgumentNullException.ThrowIfNull(requestFixRoom);
        
        _documentTitle = documentTitle;
        _roomCount = roomCount;

        Issues = new ObservableCollection<ModelIssue>(issues);

        RefreshCommand = new DelegateCommand(requestRefresh);
        _showElementCommand = new DelegateCommand(
            execute: () => requestShowElement(
                DocumentTitle,
                SelectedIssue!.ElementId),
            canExecute: () => SelectedIssue is not null);
        
        _fixRoomCommand = new DelegateCommand(
            execute: () => requestFixRoom(
                DocumentTitle,
                SelectedIssue!.ElementId,
                NewRoomName,
                NewRoomNumber),
            canExecute: CanFixRoom);
    }

    public void Update(ModelInspectionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        SelectedIssue = null;
        DocumentTitle = result.DocumentTitle;
        RoomCount = result.RoomCount;

        Issues.Clear();

        foreach (var issue in result.Issues)
        {
            Issues.Add(issue);
        }

        OnPropertyChanged(nameof(IssueCount));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    private bool CanFixRoom()
    {
        return SelectedIssue is not null &&
               (!string.IsNullOrWhiteSpace(NewRoomName) ||
                !string.IsNullOrWhiteSpace(NewRoomNumber));
    }
}