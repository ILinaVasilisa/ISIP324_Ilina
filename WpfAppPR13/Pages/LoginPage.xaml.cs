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
using WpfAppPR13;

namespace WpfAppPR13.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage() => InitializeComponent();

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = Core.Context.Users.FirstOrDefault(u =>
                u.Login == TbLogin.Text && u.Password == PbPassword.Password);

            if (user == null) { MessageBox.Show("Неверный логин или пароль!"); return; }
            if (user.IsFrozen) { MessageBox.Show("Аккаунт заморожен!"); return; }

            Core.CurrentUser = user;
            MessageBox.Show($"Добро пожаловать, {user.FullName}!");
            (Application.Current.MainWindow as MainWindow).UpdateAuthUI();
            NavigationService.Navigate(new StartPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) 
        {
            NavigationService.GoBack();
        }
    }
}
