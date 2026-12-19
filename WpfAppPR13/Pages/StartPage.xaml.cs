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

namespace WpfAppPR13.Pages
{
    /// <summary>
    /// Логика взаимодействия для StartPage.xaml
    /// </summary>
    public partial class StartPage : Page
    {
        private ServiceTypes _selectedType;
        private Users _selectedMaster;

        public StartPage()
        {
            InitializeComponent();
            LoadServiceTypes();
            LoadMasters();
        }

        private void LoadServiceTypes()
        {
            CbServiceType.ItemsSource = Core.Context.ServiceTypes.ToList();
            CbServiceType.DisplayMemberPath = "Name";
        }

        private void LoadMasters()
        {
            var masters = Core.Context.Users.Where(u => u.RoleId == 2 && !u.IsFrozen).ToList();
            LbMasters.ItemsSource = masters.Select(m => new
            {
                m.Id,
                m.FullName,
                ServicesList = string.Join(", ",
                    Core.Context.MasterServices.Where(ms => ms.MasterId == m.Id).Select(ms => ms.Services.Name))
            }).ToList();
        }

        private void CbServiceType_Changed(object sender, SelectionChangedEventArgs e)
        {
            _selectedType = CbServiceType.SelectedItem as ServiceTypes;
            LoadMastersByType();
        }

        private void LoadMastersByType()
        {
            if (_selectedType == null) return;

            var masterIds = Core.Context.MasterServices.Where(ms => ms.Services.ServiceTypeId == _selectedType.Id).Select(ms => ms.MasterId).ToList();

            var masters = Core.Context.Users.Where(u => masterIds.Contains(u.Id) && !u.IsFrozen).ToList();

            CbMaster.ItemsSource = masters;
            CbMaster.DisplayMemberPath = "FullName";
        }

        private void CbMaster_Changed(object sender, SelectionChangedEventArgs e)
        {
            _selectedMaster = CbMaster.SelectedItem as Users;
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            if (_selectedMaster == null || _selectedType == null) return;

            var serviceIds = Core.Context.MasterServices.Where(ms => ms.MasterId == _selectedMaster.Id && ms.Services.ServiceTypeId == _selectedType.Id).Select(ms => ms.ServiceId).ToList();

            LbAppointments.ItemsSource = Core.Context.Appointments
                .Where(a => a.MasterId == _selectedMaster.Id
                       && serviceIds.Contains(a.ServiceId)
                       && a.AppointmentDateTime > DateTime.Now
                       && a.Status == 0)
                .OrderBy(a => a.AppointmentDateTime)
                .ToList();
        }

        private void BtnBook_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!");
                return;
            }

            if (Core.CurrentUser.RoleId != 1)
            {
                MessageBox.Show("Записываться на услуги может только клиент. " +
                                "Перейдите в свою панель через кнопку 'Аккаунт'.");
                return;
            }

        var selected = LbAppointments.SelectedItem as Appointments;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }

            var result = MessageBox.Show(
                $"Записаться на {selected.AppointmentDateTime:dd.MM.yyyy HH:mm}?\n" +
                $"Мастер: {Core.Context.Users.Find(selected.MasterId).FullName}\n" +
                $"Услуга: {selected.Services.Name}",
                "Подтверждение", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                selected.ClientId = Core.CurrentUser.Id;
                selected.Status = 1;
                Core.Context.SaveChanges();
                MessageBox.Show("Вы записаны!");
                LoadAppointments();
            }
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            (Application.Current.MainWindow as MainWindow)?.Navigate(new ProductsPage());
        }
    }
}
