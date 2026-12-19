using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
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
using WpfAppPR13.Pages;

namespace WpfAppPR13
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new StartPage());
            UpdateAuthUI();
        }

        public void Navigate(Page page)
        {
            MainFrame.Navigate(page);
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            CartService.Clear();
            UpdateAuthUI();
            MainFrame.Navigate(new StartPage());
        }

        public void UpdateAuthUI()
        {
            if (Core.CurrentUser != null)
            {
                BtnLogin.Visibility = Visibility.Collapsed;
                BtnAccount.Visibility = Visibility.Visible;
                BtnLogout.Visibility = Visibility.Visible;
                BtnAccount.Content = $"{Core.CurrentUser.FullName}";

                BtnCart.Visibility = Core.CurrentUser.RoleId == 1
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            else
            {
                BtnLogin.Visibility = Visibility.Visible;
                BtnAccount.Visibility = Visibility.Collapsed;
                BtnLogout.Visibility = Visibility.Collapsed;
                BtnCart.Visibility = Visibility.Collapsed; 
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }

        private void BtnAccount_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null) return;

            Page page = null;

            if (Core.CurrentUser.RoleId == 1)
                page = new AccountPage();
            else if (Core.CurrentUser.RoleId == 2)
                page = new MasterPage();
            else if (Core.CurrentUser.RoleId == 3)
                page = new ManagerPage();
            else if (Core.CurrentUser.RoleId == 4)
                page = new AdminPage();

            if (page != null) MainFrame.Navigate(page);
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!");
                return;
            }
            MainFrame.Navigate(new CartPage());
        }
    }
}
