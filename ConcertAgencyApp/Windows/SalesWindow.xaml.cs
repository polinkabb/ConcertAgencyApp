using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class SalesWindow : Window
    {
        public SalesWindow()
        {
            InitializeComponent();
            LoadConcerts();
            LoadHistory();
            ChannelComboBox.SelectedIndex = 0;
            this.Closed += (s, e) => Application.Current.Shutdown();
        }
        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) { CalculateTotal(); }
        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e) { CalculateTotal(); }
        private void ConcertComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ConcertComboBox.SelectedValue != null)
                LoadCategories(Convert.ToInt32(ConcertComboBox.SelectedValue));
            else
                CategoryComboBox.ItemsSource = null;
        }
        private void LoadCategories(int concertId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT ID_Category, Category_name + ' (' + CAST((Total_quantity - Sold_quantity) AS VARCHAR) + ' шт.)' AS Display, Price FROM Ticket_category WHERE ID_Concert = @id AND (Total_quantity - Sold_quantity) > 0";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", concertId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    CategoryComboBox.ItemsSource = dt.DefaultView;
                    CategoryComboBox.DisplayMemberPath = "Display";
                    CategoryComboBox.SelectedValuePath = "ID_Category";
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void LoadConcerts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT ID_Concert, Артист + ' — ' + CONVERT(varchar, Дата_и_время, 104) + ' (' + Площадка + ', ' + Город + ')' AS Display FROM vw_Afisha WHERE Статус IN (N'Билеты в продаже', N'Скоро в продаже') ORDER BY Дата_и_время";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ConcertComboBox.ItemsSource = dt.DefaultView;
                    ConcertComboBox.DisplayMemberPath = "Display";
                    ConcertComboBox.SelectedValuePath = "ID_Concert";
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки концертов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void CalculateTotal()
        {
            if (CategoryComboBox.SelectedValue == null || !int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                TotalAmountText.Text = "0.00 руб.";
                return;
            }
            try
            {
                DataRowView? selectedCategory = CategoryComboBox.SelectedItem as DataRowView;
                if (selectedCategory != null)
                {
                    decimal price = Convert.ToDecimal(selectedCategory["Price"]);
                    decimal total = price * quantity;
                    TotalAmountText.Text = $"{total:N2} руб.";
                }
            }
            catch
            {
                TotalAmountText.Text = "0.00 руб.";
            }
        }
        private void Sell_Click(object sender, RoutedEventArgs e)
        {
            if (ConcertComboBox.SelectedValue == null || CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите концерт и категорию билетов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string channel = (ChannelComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "касса";
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SellTickets", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Category", CategoryComboBox.SelectedValue);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Sales_channel", channel);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int saleId = reader.GetInt32(0);
                        decimal total = reader.GetDecimal(1);
                        int remaining = reader.GetInt32(2);
                        ResultText.Text = $"Успешно! Чек №{saleId}. Сумма: {total:N2} руб. Осталось билетов: {remaining}";
                    }
                }
                QuantityTextBox.Text = "";
                LoadCategories(Convert.ToInt32(ConcertComboBox.SelectedValue));
                LoadHistory();
            }
            catch (SqlException ex)
            {
                ResultText.Text = $"Ошибка: {ex.Message}";
            }
            catch (Exception ex)
            {
                ResultText.Text = $"Ошибка: {ex.Message}";
            }
        }
        private void LoadHistory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT ID_Sale, Sales_date, Total_amount, Sales_channel FROM vw_SalesHistory ORDER BY Sales_date DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    HistoryGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}