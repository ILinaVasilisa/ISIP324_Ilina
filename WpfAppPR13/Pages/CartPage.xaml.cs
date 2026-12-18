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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            IcCart.ItemsSource = CartService.Items.ToList();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            var total = CartService.Items.Sum(kv => kv.Key.Price * kv.Value);
            TbTotal.Text = $"Итого: {total:0.00} ₽";
        }

        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as Products;
            if (product != null && CartService.Items.ContainsKey(product))
            {
                CartService.Items[product]++;
                LoadCart();
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as Products;
            if (product != null && CartService.Items.ContainsKey(product))
            {
                CartService.Items[product]--;
                if (CartService.Items[product] <= 0)
                    CartService.Items.Remove(product);
                LoadCart();
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as Products;
            if (product != null)
            {
                CartService.RemoveItem(product);
                LoadCart();
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (CartService.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            var checkoutWindow = new CheckoutWindow();
            checkoutWindow.ShowDialog();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
