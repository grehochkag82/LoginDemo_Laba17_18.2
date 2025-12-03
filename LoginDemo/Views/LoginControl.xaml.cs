using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;

namespace LoginDemo.Views
{
    public partial class LoginControl : UserControl
    {
        private string dbPath = @"Data Source=C:\SOFT\autodemo.db";
        private MainWindow mainWindow;

        public LoginControl(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = InputLogin.Text;
            string password = InputPassword.Password;

            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                InfoText.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                using var connection = new SqliteConnection(dbPath);
                connection.Open();

                // Параметризованный запрос для защиты от SQL-инъекций
                using var command = new SqliteCommand(
                    "SELECT Login, Role FROM Users WHERE Login = $login AND Password = $password",
                    connection);

                command.Parameters.AddWithValue("$login", login);
                command.Parameters.AddWithValue("$password", password);

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string userName = reader["Login"].ToString();
                    string role = reader["Role"].ToString();

                    // Переход в единое главное окно
                    mainWindow.SwitchToMainPanel(userName, role);
                }
                else
                {
                    InfoText.Text = "Неверный логин или пароль";
                }
            }
            catch (SqliteException ex)
            {
                InfoText.Text = $"Ошибка базы данных: {ex.Message}";
            }
        }
    }
}