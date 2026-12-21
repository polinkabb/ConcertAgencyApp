using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class CategoriesPage : Page
    {
        public CategoriesPage() { InitializeComponent(); LoadCategories(); }
        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT tc.ID_Category, a.Name + ' — ' + CONVERT(varchar, c.Date, 104) AS ConcertInfo, tc.Category_name, tc.Price, tc.Total_quantity, tc.Sold_quantity, (tc.Total_quantity - tc.Sold_quantity) AS Available
                                     FROM Ticket_category tc JOIN Concert c ON tc.ID_Concert = c.ID_Concert LEFT JOIN Artist a ON c.ID_Artist = a.ID_Artist ORDER BY c.Date DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    CategoriesGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void Add_Click(object sender, RoutedEventArgs e) { if (new CategoryEditWindow(null).ShowDialog() == true) LoadCategories(); }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is DataRowView row)
            { if (new CategoryEditWindow(Convert.ToInt32(row["ID_Category"])).ShowDialog() == true) LoadCategories(); }
            else MessageBox.Show("Выберите категорию", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is DataRowView row)
            {
                int id = Convert.ToInt32(row["ID_Category"]);
                if (MessageBox.Show("Удалить категорию?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                        {
                            conn.Open();
                            SqlCommand cmd = new SqlCommand("DELETE FROM Ticket_category WHERE ID_Category = @id", conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadCategories();
                    }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
            }
            else MessageBox.Show("Выберите категорию", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}