using Microsoft.Data.SqlClient;
using System.Windows;
namespace ConcertAgencyApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (login.Contains(';') || login.Contains('\'') || login.Contains('"') || password.Contains(';') || password.Contains('\'') || password.Contains('"'))
            {
                MessageBox.Show("Логин и пароль не должны содержать специальные символы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string connStr = $"Server=DESKTOP-0JBNMAL;Database=ConcertAgency;" + $"User Id={login};Password={password};" + $"TrustServerCertificate=True;";
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string? role = GetRoleByLogin(login);
                    if (role == null)
                    {
                        MessageBox.Show("Логин не соответствует ни одной роли", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    AppContext.ConnectionString = connStr;
                    AppContext.CurrentUserRole = role;
                    DialogResult = true;
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string? GetRoleByLogin(string login)
        {
            switch (login.ToLower())
            {
                case "login_admin": return "Администратор";
                case "login_organizer": return "Организатор";
                case "login_cashier": return "Кассир";
                case "login_analyst": return "Аналитик";
                default: return null;
            }
        }
    }
}