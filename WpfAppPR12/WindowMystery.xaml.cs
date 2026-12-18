using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WpfAppPR12
{
    public partial class WindowMystery : Window
    {
        private Gamer g;
        private Dictionary<string, int> items;
        private Random rand = new Random();

        public bool ItemTaken { get; private set; } = false;
        public string ChosenItemName { get; private set; } = "";

        public WindowMystery(Gamer gamer, Dictionary<string, int> itemsList)
        {
            InitializeComponent();
            g = gamer;
            items = itemsList;
            LoadItem();
        }

        public KeyValuePair<string, int> _currentItem;

        private void LoadItem()
        {
            var rand_item = items.ElementAt(rand.Next(items.Count));
            _currentItem = rand_item;

            // Зелья
            if (rand_item.Key.Contains("Лечебное зелье") || rand_item.Key.Contains("Гематогенка"))
            {
                FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                                $"Вы нашли: {rand_item.Key}\n" +
                                $"Исцеление на {rand_item.Value} HP!";

                CurrentEquipmentText.Text = "Взять зелье в инвентарь?";
                YesButton.Tag = "potion";
                return;
            }

            // Доспехи
            if (rand_item.Key.Contains("Мантия невидимка") || rand_item.Key.Contains("Кожа дракона"))
            {
                string currentArmor = g.Armor.Count > 0
                    ? $"{g.Armor.First().Key} ({g.Armor.First().Value}% защиты)"
                    : "НЕТ ДОСПЕХА";

                FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                                $"Вы нашли: {rand_item.Key}\n" +
                                $"Защита: {rand_item.Value}%\n\n" +
                                $"Ваш текущий доспех: {currentArmor}";

                CurrentEquipmentText.Text = "Взять новый доспех?";
                YesButton.Tag = "armor";
                NoButton.Tag = "armor";
                return;
            }

            // Оружие
            string currentWeapon = g.Weapon.Count > 0
                ? $"{g.Weapon.First().Key} ({g.Weapon.First().Value} урона)"
                : "НЕТ ОРУЖИЯ";

            FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                            $"Вы нашли: {rand_item.Key}\n" +
                            $"Урон: {rand_item.Value}\n\n" +
                            $"Ваше текущее оружие: {currentWeapon}";

            CurrentEquipmentText.Text = "Взять новое оружие?";
            YesButton.Tag = "weapon";
            NoButton.Tag = "weapon";
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            ItemTaken = true;
            ChosenItemName = _currentItem.Key;

            MessageBox.Show($"~ Вы забрали {_currentItem.Key}! ~", "Сундук",
                MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}