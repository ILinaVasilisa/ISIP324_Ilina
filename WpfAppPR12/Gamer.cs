using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPR12
{
    public class Gamer
    {
        private int health = 100;
        public int Health
        {
            set
            {
                if (value <= 0)
                {
                    health = 0;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n~ ВЫ УМЕРЛИ! ~");
                    Console.ResetColor();
                    return;
                }
                health = value > 100 ? 100 : value;
            }
            get { return health; }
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
                { "Деревянный меч", 20 }
            };
        public Dictionary<string, int> Weapon
        {
            set
            {
                if (value == null || value.Count <= 0) { Console.WriteLine(" !- У ВАС НЕТ ОРУЖИЯ -! "); return; }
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
                if (value == null || value.Count <= 0) { Console.WriteLine(" !- У ВАС НЕТ ДОСПЕХ -! "); return; }
                armor = value;
            }
            get { return armor; }
        }
        public void Info()
        {
            Console.WriteLine("+++ ВАШЕ ТЕКУЩЕЕ СОСТОЯНИЕ +++" +
                $"\nЗдоровье: {Health}" +
                $"\nОружие: {string.Join(", ", Weapon.Select(x => $"{x.Key} на {x.Value}НР"))}" + // LINQ
                $"\nДоспехи: {string.Join(", ", Armor.Select(x => $"{x.Key} - защита {x.Value}%"))}"); // LINQ
        }
    }
}
