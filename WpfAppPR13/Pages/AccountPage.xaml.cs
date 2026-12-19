using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAppPR13.Pages
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();

            var appointments = Core.Context.Appointments
                .Where(a => a.ClientId == Core.CurrentUser.Id && a.Status != 0)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToList();

            LbMyAppointments.ItemsSource = appointments.Select(a => new
            {
                Date = a.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm"),
                Master = Core.Context.Users.Find(a.MasterId)?.FullName ?? "Неизвестно",
                Service = Core.Context.Services.Find(a.ServiceId)?.Name ?? "Неизвестно",
                Price = Core.Context.Services.Find(a.ServiceId)?.Price ?? 0,
                StatusText = a.Status == 1 ? "Ожидает" : "Завершена"
            }).ToList();

            var orders = Core.Context.Orders
                .Where(o => o.ClientId == Core.CurrentUser.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            LbMyOrders.ItemsSource = orders.Select(o => new
            {
                Date = o.OrderDate.ToString("dd.MM.yyyy"),
                Delivery = o.DeliveryDate.ToString("dd.MM.yyyy"),
                Payment = o.PaymentMethod ?? "Не указан",
                StatusText = o.Status == 0 ? "В обработке" : "Выдан"
            }).ToList();
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}