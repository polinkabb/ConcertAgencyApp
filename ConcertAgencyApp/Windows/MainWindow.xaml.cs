using System.Windows;
namespace ConcertAgencyApp
{
    public partial class MainWindow : Window
    {
        private string _userRole;
        public MainWindow(string role)
        {
            InitializeComponent();
            _userRole = role ?? "Администратор";
            WelcomeText.Text = $"Добро пожаловать, {_userRole}!";
            this.Closed += (s, e) => Application.Current.Shutdown();
        }
        private void Tile_References_Click(object sender, RoutedEventArgs e)
        {
            ReferencesWindow referencesWindow = new ReferencesWindow();
            referencesWindow.Show();
        }
        private void Tile_Sales_Click(object sender, RoutedEventArgs e)
        {
            SalesWindow salesWindow = new SalesWindow();
            salesWindow.Show();
        }
        private void Tile_Reports_Click(object sender, RoutedEventArgs e)
        {
            ReportsWindow reportsWindow = new ReportsWindow();
            reportsWindow.Show();
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из системы?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}