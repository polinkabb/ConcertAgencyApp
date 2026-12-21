using Microsoft.Data.SqlClient;
using System.Windows;
namespace ConcertAgencyApp
{
    public partial class ArtistEditWindow : Window
    {
        private int? _artistId;
        public ArtistEditWindow(int? artistId)
        {
            InitializeComponent();
            _artistId = artistId;
            Title = artistId.HasValue ? "Редактировать артиста" : "Добавить артиста";
            TypeComboBox.SelectedIndex = 0;
            StatusComboBox.SelectedIndex = 0;
            if (artistId.HasValue) LoadArtist(artistId.Value);
        }
        private void LoadArtist(int id)
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                string query = @"SELECT Name, Type_of_artist, Manager_last_name, Manager_name, Manager_patronymic, Contuct_phone_number, Base_fee, Status FROM Artist WHERE ID_Artist = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    NameTextBox.Text = reader["Name"].ToString();
                    TypeComboBox.Text = reader["Type_of_artist"].ToString();
                    ManagerLastNameTextBox.Text = reader["Manager_last_name"].ToString();
                    ManagerNameTextBox.Text = reader["Manager_name"].ToString();
                    ManagerPatronymicTextBox.Text = reader["Manager_patronymic"] is DBNull ? "" : reader["Manager_patronymic"].ToString();
                    PhoneTextBox.Text = reader["Contuct_phone_number"].ToString();
                    BaseFeeTextBox.Text = reader["Base_fee"] is DBNull ? "" : reader["Base_fee"].ToString();
                    StatusComboBox.Text = reader["Status"].ToString();
                }
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(ManagerLastNameTextBox.Text) || string.IsNullOrWhiteSpace(ManagerNameTextBox.Text) || string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Имя, Фамилия и Имя менеджера, Телефон)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query;
                    SqlCommand cmd;
                    if (_artistId.HasValue)
                    {
                        query = @"UPDATE Artist SET Name=@name, Type_of_artist=@type, Manager_last_name=@mLast, Manager_name=@mFirst, Manager_patronymic=@mPatr, Contuct_phone_number=@phone, Base_fee=@fee, Status=@status WHERE ID_Artist=@id";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", _artistId.Value);
                    }
                    else
                    {
                        query = @"INSERT INTO Artist (Name, Type_of_artist, Manager_last_name, Manager_name, Manager_patronymic, Contuct_phone_number, Base_fee, Status) VALUES (@name, @type, @mLast, @mFirst, @mPatr, @phone, @fee, @status)";
                        cmd = new SqlCommand(query, conn);
                    }
                    cmd.Parameters.AddWithValue("@name", NameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@type", TypeComboBox.Text);
                    cmd.Parameters.AddWithValue("@mLast", ManagerLastNameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@mFirst", ManagerNameTextBox.Text.Trim());
                    object patronymic = string.IsNullOrWhiteSpace(ManagerPatronymicTextBox.Text) ? DBNull.Value : (object)ManagerPatronymicTextBox.Text.Trim();
                    cmd.Parameters.AddWithValue("@mPatr", patronymic);
                    cmd.Parameters.AddWithValue("@phone", PhoneTextBox.Text.Trim());
                    object fee = string.IsNullOrWhiteSpace(BaseFeeTextBox.Text) ? DBNull.Value : (object)decimal.Parse(BaseFeeTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@fee", fee);
                    cmd.Parameters.AddWithValue("@status", StatusComboBox.Text);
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