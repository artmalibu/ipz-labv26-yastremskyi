using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using lab4_26.Entity;
using lab4_26.Pages;
using lab4_26.Request;

namespace lab4_26;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public ObservableCollection<Sensor> Sensors { get; set; }
    public Alarm Alarm { get; set; }

    public MainWindow()
    {
        InitializeComponent();

        Sensors = new ObservableCollection<Sensor>();
        Alarm = new Alarm("");

        GetSensorsFromServer();
        GetInfoFromServer();

        DataContext = this;
    }


    public async void GetInfoFromServer()
    {
        Alarm.AlarmDescription = await GetAlarm.GetAlarmAsync();
    }

    public async void GetSensorsFromServer()
    {
        Sensors.Clear();
        var (successful, sensors) = await GetSensors.GetSensorsAsync();
        if (successful)
        {
            foreach (var sensor in sensors)
            {
                Sensors.Add(sensor);
            }
        }
    }

    private void GetInfoClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var info = new ViewInfo(sensor);
            info.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while retrieving sensor information: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UpdateInfoClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var info = new UpdateInfo(sensor);
            info.Show();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while updating sensor information: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SensorInfoClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var info = new SensorInfo(sensor);
            info.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while opening sensor info: {ex.Message}", "Error", MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void WorkingCheckClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var working = await IsSensorWorking.IsSensorWorkingAsync(sensor);
            if (working)
            {
                MessageBox.Show("Working");
            }
            else
            {
                MessageBox.Show("Not Working");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while checking the sensor status: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void DeleteClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var successful = await DeleteSensor.CreateSensorAsync(sensor);
            if (successful)
            {
                var menu = new MainWindow();
                menu.Show();
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while deleting the sensor: {ex.Message}", "Error", MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void UpdateStatusClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var sensor = ((MenuItem)sender).DataContext as Sensor;
            if (sensor == null) return;
            var updateWindow = new UpdateSensorInfo(sensor);
            updateWindow.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while updating the sensor status: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Close(object sender, RoutedEventArgs e)
    {
        try
        {
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while closing the window: {ex.Message}", "Error", MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void CreateSensorClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var creator = new CreateSensor();
            creator.Show();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while creating a new sensor: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}