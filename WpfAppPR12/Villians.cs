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
        public abstract int Health { get; }
        public abstract int Attack { get; }
        public abstract int Protection { get; }
        public abstract int Crit_dam { get; } // default 3%
        public abstract int Froze_chance { get; } // default 0

        public abstract string VilImage { get; }
        public string Info()
        {
            return $"\n=== {Name.ToUpper()} ===" +
                $"\n  Здоровье: {Health}НР" +
                $"\n  Атака: {Attack}НР" +
                $"\n  Защита: {Protection}%" +
                $"\n  Крит.шанс: {Crit_dam}%" +
                $"\n  Шанс заморозки: {Froze_chance}%";
        }
    }

    class Goblin : Villian
    {
        public override string Name => "Гоблин-блин";
        public override int Health => 30;
        public override int Attack => 12;
        public override int Protection => 3;
        public override int Crit_dam => 20;
        public override int Froze_chance => 0;
        public override string VilImage => "/Pictures/Пр12 Гоблин.png";
    }

    class Skeleton : Villian
    {
        public override string Name => "Скелет";
        public override int Health => 40;
        public override int Attack => 10;
        public override int Protection => 5;
        public override int Crit_dam => 0;
        public override int Froze_chance => 0;
        public override string VilImage => "/Pictures/Пр12 Скелет.png";
    }

    class Wizard : Villian
    {
        public override string Name => "Маг-макдак";
        public override int Health => 25;
        public override int Attack => 15;
        public override int Protection => 2;
        public override int Crit_dam => 0;
        public override int Froze_chance => 15;
        public override string VilImage => "/Pictures/Пр12 Маг.png";
    }
}