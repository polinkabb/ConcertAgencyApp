using System.Windows;
namespace ConcertAgencyApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            LoginWindow login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                try
                {
                    string role = AppContext.CurrentUserRole ?? "Администратор";
                    Window mainWindow;
                    switch (role)
                    {
                        case "Администратор":
                            mainWindow = new MainWindow(role);
                            break;
                        case "Организатор":
                            mainWindow = new ReferencesWindow();
                            break;
                        case "Кассир":
                            mainWindow = new SalesWindow();
                            break;
                        case "Аналитик":
                            mainWindow = new ReportsWindow();
                            break;
                        default:
                            mainWindow = new MainWindow(role);
                            break;
                    }
                    mainWindow.Show();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка запуска: {ex.Message}", "Критическая ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    Shutdown();
                }
            }
            else
            {
                Shutdown();
            }
        }
    }
}