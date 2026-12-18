using System.Windows;

namespace WpfAppPR12
{
    public partial class WindowInventory : Window
    {
        private Gamer g;

        public WindowInventory(Gamer gamer)
        {
            InitializeComponent();
            g = gamer;
            CharInfo.Text = g.Info();
            InventoryList.ItemsSource = g.Inventory;
        }

        private void UseButton_Click(object sender, RoutedEventArgs e)
        {
            var item = InventoryList.SelectedItem as Item;
            if (item == null)
            {
                MessageBox.Show("Выберите предмет!", "Инвентарь", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (item.Type == "weapon")
            {
                g.Weapon = new System.Collections.Generic.Dictionary<string, int>() { { item.Name, item.Value } };
                MessageBox.Show($"Экипировано: {item.Name} ({item.Value} урона)", "Инвентарь");
            }
            else if (item.Type == "armor")
            {
                g.Armor = new System.Collections.Generic.Dictionary<string, int>() { { item.Name, item.Value } };
                MessageBox.Show($"Экипирован доспех: {item.Name} ({item.Value}% защиты)", "Инвентарь");
            }
            else // potion
            {
                if (item.Name == "Лечебное зелье") g.health = 100;
                else g.health = System.Math.Min(100, g.health + item.Value);
                MessageBox.Show($"Использовано: {item.Name}. HP = {g.health}", "Инвентарь");
            }

            g.RemoveItem(item);
            InventoryList.ItemsSource = null;
            InventoryList.ItemsSource = g.Inventory;

            CharInfo.Text = g.Info();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}