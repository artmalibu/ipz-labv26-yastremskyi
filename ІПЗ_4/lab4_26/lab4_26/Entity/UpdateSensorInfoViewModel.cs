using System.ComponentModel;

namespace lab4_26.Entity;

public class UpdateSensorInfoViewModel : INotifyPropertyChanged
{
    private string _newStatus;
    private string _isOperational;
    private string _resultMessage;

    public string NewStatus
    {
        get => _newStatus;
        set
        {
            _newStatus = value;
            OnPropertyChanged(nameof(NewStatus));
        }
    }

    public string ResultMessage
    {
        get => _resultMessage;
        set
        {
            _resultMessage = value;
            OnPropertyChanged(nameof(ResultMessage));
        }
    }
    
    public string IsOperational
    {
        get => _isOperational;
        set
        {
            _isOperational = value;
            OnPropertyChanged(nameof(IsOperational));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}