using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppPR12
{
    public abstract class Villian
    {
        public abstract string Name { get; }
        public abstract int Health { get; set; }
        public abstract int Attack { get; }
        public abstract int Protection { get; }
        public abstract int Crit_dam { get; } // default 3%
        public abstract int Froze_chance { get; } // default 0

        public void Info()
        {
            Console.WriteLine($"\n=== {Name.ToUpper()} ===" +
                $"\n  Здоровье: {Health}НР" +
                $"\n  Атака: {Attack}НР" +
                $"\n  Защита: {Protection}%" +
                $"\n  Крит.шанс: {Crit_dam}%" +
                $"\n  Шанс заморозки: {Froze_chance}%");
        }
    }

    class Goblin : Villian
    {
        public override string Name => "Гоблин-блин";
        protected int health = 30;
        public override int Health
        {
            set
            {
                if (value <= 0) { health = 0; return; }
                health = value;
            }
            get { return health; }
        }
        public override int Attack => 12;
        public override int Protection => 3;
        public override int Crit_dam => 20;
        public override int Froze_chance => 0;
    }

    class Skeleton : Villian
    {
        public override string Name => "Скелет";
        protected int health = 40;
        public override int Health
        {
            set
            {
                if (value <= 0) { health = 0; return; }
                health = value;
            }
            get { return health; }
        }
        public override int Attack => 10;
        public override int Protection => 5;
        public override int Crit_dam => 0;
        public override int Froze_chance => 0;
    }

    class Wizard : Villian
    {
        public override string Name => "Маг-макдак";
        protected int health = 25;
        public override int Health
        {
            set
            {
                if (value <= 0) { health = 0; return; }
                health = value;
            }
            get { return health; }
        }
        public override int Attack => 15;
        public override int Protection => 2;
        public override int Crit_dam => 0;
        public override int Froze_chance => 15;
    }
}