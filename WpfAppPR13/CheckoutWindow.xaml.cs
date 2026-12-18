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
using System.Windows.Shapes;

namespace WpfAppPR13
{
    /// <summary>
    /// Логика взаимодействия для CheckoutWindow.xaml
    /// </summary>
    public partial class CheckoutWindow : Window
    {
        public CheckoutWindow()
        {
            InitializeComponent();
            DpDelivery.SelectedDate = DateTime.Now.AddDays(1);
            DpDelivery.DisplayDateStart = DateTime.Now;
            DpDelivery.DisplayDateEnd = DateTime.Now.AddDays(7);
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (DpDelivery.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату доставки!");
                return;
            }

            var deliveryDate = DpDelivery.SelectedDate.Value.Date;
            if (deliveryDate > DateTime.Now.AddDays(7))
            {
                MessageBox.Show("Доставка не может быть позже 7 дней!");
                return;
            }

            var payment = (CbPayment.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (string.IsNullOrEmpty(payment))
            {
                MessageBox.Show("Выберите способ оплаты!");
                return;
            }

            var order = new Orders
            {
                ClientId = Core.CurrentUser.Id,
                OrderDate = DateTime.Now,
                DeliveryDate = deliveryDate,
                PaymentMethod = payment,
                Status = 0
            };

            Core.Context.Orders.Add(order);
            Core.Context.SaveChanges();

            foreach (var item in CartService.Items)
            {
                Core.Context.OrderItems.Add(new OrderItems
                {
                    OrderId = order.Id,
                    ProductId = item.Key.Id,
                    Quantity = item.Value
                });
            }

            Core.Context.SaveChanges();
            CartService.Clear();

            MessageBox.Show("Заказ оформлен!");
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}