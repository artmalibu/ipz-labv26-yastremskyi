using System.Windows;
using lab4_26.Entity;
using lab4_26.Request;

namespace lab4_26.Pages
{
    public partial class SensorInfo : Window
    {
        private readonly SensorService _sensorService;

        public SensorInfo(Sensor sensor)
        {
            InitializeComponent();
            _sensorService = new SensorService();
            DisplaySensorInfo(sensor);
        }

        private async void DisplaySensorInfo(Sensor sensor)
        {
            try
            {
                var (success, status, isOperational) = await SensorService.GetStatusAsync(sensor);
                if (success && isOperational)
                {
                    string sensorInfo = _sensorService.GetSensorInfoByType(sensor, status);
                    SensorInfoTextBlock.Text = $"{sensor.Name} in {sensor.Place}: {sensorInfo}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while displaying sensor information: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}