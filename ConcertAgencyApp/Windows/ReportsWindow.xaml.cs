using System.Windows;
namespace ConcertAgencyApp
{
    public partial class ReportsWindow : Window
    {
        public ReportsWindow()
        {
            InitializeComponent();
            ContentArea.Content = new SalesByPeriodPage();
            this.Closed += (s, e) => Application.Current.Shutdown();
        }
        private void Report_Sales_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new SalesByPeriodPage();
        private void Report_Revenue_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new RevenueByConcertPage();
        private void Report_Occupancy_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new VenueOccupancyPage();
        private void Report_Artists_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new ArtistEfficiencyPage();
        private void Report_Channels_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new SalesChannelsPage();
    }
}