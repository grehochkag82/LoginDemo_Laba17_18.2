using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace LoginDemo.Views
{
    public partial class AdminControl : UserControl
    {
        private string dbPath = @"Data Source=C:\SOFT\authdemo.db";
        private MainWindow mainWindow;

        public AdminControl(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using var connection = new SqliteConnection(dbPath);
                connection.Open();

                using var command = new SqliteCommand("SELECT * FROM Users", connection);
                using var reader = command.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);
                UsersGrid.ItemsSource = dt.DefaultView;
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.SwitchToLogin();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            string login = InputLogin.Text;
            string password = InputPassword.Text;
            string role = (InputRole.SelectedItem as ComboBoxItem)?.Content.ToString();

            // Валидация
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Заполните все поля", "Внимание");
                return;
            }

            try
            {
                using var connection = new SqliteConnection(dbPath);
                connection.Open();

                using var command = new SqliteCommand(
                    "INSERT INTO Users (Login, Password, Role) VALUES ($login, $password, $role)",
                    connection);

                command.Parameters.AddWithValue("$login", login);
                command.Parameters.AddWithValue("$password", password);
                command.Parameters.AddWithValue("$role", role);

                command.ExecuteNonQuery();

                // Очистка формы
                InputLogin.Clear();
                InputPassword.Clear();
                InputRole.SelectedIndex = -1;

                // Обновление таблицы
                LoadUsers();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Ошибка добавления пользователя: {ex.Message}", "Ошибка");
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is DataRowView row)
            {
                string login = row["Login"].ToString();
                string password = row["Password"].ToString();
                int id = Convert.ToInt32(row["Id"]);

                // Защита главного администратора
                if (login == "admin" && password == "admin")
                {
                    MessageBox.Show("Главного администратора удалить нельзя!", "Внимание");
                    return;
                }

                // Подтверждение удаления
                if (MessageBox.Show($"Удалить пользователя ID={id}?", "Подтверждение",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;

                try
                {
                    using var connection = new SqliteConnection(dbPath);
                    connection.Open();

                    using var command = new SqliteCommand(
                        "DELETE FROM Users WHERE Id = $id",
                        connection);

                    command.Parameters.AddWithValue("$id", id);
                    command.ExecuteNonQuery();

                    // Обновление таблицы
                    LoadUsers();
                }
                catch (SqliteException ex)
                {
                    MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка");
                }
            }
        }
    }
}