using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR13.Pages
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();

            LbMyAppointments.ItemsSource = Core.Context.Appointments.Where(a => a.ClientId == Core.CurrentUser.Id).OrderByDescending(a => a.AppointmentDateTime).ToList();

            LbMyOrders.ItemsSource = Core.Context.Orders.Where(o => o.ClientId == Core.CurrentUser.Id).OrderByDescending(o => o.OrderDate).ToList();
        }
    }
}