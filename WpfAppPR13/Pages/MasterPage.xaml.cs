using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR13.Pages
{
    public partial class MasterPage : Page
    {
        public MasterPage()
        {
            InitializeComponent();
            LbAppointments.ItemsSource = Core.Context.Appointments.Where(a => a.MasterId == Core.CurrentUser.Id && a.Status == 1).OrderBy(a => a.AppointmentDateTime).ToList();
            LbMyServices.ItemsSource = Core.Context.MasterServices.Where(ms => ms.MasterId == Core.CurrentUser.Id).ToList();
            CbAllServices.ItemsSource = Core.Context.Services.ToList();
            CbAllServices.DisplayMemberPath = "Name";
            LoadMyServices();
        }

        private void LbAppointments_SelectionChanged(object s, SelectionChangedEventArgs e)
        {
            var a = LbAppointments.SelectedItem as Appointments;
            if (a == null) return;
            var cl = Core.Context.Users.Find(a.ClientId);
            var sv = Core.Context.Services.Find(a.ServiceId);
            if (MessageBox.Show($"Клиент: {cl.FullName}\nТел: {cl.Phone}\nУслуга: {sv.Name}", "Завершить?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            { a.Status = 2; Core.Context.SaveChanges(); }
        }

        private void BtnAddService_Click(object sender, RoutedEventArgs e)
        {
            var service = CbAllServices.SelectedItem as Services;
            if (service == null)
            {
                MessageBox.Show("Выберите услугу!");
                return;
            }

            var exists = Core.Context.MasterServices.Any(ms =>
                ms.MasterId == Core.CurrentUser.Id && ms.ServiceId == service.Id);

            if (exists)
            {
                MessageBox.Show("Услуга уже добавлена!");
                return;
            }

            Core.Context.MasterServices.Add(new MasterServices
            {
                MasterId = Core.CurrentUser.Id,
                ServiceId = service.Id
            });

            Core.Context.SaveChanges();
            LoadMyServices();
            MessageBox.Show("Услуга добавлена!");
        }

        private void BtnBack_Click(object s, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void LoadMyServices()
        {
            var myServices = Core.Context.MasterServices
                .Where(ms => ms.MasterId == Core.CurrentUser.Id)
                .ToList();

            LbMyServices.ItemsSource = myServices.Select(ms => new
            {
                ms.ServiceId,
                ServiceName = Core.Context.Services.Find(ms.ServiceId)?.Name ?? "Неизвестно"
            }).ToList();
        }
        private void BtnRemoveService_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            int serviceId = (int)btn.Tag;

            var result = MessageBox.Show("Удалить эту услугу из вашего списка?",
                "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                var masterService = Core.Context.MasterServices
                    .FirstOrDefault(ms => ms.MasterId == Core.CurrentUser.Id && ms.ServiceId == serviceId);

                if (masterService != null)
                {
                    Core.Context.MasterServices.Remove(masterService);
                    Core.Context.SaveChanges();
                    LoadMyServices();
                    MessageBox.Show("Услуга удалена!");
                }
            }
        }
    }
}