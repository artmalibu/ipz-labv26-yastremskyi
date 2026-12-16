using System.ComponentModel;

namespace lab4_26.Entity;

public class Alarm : INotifyPropertyChanged
{
    private string _alarmDescription;

    public Alarm(string alarmDescription)
    {
        AlarmDescription = alarmDescription;
    }

    public string AlarmDescription
    {
        get => _alarmDescription;
        set
        {
            if (_alarmDescription != value)
            {
                _alarmDescription = value;
                OnPropertyChanged(nameof(AlarmDescription));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}