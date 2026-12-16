using System.Collections.ObjectModel;
using System.Windows;
using lab4_26.Entity;
using lab4_26.Request;

namespace lab4_26.Pages
{
    public partial class UpdateInfo : Window
    {
        public Sensor _sensor { get; set; }
        public ObservableCollection<string> SensorTypes { get; set; }

        public UpdateInfo(Sensor sensor)
        {
            InitializeComponent();

            _sensor = sensor;
            SensorTypes = new ObservableCollection<string>();

            GetCategoriesFromServer();

            DataContext = this;
        }


        public async void GetCategoriesFromServer()
        {
            SensorTypes.Clear();
            var (successful, sensors) = await GetCategories.GetCategoriesAsync();
            if (successful)
            {
                foreach (var sensor in sensors)
                {
                    SensorTypes.Add(sensor);
                }
            }
        }

        private async void Save(object sender, RoutedEventArgs e)
        {
            // Validation for selected category
            if (string.IsNullOrEmpty(_sensor.Category))
            {
                MessageBox.Show("Please select a sensor category.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation for name field (min 3, max 50 characters)
            if (string.IsNullOrWhiteSpace(_sensor.Name) || _sensor.Name.Length < 3 || _sensor.Name.Length > 50)
            {
                MessageBox.Show("Please enter a valid name between 3 and 50 characters.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation for location field (min 3, max 100 characters)
            if (string.IsNullOrWhiteSpace(_sensor.Place) || _sensor.Place.Length < 3 || _sensor.Place.Length > 100)
            {
                MessageBox.Show("Please enter a valid location between 3 and 100 characters.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var success = await UpdateSensorInfoService.UpdateSensorAsync(_sensor);
                if (success)
                {
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the sensor information: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void Cancel(object sender, RoutedEventArgs e)
        {
            try
            {
                var main = new MainWindow();
                main.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while canceling: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}