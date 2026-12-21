using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ConcertAgencyApp
{
    public partial class ConcertsPage : Page
    {
        public ConcertsPage()
        {
            InitializeComponent();
            LoadConcerts();
        }

        private void LoadConcerts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"
                                    SELECT c.ID_Concert, c.Date, c.Status, a.Name AS ArtistName, ar.Name + ' (' + ar.City + ')' AS AreaName, con.Number AS ContractNumber
                                    FROM Concert c LEFT JOIN Artist a ON c.ID_Artist = a.ID_Artist LEFT JOIN Area ar ON c.ID_Area = ar.ID_Area LEFT JOIN Contract con ON c.ID_Contract = con.ID_Contract
                                    ORDER BY c.Date DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ConcertsGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ConcertEditWindow editWindow = new ConcertEditWindow(null);
            if (editWindow.ShowDialog() == true)
            {
                LoadConcerts();
            }
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ConcertsGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Concert"]);
                ConcertEditWindow editWindow = new ConcertEditWindow(id);
                if (editWindow.ShowDialog() == true)
                    LoadConcerts();
            }
            else
                MessageBox.Show("Выберите концерт для редактирования", "Внимание",MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ConcertsGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Concert"]);
                string status = selectedRow["Status"].ToString();
                if (status == "проведен")
                {
                    MessageBox.Show("Нельзя удалить проведенный концерт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var result = MessageBox.Show("Удалить концерт?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Concert WHERE ID_Concert = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadConcerts();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
                MessageBox.Show("Выберите концерт для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}