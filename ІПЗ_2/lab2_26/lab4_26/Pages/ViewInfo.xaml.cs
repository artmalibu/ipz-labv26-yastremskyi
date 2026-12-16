using System.Windows;
using lab4_26.Entity;

namespace lab4_26.Pages
{
    public partial class ViewInfo : Window
    {
        public ViewInfo(Sensor sensor)
        {
            InitializeComponent();
            DataContext = sensor;
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while closing the window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}