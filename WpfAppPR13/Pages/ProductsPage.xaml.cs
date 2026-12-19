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
using WpfAppPR13.Pages;

namespace WpfAppPR13.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private bool _sortDescending = true;

        public ProductsPage()
        {
            InitializeComponent();
            LoadFilters();
            LoadProducts();
        }

        private void LoadFilters()
        {
            CbProductType.Items.Clear();
            CbProductType.Items.Add(new ComboBoxItem { Content = "Все" });
            foreach (var pt in Core.Context.ProductTypes.ToList())
                CbProductType.Items.Add(new ComboBoxItem { Content = pt.Name });
            CbProductType.SelectedIndex = 0;

            CbManufacturer.Items.Clear();
            CbManufacturer.Items.Add(new ComboBoxItem { Content = "Все" });
            foreach (var m in Core.Context.Manufacturers.ToList())
                CbManufacturer.Items.Add(new ComboBoxItem { Content = m.Name });
            CbManufacturer.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            var query = Core.Context.Products.Where(p => !p.IsFrozen).AsQueryable();

            if (!string.IsNullOrEmpty(TbSearch.Text))
                query = query.Where(p => p.Name.Contains(TbSearch.Text));

            var selType = CbProductType.SelectedItem as ComboBoxItem;
            if (selType != null && selType.Content?.ToString() != "Все")
            {
                var type = Core.Context.ProductTypes.FirstOrDefault(pt => pt.Name == selType.Content.ToString());
                if (type != null) query = query.Where(p => p.ProductTypeId == type.Id);
            }

            var selManuf = CbManufacturer.SelectedItem as ComboBoxItem;
            if (selManuf != null && selManuf.Content?.ToString() != "Все")
            {
                var manuf = Core.Context.Manufacturers.FirstOrDefault(m => m.Name == selManuf.Content.ToString());
                if (manuf != null) query = query.Where(p => p.ManufacturerId == manuf.Id);
            }

            var products = query.ToList();

            IcProducts.ItemsSource = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                FinalPrice = p.Price * (1 - p.Discount / 100),
                p.Discount,
                p.Rating,
                p.ManufacturerId,
                p.ProductTypeId,
                CardColor = p.Discount > 15 ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(139, 0, 139)) : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 52, 96))
            }).ToList();
        }
        private void TbSearch_Changed(object sender, TextChangedEventArgs e) => LoadProducts();
        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => LoadProducts();

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            var products = IcProducts.ItemsSource.Cast<Products>().ToList();
            IcProducts.ItemsSource = _sortDescending ? products.OrderByDescending(p => p.Rating).ToList() : products.OrderBy(p => p.Rating).ToList();
            _sortDescending = !_sortDescending;
        }

        private void Product_Click(object sender, MouseButtonEventArgs e)
        {
            var product = (sender as Border)?.Tag as Products;
            if (product != null)
                new ProductDetailWindow(product).Show();
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!");
                return;
            }

            var product = (sender as Button)?.Tag as Products;
            if (product == null) return;

            CartService.AddItem(product, 1);
            MessageBox.Show($"Добавлено: {product.Name}");
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}