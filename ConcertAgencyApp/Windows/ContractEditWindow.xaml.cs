using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ConcertAgencyApp
{
    public partial class ContractEditWindow : Window
    {
        private int? _id;
        public ContractEditWindow(int? id)
        {
            InitializeComponent(); _id = id; Title = id.HasValue ? "Редактировать договор" : "Добавить договор";
            TypeComboBox.SelectedIndex = 0; LoadArtists();
            if (id.HasValue) LoadContract(id.Value);
        }

        private void LoadArtists()
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT ID_Artist, Name FROM Artist ORDER BY Name", conn).Fill(dt);
                ArtistComboBox.ItemsSource = dt.DefaultView; ArtistComboBox.DisplayMemberPath = "Name"; ArtistComboBox.SelectedValuePath = "ID_Artist";
            }
        }

        private void LoadContract(int id)
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Number, Sign_date, ID_Artist, Agreed_amount, Payment_type FROM Contract WHERE ID_Contract=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    NumberTextBox.Text = r["Number"].ToString();
                    DateTextBox.Text = Convert.ToDateTime(r["Sign_date"]).ToString("dd.MM.yyyy");
                    ArtistComboBox.SelectedValue = r["ID_Artist"];
                    AmountTextBox.Text = r["Agreed_amount"].ToString();
                    TypeComboBox.Text = r["Payment_type"].ToString();
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumberTextBox.Text) || string.IsNullOrWhiteSpace(DateTextBox.Text) || ArtistComboBox.SelectedValue == null || string.IsNullOrWhiteSpace(AmountTextBox.Text))
            { MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            DateTime signDate = DateTime.ParseExact(DateTextBox.Text, "dd.MM.yyyy", null);
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(_id.HasValue ? "UPDATE Contract SET Number=@n, Sign_date=@d, ID_Artist=@a, Agreed_amount=@am, Payment_type=@t WHERE ID_Contract=@id" : "INSERT INTO Contract (Number, Sign_date, ID_Artist, Agreed_amount, Payment_type) VALUES (@n, @d, @a, @am, @t)", conn);
                    if (_id.HasValue) cmd.Parameters.AddWithValue("@id", _id.Value);
                    cmd.Parameters.AddWithValue("@n", NumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@d", signDate);
                    cmd.Parameters.AddWithValue("@a", ArtistComboBox.SelectedValue); 
                    cmd.Parameters.AddWithValue("@am", decimal.Parse(AmountTextBox.Text)); 
                    cmd.Parameters.AddWithValue("@t", TypeComboBox.Text);
                    cmd.ExecuteNonQuery();
                }
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }
    }
}