using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR13.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            LbUsers.ItemsSource = Core.Context.Users.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Login,
                u.RoleId,
                RoleName = u.RoleId == 1 ? "Клиент" : u.RoleId == 2 ? "Мастер" : u.RoleId == 3 ? "Менеджер" : "Админ",
                IsFrozenText = u.IsFrozen ? "Заморожен" : "Активен"
            }).ToList();
        }

        private void BtnChangeRole_Click(object sender, RoutedEventArgs e)
        {
            var selected = LbUsers.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            var roleItem = CbRole.SelectedItem as ComboBoxItem;
            if (roleItem == null)
            {
                MessageBox.Show("Выберите роль!");
                return;
            }

            var id = (int)selected.GetType().GetProperty("Id").GetValue(selected);
            var user = Core.Context.Users.Find(id);
            if (user == null) return;

            var roleText = roleItem.Content.ToString();
            int newRole = int.Parse(roleText.Split(' ')[0]);

            user.RoleId = newRole;
            Core.Context.SaveChanges();
            LoadUsers();
            MessageBox.Show("Роль изменена!");
        }

        private void BtnFreeze_Click(object sender, RoutedEventArgs e)
        {
            var selected = LbUsers.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            var id = (int)selected.GetType().GetProperty("Id").GetValue(selected);
            var user = Core.Context.Users.Find(id);
            if (user == null) return;

            user.IsFrozen = !user.IsFrozen;
            Core.Context.SaveChanges();
            LoadUsers();
            MessageBox.Show(user.IsFrozen ? "Пользователь заморожен!" : "Пользователь разморожен!");
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text) ||
                string.IsNullOrEmpty(PbPassword.Password) ||
                string.IsNullOrEmpty(TbFullName.Text))
            {
                MessageBox.Show("Заполните логин, пароль и ФИО!");
                return;
            }

            if (Core.Context.Users.Any(u => u.Login == TbLogin.Text))
            {
                MessageBox.Show("Такой логин уже существует!");
                return;
            }

            // Проверка роли
            var roleItem = CbNewRole.SelectedItem as ComboBoxItem;
            if (roleItem == null)
            {
                MessageBox.Show("Выберите роль!");
                return;
            }

            var roleText = roleItem.Content.ToString();
            int roleId = int.Parse(roleText.Split(' ')[0]);

            // Создание пользователя
            var user = new Users
            {
                Login = TbLogin.Text,
                Password = PbPassword.Password,
                FullName = TbFullName.Text,
                Phone = TbPhone.Text,
                RoleId = roleId,
                IsFrozen = false
            };

            Core.Context.Users.Add(user);
            Core.Context.SaveChanges();

            TbLogin.Text = "";
            PbPassword.Password = "";
            TbFullName.Text = "";
            TbPhone.Text = "";
            CbNewRole.SelectedIndex = -1;

            LoadUsers();
            MessageBox.Show("Пользователь добавлен!");
        }
    }
}