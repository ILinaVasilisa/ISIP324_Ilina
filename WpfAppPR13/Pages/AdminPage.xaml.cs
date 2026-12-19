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

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}