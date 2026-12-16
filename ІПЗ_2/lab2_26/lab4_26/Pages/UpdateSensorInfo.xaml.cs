using System.Windows;
using lab4_26.Entity;
using lab4_26.Request;

namespace lab4_26.Pages
{
    public partial class UpdateSensorInfo : Window
    {
        private readonly SensorService _sensorService;
        private readonly Sensor _sensor;
        public UpdateSensorInfoViewModel ViewModel { get; }

        public UpdateSensorInfo(Sensor sensor)
        {
            InitializeComponent();
            _sensorService = new SensorService();
            _sensor = sensor;
            ViewModel = new UpdateSensorInfoViewModel();
            DataContext = ViewModel;
        }

        private async void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ViewModel.NewStatus))
                {
                    MessageBox.Show("Please enter a status.");
                    return;
                }

                if (!int.TryParse(ViewModel.NewStatus, out int newStatus))
                {
                    MessageBox.Show("Please enter a valid numeric status.");
                    return;
                }

                if (!bool.TryParse(ViewModel.IsOperational, out bool isOperational))
                {
                    MessageBox.Show("Please enter a valid operational status (true or false).");
                    return;
                }

                if (await UpdateSensor.UpdateSensorAsync(_sensor, newStatus, isOperational))
                {
                    ViewModel.ResultMessage = $"Status for sensor '{_sensor.Name}' updated to: {newStatus}";
                    ViewModel.NewStatus = string.Empty;
                }
                else
                {
                    ViewModel.ResultMessage = $"Error while updating sensor '{_sensor.Name}' status.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while updating the sensor status: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}