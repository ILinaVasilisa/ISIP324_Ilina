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
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();
            BtnShowAppointments_Click(null, null);
        }

        private void BtnShowAppointments_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Записи",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var appointments = Core.Context.Appointments.OrderBy(a => a.AppointmentDateTime).ToList();

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 400 };
            lb.ItemsSource = appointments.Select(a => new
            {
                a.Id,
                Date = a.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm"),
                Client = Core.Context.Users.Find(a.ClientId)?.FullName ?? "Неизвестно",
                Master = Core.Context.Users.Find(a.MasterId)?.FullName ?? "Неизвестно",
                Service = Core.Context.Services.Find(a.ServiceId)?.Name ?? "Неизвестно",
                Status = a.Status == 0 ? "Новая" : a.Status == 1 ? "Забронирована" : "Выполнена"
            }).ToList();

            panel.Children.Add(lb);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void BtnShowOrders_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Заказы",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var orders = Core.Context.Orders.ToList();

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 400 };
            lb.ItemsSource = orders.Select(o => new
            {
                o.Id,
                Date = o.OrderDate.ToString("dd.MM.yyyy"),
                Client = Core.Context.Users.Find(o.ClientId)?.FullName ?? "Неизвестно",
                Delivery = o.DeliveryDate.ToString("dd.MM.yyyy"),
                Status = o.Status == 0 ? "Новый" : "Выдан"
            }).ToList();

            panel.Children.Add(lb);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void BtnShowProducts_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Товары",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 400 };
            lb.ItemsSource = Core.Context.Products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.Discount,
                Frozen = p.IsFrozen ? "Заморожен" : "Активен"
            }).ToList();

            panel.Children.Add(lb);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void BtnShowManufacturers_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Производители",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 350 };
            lb.ItemsSource = Core.Context.Manufacturers.ToList();

            var tb = new TextBox { Height = 35, Margin = new Thickness(0, 10, 0, 5) };
            panel.Children.Add(tb);

            var btn = new Button
            {
                Content = "Добавить",
                Height = 35,
                Background = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                Foreground = Brushes.White
            };
            btn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(tb.Text)) return;
                Core.Context.Manufacturers.Add(new Manufacturers { Name = tb.Text });
                Core.Context.SaveChanges();
                lb.ItemsSource = Core.Context.Manufacturers.ToList();
                tb.Text = "";
            };
            panel.Children.Add(btn);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void BtnShowProductTypes_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Типы товаров",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 350 };
            lb.ItemsSource = Core.Context.ProductTypes.ToList();

            var tb = new TextBox { Height = 35, Margin = new Thickness(0, 10, 0, 5) };
            panel.Children.Add(tb);

            var btn = new Button
            {
                Content = "Добавить",
                Height = 35,
                Background = new SolidColorBrush(Color.FromRgb(233, 69, 96)),
                Foreground = Brushes.White
            };
            btn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(tb.Text)) return;
                Core.Context.ProductTypes.Add(new ProductTypes { Name = tb.Text });
                Core.Context.SaveChanges();
                lb.ItemsSource = Core.Context.ProductTypes.ToList();
                tb.Text = "";
            };
            panel.Children.Add(btn);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void BtnShowServices_Click(object sender, RoutedEventArgs e)
        {
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = "Услуги",
                FontSize = 24,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var services = Core.Context.Services.ToList();

            var lb = new ListBox { Background = new SolidColorBrush(Color.FromRgb(22, 33, 62)), Height = 400 };
            lb.ItemsSource = services.Select(s => new
            {
                s.Id,
                s.Name,
                Type = Core.Context.ServiceTypes.Find(s.ServiceTypeId)?.Name ?? "Неизвестно",
                s.Price,
                s.DurationMinutes
            }).ToList();

            panel.Children.Add(lb);
            AddBackButton(panel);
            CcContent.Content = panel;
        }

        private void AddBackButton(StackPanel panel)
        {
            var btn = new Button { Content = "← Назад", Height = 35, Margin = new Thickness(0, 10, 0, 0) };
            btn.Click += (s, ev) => NavigationService?.GoBack();
            panel.Children.Add(btn);
        }
    }
}