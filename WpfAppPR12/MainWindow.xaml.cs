using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfAppPR12
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Random rand = new Random();
        Gamer g = new Gamer();
        private WindowMystery mystery_box;
        public static Dictionary<string, int> items = new Dictionary<string, int>()
        {
            { "Палка копалка", 5 },
            { "Меч кладенец", 10 },
            { "Хвост кошки", 25 },
            { "Золотая сковородка", 40 },
            { "Лечебное зелье", 100 },
            { "Гематогенка", 50 },
            { "Мантия невидимка", 25 },
            { "Кожа дракона", 50 }
        };

        public static List<string> vil_doos = new List<string>()
        {
            "Attack",
            "Protection",
            "Crit_chance",
            "Froze_chance"
        };
        public static List<Villian> vil1 = new List<Villian>()
        {
            new Goblin(),
            new Skeleton(),
            new Wizard()
        };

        public static List<Villian> vil2 = new List<Villian>()
        {
            new VVG(),       //Сохраняет: шанс критического удара.
            new Kovalskiy(), //Сохраняет: полностью игнорирует защиту игрока.
            new Archimag(),  //Сохраняет: шанс наложить заморозку (пропуск хода).
            new Pestov()     //Сохраняет: полностью игнорирует защиту игрока.
        };

        public MainWindow()
        {
            InitializeComponent();

            mystery_box = new WindowMystery(g, items);


            DataContext = g;

            //g.Floor++;
            //FloorNumb.Text += $"ЭТАЖ №{g.Floor}";

        }

        public static int hod = -1;
        //public void Game()
        //{
        //    TextLog.Text += $"\t-!!!- БОЙ -!!!-\n";


        //    var enemy = vil1.ElementAt(rand.Next(vil1.Count));
        //    if (hod % 10 == 0) enemy = vil2.ElementAt(rand.Next(vil2.Count));

        //    MessageBoxResult res = MessageBox.Show($"--- ВАМ ВЫПАЛ ПРОТИВНИК ---\n{enemy.Info()}");
        //    int enemy_health = enemy.Health;

        //    int turn = 1;
        //    bool isDefending = false;
        //    bool IsDefVil = false;
        //    bool IsFrozen = false;

        //    while (enemy.Health > 0 && g.Health > 0)
        //    {
        //        TextLog.Text += $"\n\t*=* ХОД №{turn} *=*\n";

        //        TextLog.Text += " --- ХОД ИГРОКА ---\n";
        //        if (IsFrozen)
        //        {
        //            TextLog.Text += "*** Вы заморожены и пропускаете ход! ***";

        //            IsFrozen = false;
        //        }
        //        else
        //        {
        //            Console.Write("-> Выбор (1 - Удар, 2 - Защита): ");

        //            switch (ch)
        //            {
        //                case 1:
        //                    int damage = g.Weapon.Values.First();
        //                    if (IsDefVil)
        //                    {
        //                        damage = damage * (100 - enemy.Protection) / 100;
        //                        Console.WriteLine($"&* !СРАБОТАЛА ЗАЩИТА ПРОТИВНИКА! *&");
        //                        IsDefVil = false;
        //                    }
        //                    enemy.Health -= damage;
        //                    Console.WriteLine($"&* УДАР на {damage}HP! *&");
        //                    break;

        //                case 2:
        //                    isDefending = true;
        //                    Console.WriteLine("#$ ВЫ ВСТАЛИ В ЗАЩИТУ $#");
        //                    break;

        //                default:
        //                    Console.WriteLine("!!! Непонятный ввод, пропуск хода игрока !!!");
        //                    break;
        //            }
        //            if (enemy.Health <= 0)
        //            {
        //                Console.ForegroundColor = ConsoleColor.Green;
        //                Console.WriteLine($"\n!$%*- {enemy.Name.ToUpper()} ПОВЕРЖЕН! -*%$!");
        //                Console.ResetColor();
        //                break;
        //            }
        //        }

        //        Console.WriteLine("\n      --- ХОД ПРОТИВНИКА ---");
        //        string action = vil_doos.ElementAt(rand.Next(vil_doos.Count));

        //        switch (action)
        //        {
        //            case "Attack":
        //                Console.WriteLine($"@# {enemy.Name} АТАКУЕТ #@");
        //                int rawDamage = enemy.Attack;

        //                if (isDefending)
        //                {
        //                    if (enemy.Name.ToLower().Contains("скелет"))
        //                    {
        //                        Console.WriteLine($"@- УВЫ! Защита не помогла! Враг бьет на {rawDamage}HP -@");
        //                        g.Health -= rawDamage;
        //                    }
        //                    else
        //                    {
        //                        // 1) 40% шанс полностью уклониться
        //                        if (rand.Next(100) <= 40)
        //                        {
        //                            Console.WriteLine("~ Вы полностью уклонились от атаки! ~");
        //                            break;
        //                        }
        //                        // 2) блок: срез 70–100% от характеристики защиты
        //                        int armorValue = g.Armor.Values.First();
        //                        double blockFactor = 0.7 + rand.NextDouble() * 0.3;
        //                        double reduced = rawDamage * (armorValue / 100.0) * blockFactor;
        //                        int finalDamage = rawDamage - (int)reduced;
        //                        if (finalDamage < 0) finalDamage = 0;

        //                        Console.WriteLine($"# Блок! Защита {armorValue}%: урон {finalDamage}HP #");
        //                        g.Health -= finalDamage;
        //                    }
        //                    isDefending = false;
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"&* Враг бьёт на {rawDamage}HP! *&");
        //                    g.Health -= rawDamage;
        //                }
        //                break;

        //            case "Protection":
        //                Console.WriteLine($"#$ {enemy.Name} защищается $#");
        //                IsDefVil = true;
        //                break;

        //            case "Crit_chance":
        //                if (enemy.Name.ToLower().Contains("гоблин"))
        //                {
        //                    Console.WriteLine($"%* {enemy.Name} пытается нанести крит.удар *%");
        //                    if (rand.Next(100) < enemy.Crit_dam)
        //                    {
        //                        int cr_dam = enemy.Attack * (enemy.Crit_dam / 10);
        //                        Console.WriteLine("\t&*_ БУМ! КРИТ! _*$" +
        //                            $"@- Враг ударил вас на {cr_dam}HP -@");
        //                        g.Health -= cr_dam;
        //                    }
        //                    else
        //                    {
        //                        Console.WriteLine("+- Крит.удар не состоялся... -+");
        //                    }
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"@- Враг бьёт на {enemy.Attack}HP! -@");
        //                    g.Health -= enemy.Attack;
        //                }
        //                break;

        //            case "Froze_chance":
        //                if (enemy.Name.ToLower().Contains("маг") || enemy.Name.ToLower().Contains("пестов"))
        //                {
        //                    Console.WriteLine($"%* {enemy.Name} пытается вас заморозить *%");
        //                    if (rand.Next(100) < enemy.Froze_chance)
        //                    {
        //                        IsFrozen = true;
        //                        Console.WriteLine($"%%% ВЫ ЗАМОРОЖЕНЫ! Пропустите следующий ход %%%");
        //                    }
        //                    else
        //                    {
        //                        Console.WriteLine("+- Заморозка не удалась... -+");
        //                    }
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"@- Враг бьёт на {enemy.Attack}HP! -@");
        //                    g.Health -= enemy.Attack;
        //                }
        //                break;
        //            default:
        //                Console.WriteLine($"[!] Неизвестное действие врага: [!]");
        //                break;
        //        }
        //        Console.WriteLine($"\nHP игрока: {g.Health} | HP врага: {enemy.Health}");
        //        turn++;
        //        if (turn > 10 && enemy.Health != 0 && g.Health != 0)
        //        {
        //            Console.ForegroundColor = ConsoleColor.DarkCyan;
        //            Console.WriteLine("+== ВЫ ПОЖИМАЕТЕ ДРУГ ДРУГУ РУКИ И РАСХОДИТЕСЬ... ==+");
        //            Console.ResetColor();
        //            break;
        //        }
        //        else { continue; }
        //    }
        //    enemy.Health = enemy_health;
        //}


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите покинуть игру?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                Close();
            }
            else if (result == MessageBoxResult.No)
            {
                return;
            }
        }

        private void Attack_Button(object sender, RoutedEventArgs e)
        {

        }

        private void Defence_Button(object sender, RoutedEventArgs e)
        {

        }
    }
}
