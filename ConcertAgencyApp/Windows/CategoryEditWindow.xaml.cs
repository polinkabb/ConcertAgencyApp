using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace ConcertAgencyApp
{
    public partial class CategoryEditWindow : Window
    {
        private int? _id;
        public CategoryEditWindow(int? id)
        {
            InitializeComponent(); _id = id; Title = id.HasValue ? "Редактировать категорию" : "Добавить категорию";
            LoadConcerts();
            if (id.HasValue) LoadCategory(id.Value);
        }

        private void LoadConcerts()
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT c.ID_Concert, a.Name + ' — ' + CONVERT(varchar, c.Date, 104) AS Display FROM Concert c LEFT JOIN Artist a ON c.ID_Artist = a.ID_Artist ORDER BY c.Date", conn).Fill(dt);
                ConcertComboBox.ItemsSource = dt.DefaultView; ConcertComboBox.DisplayMemberPath = "Display"; ConcertComboBox.SelectedValuePath = "ID_Concert";
            }
        }

        private void LoadCategory(int id)
        {
            using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID_Concert, Category_name, Price, Total_quantity, Sold_quantity FROM Ticket_category WHERE ID_Category=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    ConcertComboBox.SelectedValue = r["ID_Concert"];
                    NameTextBox.Text = r["Category_name"].ToString();
                    PriceTextBox.Text = r["Price"].ToString();
                    TotalTextBox.Text = r["Total_quantity"].ToString();
                    SoldTextBox.Text = r["Sold_quantity"].ToString();
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ConcertComboBox.SelectedValue == null || string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(PriceTextBox.Text) || string.IsNullOrWhiteSpace(TotalTextBox.Text))
            { MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            try
            {
                using (SqlConnection conn = new SqlConnection(AppContext.ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(_id.HasValue ? "UPDATE Ticket_category SET ID_Concert=@c, Category_name=@n, Price=@p, Total_quantity=@t WHERE ID_Category=@id" : "INSERT INTO Ticket_category (ID_Concert, Category_name, Price, Total_quantity, Sold_quantity) VALUES (@c, @n, @p, @t, 0)", conn);
                    if (_id.HasValue) cmd.Parameters.AddWithValue("@id", _id.Value);
                    cmd.Parameters.AddWithValue("@c", ConcertComboBox.SelectedValue); cmd.Parameters.AddWithValue("@n", NameTextBox.Text); cmd.Parameters.AddWithValue("@p", decimal.Parse(PriceTextBox.Text)); cmd.Parameters.AddWithValue("@t", int.Parse(TotalTextBox.Text));
                    cmd.ExecuteNonQuery();
                }
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; }
    }
}