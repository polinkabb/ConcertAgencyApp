using Microsoft.Data.SqlClient;
using System.Windows;
namespace ConcertAgencyApp
{
    public partial class AreaEditWindow : Window
    {
        private int? _areaId;
        public AreaEditWindow(int? areaId)
        {
            InitializeComponent();
            _areaId = areaId;
            Title = areaId.HasValue ? "Редактировать площадку" : "Добавить площадку";

            if (areaId.HasValue) LoadArea(areaId.Value);
        }
        private void LoadArea(int id)
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                string query = "SELECT Name, City, Street, House, Capacity, Rental_cost FROM Area WHERE ID_Area = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    NameTextBox.Text = reader["Name"].ToString();
                    CityTextBox.Text = reader["City"].ToString();
                    StreetTextBox.Text = reader["Street"].ToString();
                    HouseTextBox.Text = reader["House"] is DBNull ? "" : reader["House"].ToString();
                    CapacityTextBox.Text = reader["Capacity"] is DBNull ? "" : reader["Capacity"].ToString();
                    CostTextBox.Text = reader["Rental_cost"].ToString();
                }
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(CityTextBox.Text) || string.IsNullOrWhiteSpace(StreetTextBox.Text) || string.IsNullOrWhiteSpace(CostTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Название, Город, Улица, Стоимость)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    string query;
                    SqlCommand cmd;
                    if (_areaId.HasValue)
                    {
                        query = @"UPDATE Area SET Name=@name, City=@city, Street=@street, House=@house, Capacity=@capacity, Rental_cost=@cost WHERE ID_Area=@id";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", _areaId.Value);
                    }
                    else
                    {
                        query = @"INSERT INTO Area (Name, City, Street, House, Capacity, Rental_cost) VALUES (@name, @city, @street, @house, @capacity, @cost)";
                        cmd = new SqlCommand(query, conn);
                    }
                    cmd.Parameters.AddWithValue("@name", NameTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", CityTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@street", StreetTextBox.Text.Trim());
                    object house = string.IsNullOrWhiteSpace(HouseTextBox.Text) ? DBNull.Value : (object)HouseTextBox.Text.Trim();
                    cmd.Parameters.AddWithValue("@house", house);
                    object capacity = string.IsNullOrWhiteSpace(CapacityTextBox.Text) ? DBNull.Value : (object)int.Parse(CapacityTextBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    cmd.Parameters.AddWithValue("@cost", decimal.Parse(CostTextBox.Text.Trim()));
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