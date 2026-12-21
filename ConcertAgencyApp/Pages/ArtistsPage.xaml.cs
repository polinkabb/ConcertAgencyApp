using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class ArtistsPage : Page
    {
        public ArtistsPage()
        {
            InitializeComponent();
            LoadArtists();
        }
        private void LoadArtists()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query = @"SELECT ID_Artist, Name, Type_of_artist, Manager_last_name + ' ' + Manager_name + ' ' + ISNULL(Manager_patronymic, '') AS Manager, Contuct_phone_number, Base_fee, Status FROM Artist WHERE IsDeleted IS NULL OR IsDeleted = 0 ORDER BY Name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ArtistsGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ArtistEditWindow editWindow = new ArtistEditWindow(null);
            if (editWindow.ShowDialog() == true) LoadArtists();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ArtistsGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Artist"]);
                ArtistEditWindow editWindow = new ArtistEditWindow(id);
                if (editWindow.ShowDialog() == true) LoadArtists();
            }
            else
                MessageBox.Show("Выберите артиста", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ArtistsGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID_Artist"]);
                var result = MessageBox.Show("Удалить артиста? (Он будет архивирован)", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Artist WHERE ID_Artist = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadArtists();
                        MessageBox.Show("Артист архивирован", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
                MessageBox.Show("Выберите артиста", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}