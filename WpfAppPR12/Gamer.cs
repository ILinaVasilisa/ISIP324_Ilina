using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppPR12
{
    public class Gamer
    {
        public int health = 100;
        public string charImage = "/Pictures/Пр12 Хоббит.png";
        public string CharImage
        {
            get
            {
                if (health == 0)
                {
                    return "/Pictures/Пр12 ХобСдох.png";
                }
                return charImage;
            }
        }

        private int floor = 1;
        public int Floor
        {
            get => floor;
            set
            {
                if (floor != value)
                {
                    floor = value;
                }
            }
        }

        public Dictionary<string, int> weapon = new Dictionary<string, int>()
            {
                { "Деревянный меч", 3 }
            };
        public Dictionary<string, int> Weapon
        {
            set
            {
                if (value == null || value.Count <= 0) { MessageBox.Show(" !- У ВАС НЕТ ОРУЖИЯ -! ", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                weapon = value;
            }
            get { return weapon; }
        }

        public Dictionary<string, int> armor = new Dictionary<string, int>()
            {
                { "Жабья кожа", 5 }
            };
        public Dictionary<string, int> Armor
        {
            set
            {
                if (value == null || value.Count <= 0) { MessageBox.Show(" !- У ВАС НЕТ ДОСПЕХ -! ", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                armor = value;
            }
            get { return armor; }
        }
        public string Info()
        {
            return "+++ ВАШЕ ТЕКУЩЕЕ СОСТОЯНИЕ +++" +
                $"\nЗдоровье: {health}" +
                $"\nОружие: {string.Join(", ", Weapon.Select(x => $"{x.Key} на {x.Value}НР"))}" + // LINQ
                $"\nДоспехи: {string.Join(", ", Armor.Select(x => $"{x.Key} - защита {x.Value}%"))}"; // LINQ
        }
    }
}
