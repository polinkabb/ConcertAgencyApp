using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class AreasPage : Page
    {
        public AreasPage()
        {
            InitializeComponent();
            LoadAreas();
        }
        private void LoadAreas()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT ID_Area, Name, City + ', ' + Street + ', ' + ISNULL(House, '') AS Address, Capacity, Rental_cost FROM Area ORDER BY Name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    AreasGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AreaEditWindow editWindow = new AreaEditWindow(null);
            if (editWindow.ShowDialog() == true) LoadAreas();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (AreasGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Area"]);
                AreaEditWindow editWindow = new AreaEditWindow(id);
                if (editWindow.ShowDialog() == true) LoadAreas();
            }
            else
            {
                MessageBox.Show("Выберите площадку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (AreasGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Area"]);
                var result = MessageBox.Show("Удалить площадку?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Area WHERE ID_Area = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadAreas();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите площадку", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}