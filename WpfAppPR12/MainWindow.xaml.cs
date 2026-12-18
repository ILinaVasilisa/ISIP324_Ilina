using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfAppPR12
{
    public partial class MainWindow : Window
    {
        public static Random rand = new Random();
        Gamer g = new Gamer();
        Villian enemy;
        public int Floor => hod + 1;
        private int enemyHealth;
        private bool _enemyDefendedThisRound = false;
        private List<Villian> enemies = new List<Villian>();
        private int currentEnemyIndex = 0;
        private WindowMystery mystery_box;

        public static Dictionary<string, int> items = new Dictionary<string, int>()
        {
            { "Палка копалка", 5 }, { "Меч кладенец", 10 }, { "Хвост кошки", 25 },
            { "Золотая сковородка", 40 }, { "Лечебное зелье", 100 }, { "Гематогенка", 50 },
            { "Мантия невидимка", 25 }, { "Кожа дракона", 50 }
        };

        public static List<string> vil_doos = new List<string>()
        { "Attack", "Protection", "Crit_chance", "Froze_chance" };

        public static List<Villian> vil1 = new List<Villian>() { new Goblin(), new Skeleton(), new Wizard() };
        public static List<Villian> vil2 = new List<Villian>() { new VVG(), new Kovalskiy(), new Archimag(), new Pestov() };

        public MainWindow()
        {
            InitializeComponent();
            TextLog.Text = "";

            DataContext = this;

            ContentRendered += (s, e) => Dispatcher.BeginInvoke(new Action(Game));
            g.charImage = "/Pictures/Пр12 Хоббит.png";
           
        }

        public List<Item> PlayerInventoryList => g.Inventory;

        public static int hod = 0;
        private bool isDefending = false;
        private bool IsDefVil = false;
        private bool IsFrozen = false;
        private int turn = 1;
        private bool inBattle = false;

        private int CharDamage = 0;
        private string CharHit = "";
        private int VilDamage = 0;
        private string VilHit = "";

        private ImageSource LoadImg(string path)
        {
            try { return new BitmapImage(new Uri(path, UriKind.Relative)); }
            catch { return null; }
        }

        private void UpdateUI()
        {
            FloorText.Text = $"Этаж {Floor}";
            HealthBar.Value = g.health;
            CharImageBox.Source = LoadImg(g.CharImage);
            VilImageBox.Source = LoadImg(enemy?.VilImage ?? "");

            EnemyDamageText.Text = $"Враг получил: {CharDamage}HP";
            EnemyHitText.Text = VilHit;
            HeroDamageText.Text = $"Вы получили: {VilDamage}HP";
            HeroHitText.Text = CharHit; 

            if (inBattle && enemy != null)
            {
                EnemyHealth.Visibility = Visibility.Visible;
                EnemyHealth.Maximum = enemy.Health;
                EnemyHealth.Value = Math.Max(0, enemyHealth);
            }
            else
            {
                EnemyHealth.Visibility = Visibility.Collapsed;
            }

            NextEnemiesText.Text = "";
            if (inBattle && enemies.Count > 1)
            {
                var remaining = enemies.Skip(currentEnemyIndex + 1).Select(e => e.Name).ToList();
                if (remaining.Count > 0)
                    NextEnemiesText.Text = $"Следующие: {string.Join(", ", remaining)}";
            }

            VilImageBox.Visibility = inBattle ? Visibility.Visible : Visibility.Collapsed;
            EnemyHitText.Visibility = inBattle ? Visibility.Visible : Visibility.Collapsed;
            EnemyDamageText.Visibility = inBattle ? Visibility.Visible : Visibility.Collapsed;

            InventoryList.ItemsSource = null;
            InventoryList.ItemsSource = g.Inventory;

            LogScroll.ScrollToEnd();
        }

        private void SetBattleButtons()
        {
            Attack.Content = "атака"; Defence.Content = "защита";
            Attack.IsEnabled = true; Defence.IsEnabled = true;
        }
        private void SetNextButtons()
        {
            Attack.Content = "ХОД"; Defence.Content = "  ";
            Attack.IsEnabled = true; Defence.IsEnabled = false;
        }

        public void Game()
        {
            if (hod > 0 && hod % 10 == 0) { StartBattle(vil2, true); return; }
            if (rand.Next(2) == 0) StartChest();
            else StartBattle(vil1);
        }

        private void StartBattle(List<Villian> pool, bool isBoss = false)
        {
            TextLog.Text += $"\n═══════ ЭТАЖ {Floor} ═══════\n";
            enemies.Clear();
            if (isBoss)
            {
                enemies.Add(pool.ElementAt(rand.Next(pool.Count)));
            }
            else
            {
                int count = rand.Next(1, 4);
                for (int i = 0; i < count; i++)
                    enemies.Add(pool.ElementAt(rand.Next(pool.Count)));
            }
            
            currentEnemyIndex = 0;
            enemy = enemies[0];
            enemyHealth = enemy.Health;

            TextLog.Text = "";
            TextLog.Text += $"\t-!!!- БОЙ -!!!- (врагов: {enemies.Count})\n";
            TextLog.Text += $"--- ВАМ ВЫПАЛ ПРОТИВНИК ---\n{enemy.Info()}\n";

            turn = 1;
            isDefending = false; IsDefVil = false; IsFrozen = false;
            inBattle = true;
            CharDamage = 0; CharHit = ""; VilDamage = 0; VilHit = "";

            SetBattleButtons();
            UpdateUI();
        }

        private Item MakeItem(string name, int value)
        {
            string type = "potion";
            if (name == "Палка копалка" || name == "Меч кладенец" || name == "Хвост кошки" || name == "Золотая сковородка") type = "weapon";
            else if (name == "Мантия невидимка" || name == "Кожа дракона") type = "armor";
            return new Item { Name = name, Value = value, Type = type };
        }

        private void StartChest()
        {
            inBattle = false;
            Attack.IsEnabled = false; Defence.IsEnabled = false;

            mystery_box = new WindowMystery(g, items);
            bool? result = mystery_box.ShowDialog();

            if (result == true)
            {
                string name = mystery_box.ChosenItemName;
                int val = items.ContainsKey(name) ? items[name] : 0;
                g.AddItem(MakeItem(name, val));
                TextLog.Text += $"Вы забрали: {name}\n";
            }
            else TextLog.Text += "Вы бросили предмет.\n";

            SetNextButtons();
            UpdateUI();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите покинуть игру?",
                "Выход", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes) Close();
        }

        private void Attack_Button(object sender, RoutedEventArgs e)
        {
            if (!inBattle) { Game(); return; }
            if (enemy == null) return;
            DoPlayerTurn(false);
        }

        private void Defence_Button(object sender, RoutedEventArgs e)
        {
            if (enemy == null) return;
            DoPlayerTurn(true);
        }

        private void OpenInventory()
        {
            if (g.Inventory.Count == 0)
            {
                MessageBox.Show("Инвентарь пуст!", "Инвентарь", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var invWindow = new WindowInventory(g);
            invWindow.ShowDialog();
            UpdateUI(); 
        }

        private void DoPlayerTurn(bool defending)
        {
            TextLog.Text += $"\n\t*=* ХОД №{turn} *=*\n --- ХОД ИГРОКА ---\n";
            _enemyDefendedThisRound = false;

            if (IsFrozen)
            {
                TextLog.Text += "*** Вы заморожены и пропускаете ход! ***\n";
                CharHit = "ЗАМОРОЖЕН";
                IsFrozen = false;
            }
            else if (defending)
            {
                isDefending = true;
                CharHit = "ЗАЩИТА";
                TextLog.Text += "#$ ВЫ ВСТАЛИ В ЗАЩИТУ $#\n";
            }
            else
            {
                int baseDmg = g.Weapon.Values.First();
                int dmg = baseDmg;
                if (IsDefVil)
                {
                    dmg = baseDmg * (100 - enemy.Protection) / 100;
                    _enemyDefendedThisRound = true;
                    TextLog.Text += $"&* !СРАБОТАЛА ЗАЩИТА ПРОТИВНИКА! {baseDmg}->{dmg}HP *&\n";
                    IsDefVil = false;
                }
                enemyHealth -= dmg;
                CharDamage = dmg;
                CharHit = "АТАКА";
                TextLog.Text += $"&* УДАР на {dmg}HP! *&\n";
            }

            if (enemyHealth <= 0)
            {
                TextLog.Text += $"\n!$%*- {enemy.Name.ToUpper()} ПОВЕРЖЕН! -*%$!\n";
                VilHit = "ПОВЕРЖЕН!";
                NextEnemyOrEnd();
                return;
            }

            EnemyTurn();
            UpdateUI();
        }

        private void NextEnemyOrEnd()
        {
            currentEnemyIndex++;

            if (currentEnemyIndex >= enemies.Count)
            {
                inBattle = false;
                TextLog.Text += "\n=== ВСЕ ВРАГИ ПОВЕРЖЕНЫ! ===\n";
                hod++;
                SetNextButtons();

                enemy = null;
                enemyHealth = 0;
                VilHit = "";
                VilDamage = 0;
                CharDamage = 0;
                CharHit = "";

                UpdateUI();
                return;
            }

            VilHit = "";
            VilDamage = 0;
            CharDamage = 0;
            CharHit = "";
            isDefending = false;
            IsDefVil = false;
            IsFrozen = false;
            turn = 1;

            enemy = enemies[currentEnemyIndex];
            enemyHealth = enemy.Health;

            TextLog.Text += $"\n--- СЛЕДУЮЩИЙ ПРОТИВНИК ({currentEnemyIndex + 1}/{enemies.Count}) ---\n{enemy.Info()}\n";

            UpdateUI();
        }

        private void EnemyTurn()
        {
            if (enemy == null) return;
            TextLog.Text += "\n--- ХОД ПРОТИВНИКА ---\n";
            string action = vil_doos.ElementAt(rand.Next(vil_doos.Count));
            VilDamage = 0; VilHit = "";

            switch (action)
            {
                case "Attack":
                    TextLog.Text += $"@# {enemy.Name} АТАКУЕТ #@\n";
                    int rawDamage = enemy.Attack;
                    VilHit = "АТАКА";
                    if (isDefending)
                    {
                        if (enemy.Name.ToLower().Contains("скелет"))
                        {
                            TextLog.Text += $"@- УВЫ! Защита ПРОБИТА! Враг бьет на {rawDamage}HP -@\n";
                            CharHit = "ЗАЩИТА ПРОБИТА";
                            g.health -= rawDamage; VilDamage = rawDamage;
                        }
                        else if (rand.Next(100) <= 40)
                        {
                            TextLog.Text += "~ Вы полностью уклонились от атаки! ~\n";
                            CharHit = "УКЛОНЕНИЕ!";
                            VilDamage = 0;
                        }
                        else
                        {
                            int armorValue = g.Armor.Values.First();
                            double blockFactor = 0.7 + rand.NextDouble() * 0.3;
                            int finalDamage = rawDamage - (int)(rawDamage * (armorValue / 100.0) * blockFactor);
                            if (finalDamage < 0) finalDamage = 0;
                            TextLog.Text += $"# Блок! Защита {armorValue}%: урон {finalDamage}HP #\n";
                            CharHit = "БЛОК";
                            g.health -= finalDamage; VilDamage = finalDamage;
                        }
                        isDefending = false;
                    }
                    else
                    {
                        TextLog.Text += $"&* Враг бьёт на {rawDamage}HP! *&\n";
                        g.health -= rawDamage; VilDamage = rawDamage;
                    }
                    break;

                case "Protection":
                    TextLog.Text += $"#$ {enemy.Name} защищается $#\n";
                    IsDefVil = true; VilHit = "ЗАЩИТА";
                    break;

                case "Crit_chance":
                    if (enemy.Name.ToLower().Contains("гоблин"))
                    {
                        TextLog.Text += $"%* {enemy.Name} пытается нанести крит.удар *%\n";
                        VilHit = "КРИТ.УДАР";
                        if (rand.Next(100) < enemy.Crit_dam)
                        {
                            int cr_dam = enemy.Attack * (enemy.Crit_dam / 10);
                            TextLog.Text += $"\t&*_ БУМ! КРИТ! _*$\n@- Враг ударил вас на {cr_dam}HP -@\n";
                            g.health -= cr_dam; VilDamage = cr_dam;
                        }
                        else TextLog.Text += "+- Крит.удар не состоялся... -+\n";
                    }
                    else
                    {
                        TextLog.Text += $"@- Враг бьёт на {enemy.Attack}HP! -@\n";
                        g.health -= enemy.Attack; VilDamage = enemy.Attack;
                    }
                    break;

                case "Froze_chance":
                    if (enemy.Name.ToLower().Contains("маг") || enemy.Name.ToLower().Contains("пестов"))
                    {
                        TextLog.Text += $"%* {enemy.Name} пытается вас заморозить *%\n";
                        VilHit = "ЗАМОРОЗКА";
                        if (rand.Next(100) < enemy.Froze_chance)
                        {
                            IsFrozen = true;
                            TextLog.Text += $"%%% ВЫ ЗАМОРОЖЕНЫ! Пропустите следующий ход %%%\n";
                        }
                        else TextLog.Text += "+- Заморозка не удалась... -+\n";
                    }
                    else
                    {
                        TextLog.Text += $"@- Враг бьёт на {enemy.Attack}HP! -@\n";
                        g.health -= enemy.Attack; VilDamage = enemy.Attack;
                    }
                    break;
            }

            TextLog.Text += $"\nHP игрока: {g.health} | HP врага: {enemyHealth}\n";
            turn++;

            if (g.health <= 0)
            {
                g.health = 0;
                g.charImage = "/Pictures/Пр12 ХобСдох.png";
                TextLog.Text += "*** ВЫ ПОГИБЛИ... ***\n";
                inBattle = false;

                UpdateUI();
                GameOver();
            }
            else if (turn > 10)
            {
                TextLog.Text += "+== ВЫ ПОЖИМАЕТЕ ДРУГ ДРУГУ РУКИ И РАСХОДИТЕСЬ... ==+\n";
                inBattle = false;
                hod++;
                SetNextButtons();
            }
        }

        private void GameOver()
        {
            g.charImage = "/Pictures/Пр12 ХобСдох.png";
            var result = MessageBox.Show("Вы проиграли! Начать заново?", "Игра окончена",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                MainWindow newGame = new MainWindow();
                newGame.Show();
                this.Close();
                hod = 0;
                g.charImage = "/Pictures/Пр12 Хоббит.png";
            }
            else this.Close();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            if (inBattle)
            {
                MessageBox.Show("Во время боя нельзя открывать инвентарь!", "Внимание");
                return;
            }
            else
            {
                OpenInventory();
            }

        }
    }
}