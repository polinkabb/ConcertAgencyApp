using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
namespace ConcertAgencyApp
{
    public partial class ConcertEditWindow : Window
    {
        private int? _concertId;
        public ConcertEditWindow(int? concertId)
        {
            InitializeComponent();
            _concertId = concertId;
            Title = concertId.HasValue ? "Редактировать концерт" : "Добавить концерт";
            StatusComboBox.SelectedIndex = 0;
            LoadArtists();
            LoadAreas();
            if (concertId.HasValue) LoadConcert(concertId.Value);
        }
        private void LoadArtists()
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT ID_Artist, Name + ' (' + Type_of_artist + ')' AS Display FROM Artist WHERE IsDeleted IS NULL OR IsDeleted = 0 ORDER BY Name",conn).Fill(dt);
                ArtistComboBox.ItemsSource = dt.DefaultView;
                ArtistComboBox.DisplayMemberPath = "Display";
                ArtistComboBox.SelectedValuePath = "ID_Artist";
            }
        }
        private void LoadAreas()
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT ID_Area, Name + ' (' + City + ')' AS Display FROM Area ORDER BY Name",conn).Fill(dt);
                AreaComboBox.ItemsSource = dt.DefaultView;
                AreaComboBox.DisplayMemberPath = "Display";
                AreaComboBox.SelectedValuePath = "ID_Area";
            }
        }
        private void LoadContractsByArtist(int artistId)
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("SELECT ID_Contract, Number + ' от ' + CONVERT(varchar, Sign_date, 104) AS Display FROM Contract WHERE ID_Artist = @a ORDER BY Sign_date DESC", conn);
                cmd.Parameters.AddWithValue("@a", artistId);
                new SqlDataAdapter(cmd).Fill(dt);
                ContractComboBox.ItemsSource = dt.DefaultView;
                ContractComboBox.DisplayMemberPath = "Display";
                ContractComboBox.SelectedValuePath = "ID_Contract";
            }
        }
        private void ArtistComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ArtistComboBox.SelectedValue != null)
                LoadContractsByArtist(Convert.ToInt32(ArtistComboBox.SelectedValue));
            else
                ContractComboBox.ItemsSource = null;
        }
        private void LoadConcert(int id)
        {
            int artistId = 0, areaId = 0, contractId = 0;
            string status = "";
            DateTime date = DateTime.Now;
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Date, ID_Artist, ID_Area, ID_Contract, Status FROM Concert WHERE ID_Concert = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    date = r.GetDateTime(0);
                    artistId = r.GetInt32(1);
                    areaId = r.GetInt32(2);
                    contractId = r.GetInt32(3);
                    status = r.GetString(4);
                }
            }
            DateTextBox.Text = date.ToString("dd.MM.yyyy");
            TimeTextBox.Text = date.ToString("HH:mm");
            AreaComboBox.SelectedValue = areaId;
            StatusComboBox.Text = status;
            ArtistComboBox.SelectedValue = artistId;
            if (contractId != 0)
                ContractComboBox.SelectedValue = contractId;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DateTextBox.Text) || string.IsNullOrWhiteSpace(TimeTextBox.Text))
            {
                MessageBox.Show("Заполните дату и время", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (ArtistComboBox.SelectedValue == null || AreaComboBox.SelectedValue == null || ContractComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите артиста, договор и площадку", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                DateTime date = DateTime.ParseExact(DateTextBox.Text, "dd.MM.yyyy", null) + TimeSpan.Parse(TimeTextBox.Text);
                int artistId = Convert.ToInt32(ArtistComboBox.SelectedValue);
                int areaId = Convert.ToInt32(AreaComboBox.SelectedValue);
                int contractId = Convert.ToInt32(ContractComboBox.SelectedValue);
                string status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "планируется";
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query;
                    SqlCommand cmd;
                    if (_concertId.HasValue)
                    {
                        query = "UPDATE Concert SET Date=@date, ID_Artist=@artist, ID_Area=@area, ID_Contract=@contract, Status=@status WHERE ID_Concert=@id";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", _concertId.Value);
                    }
                    else
                    {
                        query = "INSERT INTO Concert (Date, ID_Artist, ID_Area, ID_Contract, Status) VALUES (@date, @artist, @area, @contract, @status)";
                        cmd = new SqlCommand(query, conn);
                    }
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@artist", artistId);
                    cmd.Parameters.AddWithValue("@area", areaId);
                    cmd.Parameters.AddWithValue("@contract", contractId);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.ExecuteNonQuery();
                }
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}