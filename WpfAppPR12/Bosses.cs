using System;

namespace WpfAppPR12
{
    class VVG : Goblin
    {
        public override string Name => "ВВГ";

        public VVG()
        {
            health = 60; // 30 * 2.0
        }

        public override int Attack => base.Attack * 3 / 2;        // 12 * 1.5 = 18
        public override int Protection => base.Protection * 6 / 5; // 3 * 1.2 = 3 (int)
        public override int Crit_dam => base.Crit_dam + 10;        // 20 + 10 = 30%
    }

    class Kovalskiy : Skeleton
    {
        public override string Name => "Ковальский (раса скелетов)";

        public Kovalskiy()
        {
            health = 100; // 40 * 2.5
        }

        public override int Attack => base.Attack * 13 / 10;      // 10 * 1.3 = 13
        public override int Protection => base.Protection * 14 / 10; // 5 * 1.4 = 7
                                                                     // Особенности нет
    }

    class Archimag : Wizard
    {
        public override string Name => "Архимаг С++ (раса магов)";

        public Archimag()
        {
            health = 45; // 25 * 1.8
        }

        public override int Attack => base.Attack * 16 / 10;      // 15 * 1.6 = 24
        public override int Protection => base.Protection * 11 / 10; // 2 * 1.1 = 2 (int)
        public override int Froze_chance => base.Froze_chance + 10;  // 15 + 10 = 25%
    }

    class Pestov : Skeleton
    {
        public override string Name => "Пестов С-- (раса скелетов)";

        public Pestov()
        {
            health = 52; // 40 * 1.3
        }

        public override int Attack => base.Attack * 18 / 10;      // 10 * 1.8 = 18
        public override int Protection => base.Protection * 6 / 10;  // 5 * 0.6 = 3
        public override int Froze_chance => base.Froze_chance + 15;  // 0 + 15 = 15%
    }
}