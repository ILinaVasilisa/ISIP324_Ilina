using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfAppPR13.Pages
{
    public partial class ManagerPage : Page
    {
        private Users _selectedClient;
        private int _rescheduleId = 0;
        private int _editingDiscountId = 0;
        private int _editingManufId = 0;
        private int _editingProdTypeId = 0;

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
            LoadMasters();
            LoadServicesForCombo();
            LoadProductTypesForCombo();
            LoadManufacturersForCombo();
            LoadServiceTypesForCombo();
        }

        private void LoadAppointments()
        {
            var list = Core.Context.Appointments.ToList();
            LbAppointments.ItemsSource = list.Select(a => new
            {
                a.Id,
                Date = a.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm"),
                Client = Core.Context.Users.Find(a.ClientId)?.FullName ?? "?",
                Master = Core.Context.Users.Find(a.MasterId)?.FullName ?? "?",
                Service = Core.Context.Services.Find(a.ServiceId)?.Name ?? "?",
                Status = a.Status == 0 ? "Свободна" : a.Status == 1 ? "Забронирована" : a.Status == 2 ? "Выполнена" : "Отменена"
            }).ToList();
        }

        private void LoadMasters()
        {
            CbMaster.ItemsSource = Core.Context.Users.Where(u => u.RoleId == 2).ToList();
            CbMaster.DisplayMemberPath = "FullName";
        }

        private void LoadServicesForCombo()
        {
            CbService.ItemsSource = Core.Context.Services.ToList();
            CbService.DisplayMemberPath = "Name";
        }

        private void TbSearchClient_Changed(object sender, TextChangedEventArgs e)
        {
            var text = TbSearchClient.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                LbFoundClients.ItemsSource = null;
                _selectedClient = null;
                return;
            }

            var clients = Core.Context.Users
                .Where(u => u.RoleId == 1 &&
                    (u.FullName.Contains(text) || u.Phone.Contains(text)))
                .ToList();

            LbFoundClients.ItemsSource = clients;
        }

        private void LbFoundClients_Click(object sender, MouseButtonEventArgs e)
        {
            _selectedClient = LbFoundClients.SelectedItem as Users;
        }

        private void BtnBookClient_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedClient == null)
            {
                MessageBox.Show("Выберите клиента из списка!");
                return;
            }

            var master = CbMaster.SelectedItem as Users;
            var service = CbService.SelectedItem as Services;
            var timeItem = CbApptTime.SelectedItem as ComboBoxItem;

            if (master == null || service == null || timeItem == null || DpApptDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            var timeStr = timeItem.Content.ToString();
            var dateTime = DpApptDate.SelectedDate.Value.Date.Add(TimeSpan.Parse(timeStr));

            var appt = new Appointments
            {
                ClientId = _selectedClient.Id,
                MasterId = master.Id,
                ServiceId = service.Id,
                AppointmentDateTime = dateTime,
                Status = 1
            };

            Core.Context.Appointments.Add(appt);
            Core.Context.SaveChanges();

            MessageBox.Show("Клиент записан!");
            LoadAppointments();
        }

        private void BtnReschedule_Click(object sender, RoutedEventArgs e)
        {
            _rescheduleId = (int)(sender as Button).Tag;
            var appt = Core.Context.Appointments.Find(_rescheduleId);
            if (appt == null) return;
            if (appt.Status == 3) { MessageBox.Show("Отменённую запись нельзя перенести."); return; }
            if (appt.Status == 2) { MessageBox.Show("Выполненную запись нельзя перенести."); return; }

            DpNewDate.SelectedDate = appt.AppointmentDateTime;
            // Найти время в ComboBox
            var timeStr = appt.AppointmentDateTime.ToString("HH:mm");
            foreach (ComboBoxItem item in CbNewTime.Items)
            {
                if (item.Content.ToString() == timeStr)
                {
                    CbNewTime.SelectedItem = item;
                    break;
                }
            }
            SpReschedule.Visibility = Visibility.Visible;
        }

        private void BtnSaveReschedule_Click(object sender, RoutedEventArgs e)
        {
            if (_rescheduleId == 0 || DpNewDate.SelectedDate == null) return;
            var appt = Core.Context.Appointments.Find(_rescheduleId);
            if (appt == null) return;

            var timeItem = CbNewTime.SelectedItem as ComboBoxItem;
            if (timeItem == null) { MessageBox.Show("Выберите время!"); return; }

            appt.AppointmentDateTime = DpNewDate.SelectedDate.Value.Date.Add(TimeSpan.Parse(timeItem.Content.ToString()));
            Core.Context.SaveChanges();
            LoadAppointments();
            SpReschedule.Visibility = Visibility.Collapsed;
            _rescheduleId = 0;
            MessageBox.Show("Запись перенесена!");
        }

        private void BtnCancelReschedule_Click(object sender, RoutedEventArgs e)
        {
            _rescheduleId = 0;
            SpReschedule.Visibility = Visibility.Collapsed;
        }

        private void BtnCancelAppt_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)(sender as Button).Tag;
            var appt = Core.Context.Appointments.Find(id);
            if (appt == null) return;

            if (appt.Status == 3) { MessageBox.Show("Запись уже отменена."); return; }
            if (appt.Status == 2) { MessageBox.Show("Выполненную запись отменить нельзя."); return; }

            if (MessageBox.Show("Отменить запись?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                appt.Status = 3;
                appt.Comment = "Отменена менеджером";
                Core.Context.SaveChanges();
                LoadAppointments();
            }
        }

        private void LoadOrders()
        {
            var list = Core.Context.Orders.ToList();
            LbOrders.ItemsSource = list.Select(o => new
            {
                o.Id,
                Date = o.OrderDate.ToString("dd.MM.yyyy"),
                Client = Core.Context.Users.Find(o.ClientId)?.FullName ?? "?",
                Delivery = o.DeliveryDate.ToString("dd.MM.yyyy"),
                Status = o.Status == 0 ? "Новый" : "Выдан"
            }).ToList();
        }

        private void BtnCompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)(sender as Button).Tag;
            var order = Core.Context.Orders.Find(id);
            if (order == null) return;

            if (order.Status == 1)
            {
                MessageBox.Show("Этот заказ уже выдан.");
                return;
            }

            if (MessageBox.Show("Отметить заказ как выданный?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                order.Status = 1;
                Core.Context.SaveChanges();
                LoadOrders();
            }
        }

        private void LoadProducts()
        {
            LbProducts.ItemsSource = Core.Context.Products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                OriginalPrice = p.Price,
                FinalPrice = p.Price * (1 - p.Discount / 100),
                p.Discount,
                Frozen = p.IsFrozen ? "Заморожен" : "Активен"
            }).ToList();
        }

        private void LoadProductTypesForCombo()
        {
            CbProdType.ItemsSource = Core.Context.ProductTypes.ToList();
            CbProdType.DisplayMemberPath = "Name";
        }

        private void LoadManufacturersForCombo()
        {
            CbProdManuf.ItemsSource = Core.Context.Manufacturers.ToList();
            CbProdManuf.DisplayMemberPath = "Name";
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbProdName.Text) || !decimal.TryParse(TbProdPrice.Text, out decimal price))
            {
                MessageBox.Show("Заполните название и цену!");
                return;
            }

            var type = CbProdType.SelectedItem as ProductTypes;
            var manuf = CbProdManuf.SelectedItem as Manufacturers;

            if (type == null || manuf == null)
            {
                MessageBox.Show("Выберите тип и производителя!");
                return;
            }

            var product = new Products
            {
                Name = TbProdName.Text,
                Price = price,
                Description = TbProdDesc.Text,
                Discount = 0,
                ProductTypeId = type.Id,
                ManufacturerId = manuf.Id,
                Rating = 0,
                IsFrozen = false
            };

            Core.Context.Products.Add(product);
            Core.Context.SaveChanges();

            TbProdName.Text = "";
            TbProdPrice.Text = "";
            TbProdDesc.Text = "";
            LoadProducts();
            MessageBox.Show("Товар добавлен!");
        }

        private void BtnFreezeProduct_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)(sender as Button).Tag;
            var product = Core.Context.Products.Find(id);
            if (product == null) return;

            product.IsFrozen = !product.IsFrozen;
            Core.Context.SaveChanges();
            LoadProducts();
            MessageBox.Show(product.IsFrozen ? "Товар заморожен!" : "Товар разморожен!");
        }

        private void BtnEditDiscount_Click(object sender, RoutedEventArgs e)
        {
            _editingDiscountId = (int)(sender as Button).Tag;
            var product = Core.Context.Products.Find(_editingDiscountId);
            if (product == null) return;

            TbDiscount.Text = product.Discount.ToString();
            SpEditDiscount.Visibility = Visibility.Visible;
        }

        private void BtnSaveDiscount_Click(object sender, RoutedEventArgs e)
        {
            if (_editingDiscountId == 0) return;
            var product = Core.Context.Products.Find(_editingDiscountId);
            if (product == null) return;

            if (decimal.TryParse(TbDiscount.Text, out decimal newDiscount) && newDiscount >= 0 && newDiscount <= 100)
            {
                product.Discount = newDiscount;
                Core.Context.SaveChanges();
                LoadProducts();
                SpEditDiscount.Visibility = Visibility.Collapsed;
                _editingDiscountId = 0;
                MessageBox.Show("Скидка изменена!");
            }
            else
            {
                MessageBox.Show("Неверное значение!");
            }
        }

        private void BtnCancelDiscount_Click(object sender, RoutedEventArgs e)
        {
            _editingDiscountId = 0;
            SpEditDiscount.Visibility = Visibility.Collapsed;
        }

        private void LoadManufacturers()
        {
            LbManufacturers.ItemsSource = Core.Context.Manufacturers.ToList();
        }

        private void BtnEditManuf_Click(object sender, RoutedEventArgs e)
        {
            _editingManufId = (int)(sender as Button).Tag;
            var manuf = Core.Context.Manufacturers.Find(_editingManufId);
            if (manuf == null) return;

            TbNewManuf.Text = manuf.Name;
        }

        private void BtnSaveManuf_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbNewManuf.Text)) return;

            if (_editingManufId > 0)
            {
                var manuf = Core.Context.Manufacturers.Find(_editingManufId);
                if (manuf != null)
                {
                    manuf.Name = TbNewManuf.Text;
                    Core.Context.SaveChanges();
                    MessageBox.Show("Производитель изменён!");
                }
            }
            else
            {
                Core.Context.Manufacturers.Add(new Manufacturers { Name = TbNewManuf.Text });
                Core.Context.SaveChanges();
                MessageBox.Show("Производитель добавлен!");
            }

            TbNewManuf.Text = "";
            _editingManufId = 0;
            LoadManufacturers();
            LoadManufacturersForCombo();
        }

        private void BtnCancelManuf_Click(object sender, RoutedEventArgs e)
        {
            _editingManufId = 0;
            TbNewManuf.Text = "";
        }

        private void LoadProductTypes()
        {
            LbProductTypes.ItemsSource = Core.Context.ProductTypes.ToList();
        }

        private void BtnEditProdType_Click(object sender, RoutedEventArgs e)
        {
            _editingProdTypeId = (int)(sender as Button).Tag;
            var type = Core.Context.ProductTypes.Find(_editingProdTypeId);
            if (type == null) return;

            TbNewProdType.Text = type.Name;
        }

        private void BtnSaveProdType_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbNewProdType.Text)) return;

            if (_editingProdTypeId > 0)
            {
                var type = Core.Context.ProductTypes.Find(_editingProdTypeId);
                if (type != null)
                {
                    type.Name = TbNewProdType.Text;
                    Core.Context.SaveChanges();
                    MessageBox.Show("Тип товара изменён!");
                }
            }
            else
            {
                Core.Context.ProductTypes.Add(new ProductTypes { Name = TbNewProdType.Text });
                Core.Context.SaveChanges();
                MessageBox.Show("Тип товара добавлен!");
            }

            TbNewProdType.Text = "";
            _editingProdTypeId = 0;
            LoadProductTypes();
            LoadProductTypesForCombo();
        }

        private void BtnCancelProdType_Click(object sender, RoutedEventArgs e)
        {
            _editingProdTypeId = 0;
            TbNewProdType.Text = "";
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

        private void LoadServiceTypesForCombo()
        {
            CbServType.ItemsSource = Core.Context.ServiceTypes.ToList();
            CbServType.DisplayMemberPath = "Name";
        }

        private void BtnAddService_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbServName.Text) || !decimal.TryParse(TbServPrice.Text, out decimal price) ||
                !int.TryParse(TbServDuration.Text, out int duration))
            {
                MessageBox.Show("Заполните все поля корректно!");
                return;
            }

            var type = CbServType.SelectedItem as ServiceTypes;
            if (type == null)
            {
                MessageBox.Show("Выберите тип услуги!");
                return;
            }

            var service = new Services
            {
                Name = TbServName.Text,
                ServiceTypeId = type.Id,
                Price = price,
                DurationMinutes = duration
            };

            Core.Context.Services.Add(service);
            Core.Context.SaveChanges();

            TbServName.Text = "";
            TbServPrice.Text = "";
            TbServDuration.Text = "";
            LoadServices();
            LoadServicesForCombo();
            MessageBox.Show("Услуга добавлена!");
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
        private void CbMaster_Changed(object sender, SelectionChangedEventArgs e)
        {
            var master = CbMaster.SelectedItem as Users;
            if (master == null)
            {
                CbService.ItemsSource = Core.Context.Services.ToList();
            }
            else
            {
                var svcIds = Core.Context.MasterServices.Where(ms => ms.MasterId == master.Id).Select(ms => ms.ServiceId).ToList();
                CbService.ItemsSource = Core.Context.Services.Where(s => svcIds.Contains(s.Id)).ToList();
            }
            CbService.DisplayMemberPath = "Name";
            CbService.SelectedIndex = -1;
        }
    }
}