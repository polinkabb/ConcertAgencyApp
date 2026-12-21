using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ConcertAgencyApp
{
    public partial class ContractsPage : Page
    {
        public ContractsPage() { InitializeComponent(); LoadContracts(); }

        private void LoadContracts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT c.ID_Contract, c.Number, a.Name AS ArtistName, c.Sign_date, 
                       CASE 
                           WHEN c.Payment_type = N'Фиксированная' THEN CAST(c.Agreed_amount AS VARCHAR) + N' ₽'
                           WHEN c.Payment_type = N'Процент от сборов' THEN CAST(c.Agreed_amount AS VARCHAR) + N'%'
                           ELSE CAST(c.Agreed_amount AS VARCHAR)
                       END AS Agreed_amount_display, c.Payment_type 
                       FROM Contract c JOIN Artist a ON c.ID_Artist = a.ID_Artist ORDER BY c.Sign_date DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ContractsGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e) { if (new ContractEditWindow(null).ShowDialog() == true) LoadContracts(); }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ContractsGrid.SelectedItem is DataRowView row)
            { if (new ContractEditWindow(Convert.ToInt32(row["ID_Contract"])).ShowDialog() == true) LoadContracts(); }
            else MessageBox.Show("Выберите договор", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ContractsGrid.SelectedItem is DataRowView row)
            {
                int id = Convert.ToInt32(row["ID_Contract"]);
                if (MessageBox.Show("Удалить договор?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                        {
                            conn.Open();
                            SqlCommand cmd = new SqlCommand("DELETE FROM Contract WHERE ID_Contract = @id", conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadContracts();
                    }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
            }
            else MessageBox.Show("Выберите договор", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}