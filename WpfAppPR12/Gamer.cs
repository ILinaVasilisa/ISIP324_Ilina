using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WpfAppPR12
{
    public class Item
    {
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public int Value { get; set; }
        public string Type { get; set; }
    }

    public class Gamer
    {
        public int health = 100;
        public string charImage = "/Pictures/Пр12 Хоббит.png";

        public List<Item> Inventory = new List<Item>();
        public void AddItem(Item i) { Inventory.Add(i); }
        public void RemoveItem(Item i) { Inventory.Remove(i); }

        public string CharImage
        {
            get
            {
                if (health == 0) return "/Pictures/Пр12 ХобСдох.png";
                return charImage;
            }
        }

        public Dictionary<string, int> weapon = new Dictionary<string, int>() { { "Деревянный меч", 3 } };
        public Dictionary<string, int> Weapon
        {
            set
            {
                if (value == null || value.Count <= 0) { MessageBox.Show(" !- У ВАС НЕТ ОРУЖИЯ -! ", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                weapon = value;
            }
            get { return weapon; }
        }

        public Dictionary<string, int> armor = new Dictionary<string, int>() { { "Жабья кожа", 5 } };
        public Dictionary<string, int> Armor
        {
            set
            {
                if (value == null || value.Count <= 0) { MessageBox.Show(" !- У ВАС НЕТ ДОСПЕХ -! ", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                armor = value;
            }
            get { return armor; }
        }

        public Dictionary<string, int> potion = new Dictionary<string, int>() { };
        public Dictionary<string, int> Potion { set; get; }

        public string Info()
        {
            return "+++ ВАШЕ ТЕКУЩЕЕ СОСТОЯНИЕ +++" +
                $"\nЗдоровье: {health}" +
                $"\nОружие: {string.Join(", ", Weapon.Select(x => $"{x.Key} на {x.Value}НР"))}" +
                $"\nДоспехи: {string.Join(", ", Armor.Select(x => $"{x.Key} - защита {x.Value}%"))}";
        }
    }
}