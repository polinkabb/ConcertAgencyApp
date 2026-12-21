using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class SalesByPeriodPage : Page
    {
        public SalesByPeriodPage()
        {
            InitializeComponent();
        }
        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!DateTime.TryParse(DateFromTextBox.Text, out DateTime dateFrom) || !DateTime.TryParse(DateToTextBox.Text, out DateTime dateTo))
            {
                MessageBox.Show("Введите корректные даты в формате ДД.ММ.ГГГГ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT Дата, Количество_чеков, Сумма FROM vw_SalesByPeriod WHERE Дата >= @from AND Дата < @to ORDER BY Дата DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@from", dateFrom);
                    cmd.Parameters.AddWithValue("@to", dateTo.AddDays(1));
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ReportGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}