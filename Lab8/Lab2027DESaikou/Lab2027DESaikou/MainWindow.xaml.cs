using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Lab2027DESaikou.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Lab2027DESaikou
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            loginBox.Text = "isivanov";
        }

        private void authButton_Click(object sender, RoutedEventArgs e)
        {
            if (loginBox.Text.IsNullOrEmpty())
            {
                MessageBox.Show("Введите логин", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var db = new Lab8ShopSaikouContext();

            var user = db.Users.Include(u => u.FkRole).FirstOrDefault(u => u.Login == loginBox.Text);
            if (user == null)
            {
                MessageBox.Show("Неверный логин", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var listWindow = new ListWindow(user);
            listWindow.Show();
            this.Close();
        }

        private void guestButton_Click(object sender, RoutedEventArgs e)
        {
            var listWindow = new ListWindow(null);
            listWindow.Show();
            this.Close();
        }
    }
}