using System.Collections.ObjectModel;
using System.Windows;
using lab4_26.Entity;
using lab4_26.Request;

namespace lab4_26.Pages
{
    public partial class CreateSensor : Window
    {
        public Sensor NewSensor { get; set; }
        public ObservableCollection<string> SensorTypes { get; set; }

        public CreateSensor()
        {
            InitializeComponent();

            NewSensor = new Sensor("", "", "");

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

        private async void Create(object sender, RoutedEventArgs e)
        {
            // Validation for selected category
            if (string.IsNullOrEmpty(NewSensor.Category))
            {
                MessageBox.Show("Please select a sensor category.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation for name field (min 3, max 50 characters)
            if (string.IsNullOrWhiteSpace(NewSensor.Name) || NewSensor.Name.Length < 3 || NewSensor.Name.Length > 50)
            {
                MessageBox.Show("Please enter a valid name between 3 and 50 characters.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation for location field (min 3, max 100 characters)
            if (string.IsNullOrWhiteSpace(NewSensor.Place) || NewSensor.Place.Length < 3 || NewSensor.Place.Length > 100)
            {
                MessageBox.Show("Please enter a valid location between 3 and 100 characters.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var successful = await CreateSensorRequest.CreateSensorAsync(NewSensor);
                if (successful)
                {
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while creating the sensor: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                MessageBox.Show($"An error occurred while canceling: {ex.Message}", "Error", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}