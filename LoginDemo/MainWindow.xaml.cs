using LoginDemo.Views;
using System.Windows;
using System.Windows.Controls;

namespace LoginDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
           
            MainContent.Content = new LoginControl(this);
        }

        public void SwitchToAdmin()
        {
            MainContent.Content = new AdminControl(this);
        }

        public void SwitchToUser()
        {
            MainContent.Content = new UsersControl(this);
        }

        public void SwitchToLogin()
        {
            MainContent.Content = new LoginControl(this);
        }
    }
}