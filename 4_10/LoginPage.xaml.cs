using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _4_10
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            
            var currentUser = Entities.GetContext().Users.FirstOrDefault(u => u.UserLogin == LoginTB.Text && u.UserPassword == PasswordTB.Text);
            if (currentUser!=null) 
            {
                Manager.MainFrame.Navigate(new ProductPage(currentUser));
            }
            else
            {
                MessageBox.Show("Нет таких пользователей","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void VizitBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ProductPage(null));
        }
    }
}
