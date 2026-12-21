using System.Windows;
namespace ConcertAgencyApp
{
    public partial class ReferencesWindow : Window
    {
        public ReferencesWindow()
        {
            InitializeComponent();
            ContentArea.Content = new ArtistsPage();
            this.Closed += (s, e) => Application.Current.Shutdown();
        }
        private void Menu_Artists_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new ArtistsPage();
        private void Menu_Areas_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new AreasPage();
        private void Menu_Concerts_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new ConcertsPage();
        private void Menu_Contracts_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new ContractsPage();
        private void Menu_Categories_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new CategoriesPage();
    }
}