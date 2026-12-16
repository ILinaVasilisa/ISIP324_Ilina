using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR12
{
    public partial class WindowMystery : Window
    {
        private Gamer g;
        private Dictionary<string, int> items;
        private Random rand = new Random();

        public bool ItemTaken { get; private set; } = false;
        public string ChosenItemName { get; private set; } = "";

        public WindowMystery()
        {
            InitializeComponent();

            //g = gamer;
            //items = itemsList;

            LoadItem();
        }

        private void LoadItem()
        {
            var rand_item = items.ElementAt(rand.Next(items.Count));

            if (rand_item.Key.Contains("Лечебное зелье") || rand_item.Key.Contains("Гематогенка"))
            {
                g.Health += rand_item.Value;
                if (g.Health > 100) g.Health = 100;

                FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                                $"Вы нашли: {rand_item.Key}\n" +
                                $"Исцеление на {rand_item.Value} HP!\n\n" +
                                $"~ Вы полностью исцелились! HP: {g.Health} ~";

                CurrentEquipmentText.Text = "";
                YesButton.Visibility = Visibility.Collapsed;
                NoButton.Content = "ОК";
                return;
            }

            // Доспехи
            if (rand_item.Key.Contains("Мантия невидимка") || rand_item.Key.Contains("Кожа дракона"))
            {
                FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                                $"Вы нашли новую вещь:\n" +
                                $"- {rand_item.Key}, защита на {rand_item.Value}%!\n\n" +
                                $"??? Забрать новые доспехи?";

                CurrentEquipmentText.Text =
                    $"P.S. Ваша нынешняя экипировка: " +
                    $"{string.Join(", ", g.Armor.Select(x => $"{x.Key} - защита {x.Value}%"))}";

                YesButton.Tag = "armor";
                NoButton.Tag = "armor";
                return;
            }

            // Оружие
            FindText.Text = $"$% ПОЗДРАВЛЯЕМ! %$\n\n" +
                            $"Вы нашли новую вещь:\n" +
                            $"- {rand_item.Key} на {rand_item.Value} HP!\n\n" +
                            $"??? Забрать новое оружие?";

            CurrentEquipmentText.Text =
                $"P.S. Ваше нынешнее оружие: " +
                $"{string.Join(", ", g.Weapon.Select(x => $"{x.Key} на {x.Value}HP"))}";

            YesButton.Tag = "weapon";
            NoButton.Tag = "weapon";

            _currentItem = rand_item;
        }

        private KeyValuePair<string, int> _currentItem;

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            if (YesButton.Visibility != Visibility.Visible)
            {
                Close();
                return;
            }

            if (YesButton.Tag as string == "armor")
            {
                g.Armor = new Dictionary<string, int> { { _currentItem.Key, _currentItem.Value } };
            }
            else
            {
                g.Weapon = new Dictionary<string, int> { { _currentItem.Key, _currentItem.Value } };
            }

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