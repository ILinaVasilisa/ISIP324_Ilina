using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR13.Pages
{
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            LoadAppointments();
            LoadOrders();
            LoadProducts();
            LoadManufacturers();
            LoadProductTypes();
            LoadServices();
        }

        private void LoadAppointments()
        {
            var list = Core.Context.Appointments.ToList();
            LbAppointments.ItemsSource = list.Select(a => new
            {
                Date = a.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm"),
                Client = Core.Context.Users.Find(a.ClientId)?.FullName ?? "?",
                Master = Core.Context.Users.Find(a.MasterId)?.FullName ?? "?",
                Service = Core.Context.Services.Find(a.ServiceId)?.Name ?? "?",
                Status = a.Status == 0 ? "Новая" : a.Status == 1 ? "Забронирована" : "Выполнена"
            }).ToList();
        }

        private void LoadOrders()
        {
            var list = Core.Context.Orders.ToList();
            LbOrders.ItemsSource = list.Select(o => new
            {
                Date = o.OrderDate.ToString("dd.MM.yyyy"),
                Client = Core.Context.Users.Find(o.ClientId)?.FullName ?? "?",
                Delivery = o.DeliveryDate.ToString("dd.MM.yyyy"),
                Status = o.Status == 0 ? "Новый" : "Выдан"
            }).ToList();
        }

        private void LoadProducts()
        {
            LbProducts.ItemsSource = Core.Context.Products.Select(p => new
            {
                p.Name,
                p.Price,
                p.Discount,
                Frozen = p.IsFrozen ? "Заморожен" : "Активен"
            }).ToList();
        }

        private void LoadManufacturers()
        {
            LbManufacturers.ItemsSource = Core.Context.Manufacturers.ToList();
        }

        private void LoadProductTypes()
        {
            LbProductTypes.ItemsSource = Core.Context.ProductTypes.ToList();
        }

        private void LoadServices()
        {
            var list = Core.Context.Services.ToList();
            LbServices.ItemsSource = list.Select(s => new
            {
                s.Name,
                TypeName = Core.Context.ServiceTypes.Find(s.ServiceTypeId)?.Name ?? "?",
                s.Price,
                Duration = s.DurationMinutes
            }).ToList();
        }

        private void ShowSection(object sender, RoutedEventArgs e)
        {
            var tag = (sender as Button)?.Tag?.ToString();
            if (tag == null) return;

            SecAppointments.Visibility = tag == "Appointments" ? Visibility.Visible : Visibility.Collapsed;
            SecOrders.Visibility = tag == "Orders" ? Visibility.Visible : Visibility.Collapsed;
            SecProducts.Visibility = tag == "Products" ? Visibility.Visible : Visibility.Collapsed;
            SecManufacturers.Visibility = tag == "Manufacturers" ? Visibility.Visible : Visibility.Collapsed;
            SecProductTypes.Visibility = tag == "ProductTypes" ? Visibility.Visible : Visibility.Collapsed;
            SecServices.Visibility = tag == "Services" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnAddManuf_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbNewManuf.Text)) return;
            Core.Context.Manufacturers.Add(new Manufacturers { Name = TbNewManuf.Text });
            Core.Context.SaveChanges();
            TbNewManuf.Text = "";
            LoadManufacturers();
        }

        private void BtnAddProdType_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbNewProdType.Text)) return;
            Core.Context.ProductTypes.Add(new ProductTypes { Name = TbNewProdType.Text });
            Core.Context.SaveChanges();
            TbNewProdType.Text = "";
            LoadProductTypes();
        }
    }
}