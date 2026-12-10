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
using System.Xml.Linq;

namespace WpfPR11.Pages
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        private BuilderPCpr11Entities Context = new BuilderPCpr11Entities();
        private List<basepart_> _selectedParts = new List<basepart_>();

        public Page1()
        {
            InitializeComponent();
            ManufacturerFilter.ItemsSource = Context.manufacturer_.ToList();
            LoadCatalog();
        }

        private void LoadCatalog()
        {
            var query = Context.basepart_.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                query = query.Where(p => p.name.Contains(SearchBox.Text));

            if (ManufacturerFilter.SelectedItem is manufacturer_ m)
                query = query.Where(p => p.manufacturerid == m.id);

            PartsList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadCatalog();
        private void ManufacturerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadCatalog();

        private void AddPart_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button)?.Tag as basepart_;
            if (part == null) return;

            if (_selectedParts.Any(p => p.parttypeid == part.parttypeid))
            {
                MessageBox.Show($"Деталь типа {part.parttype_.name} уже добавлена!");
                return;
            }

            _selectedParts.Add(part);
            UpdateCart();
        }

        private void RemovePart_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button).Tag as basepart_;
            if (part != null) _selectedParts.Remove(part);
            UpdateCart();
        }

        private void UpdateCart()
        {
            SelectedPartsList.ItemsSource = null;
            SelectedPartsList.ItemsSource = _selectedParts;
            TotalPriceText.Text = $"Итого: {_selectedParts.Sum(p => p.price):N0} ₽";
        }

        private void SaveAssembly_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedParts.Any())
            {
                MessageBox.Show("Добавьте хотя бы одну деталь!");
                return;
            }

            var errors = CompatibilityChecker.Check(_selectedParts);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибки совместимости", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new Page2(_selectedParts));
        }
    }
}
