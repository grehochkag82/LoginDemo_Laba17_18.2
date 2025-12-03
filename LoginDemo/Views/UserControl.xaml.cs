using System.Windows;
using System.Windows.Controls;

namespace LoginDemo.Views
{
    public partial class UsersControl : UserControl
    {
        private MainWindow mainWindow;

        public UsersControl(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.SwitchToLogin();
        }
    }
}