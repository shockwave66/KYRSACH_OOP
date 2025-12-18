using System;
using System.Linq;
using KYRSACH_OOP.BLL;
using KYRSACH_OOP.Domain;
using KYRSACH_OOP.Entities;

namespace KYRSACH_OOP.UI
{
    public class ConsoleMenu
    {
        private readonly IAuthService _authService;
        private readonly IGameService _gameService;
        private UserEntity _currentUser;

        public ConsoleMenu(IAuthService authService, IGameService gameService)
        {
            _authService = authService;
            _gameService = gameService;
        }

        public void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== RPG GAME ===");
                if (_currentUser == null)
                {
                    Console.WriteLine("1. Вхід");
                    Console.WriteLine("2. Реєстрація");
                    Console.WriteLine("0. Вихід");
                }
                else
                {
                    Console.WriteLine($"Привіт, {_currentUser.Login} (Рейтинг: {_currentUser.Rating})");
                    Console.WriteLine("1. Почати гру");
                    Console.WriteLine("2. Історія ігор");
                    Console.WriteLine("3. Вихід з акаунту");
                }
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();
                if (_currentUser == null) HandleGuestChoice(choice);
                else HandleUserChoice(choice);
            }
        }

        private void HandleGuestChoice(string choice)
        {
            if (choice == "1")
            {
                Console.Write("Логін: "); string l = Console.ReadLine();
                if (l == "0") return;
                Console.Write("Пароль: "); string p = Console.ReadLine();
                var user = _authService.Login(l, p);
                if (user == null) { Console.WriteLine("Помилка! Користувача не знайдено."); Console.ReadKey(); }
                else _currentUser = user;
            }
            else if (choice == "2")
            {
                Console.Write("Новий логін: "); string l = Console.ReadLine();
                Console.Write("Новий пароль: "); string p = Console.ReadLine();
                Console.WriteLine(_authService.Register(l, p));
                Console.ReadKey();
            }
            else if (choice == "0") Environment.Exit(0);
        }

        private void HandleUserChoice(string choice)
        {
            if (choice == "1") StartGame();
            else if (choice == "2")
            {
                Console.WriteLine("--- Історія ---");
                if (_currentUser.History.Any())
                {
                    foreach (var rec in _currentUser.History) Console.WriteLine(rec);
                }
                else
                {
                    Console.WriteLine("Історія порожня.");
                }
                Console.ReadKey();
            }
            else if (choice == "3") _currentUser = null;
        }

        private void StartGame()
        {
            Hero hero = new Hero(_currentUser.Login);
            bool inGame = true;
            while (inGame)
            {
                Console.Clear();
                var location = _gameService.GetCurrentLocation(hero);

                Console.WriteLine($"=== {_currentUser.Login} (Lvl: {hero.Level} | HP: {hero.CurrentHp}/{hero.MaxHp} | MP: {hero.CurrentMana}/{hero.MaxMana}) ===");
                Console.WriteLine($"Локація: {location.Name}");
                Console.WriteLine($"Опис: {location.Description}");

                bool bossReady = false;
                if (location.Id == 9)
                {
                    Console.WriteLine($"Прогрес: {hero.DungeonKills} / 7");
                    if (hero.DungeonKills >= 7) bossReady = true;
                }
                else if (location.Id == 10)
                {
                    Console.WriteLine($"Прогрес: {hero.DungeonKills} / 4");
                    if (hero.DungeonKills >= 4) bossReady = true;
                }
                else if (location.Id == 11)
                {
                    Console.WriteLine($"Прогрес: {hero.DungeonKills} / 15");
                    if (hero.DungeonKills >= 15) bossReady = true;
                }
                else if (location.Id == 14)
                {
                    Console.WriteLine($"Прогрес: {hero.DungeonKills} / 1");
                    if (hero.DungeonKills >= 1) bossReady = true;
                }
                Console.WriteLine("-----------------------------");

                if (location.Id == 12) { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("1. Підійти до води (Почати ритуал)"); Console.ResetColor(); }
                else if (location.Id == 13) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("1. Молитися (Вчити магію)"); Console.ResetColor(); }
                else Console.WriteLine("1. Шукати ворога");

                if (bossReady) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("!!! [Б] УВІЙТИ В КІМНАТУ БОСА !!!"); Console.ResetColor(); }

                Console.WriteLine("2. Подорожувати");
                Console.WriteLine("3. Відновити сили");
                Console.WriteLine("0. Вихід в меню");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (location.Id == 12)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        Console.WriteLine("\nВи підходите до вівтаря...");
                        Console.WriteLine("Вода була спокійною, але раптом почала кипіти.");
                        System.Threading.Thread.Sleep(2500);

                        Console.WriteLine("\nСтародавній напис на стіні засвітився:");
                        Console.WriteLine("'Тільки вірний знайде тут спокій. Чужинець знайде смерть'.");
                        System.Threading.Thread.Sleep(2500);

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nЗ БЕЗОДНІ ПІДІЙМАЄТЬСЯ ГІДРА!");
                        Console.ResetColor();
                        Console.WriteLine("[Натисніть клавішу для бою]");
                        Console.ReadKey();

                        Enemy hydra = _gameService.CreateEnemyForLocation(location.Id); 
                        if (hydra != null) BattleLoop(hero, hydra);
                    }
                    else if (location.Id == 13)
                    {
                        Console.Clear();
                        Console.WriteLine(_gameService.PrayAtChurch(hero));
                        Console.ReadKey();
                    }
                    else
                    {
                        if (bossReady) { Console.WriteLine("Йдіть до Боса (Б)!"); Console.ReadKey(); }
                        else
                        {
                            Enemy enemy = _gameService.CreateEnemyForLocation(hero.CurrentLocationId);
                            if (enemy != null) { if (BattleLoop(hero, enemy)) hero.DungeonKills++; }
                            else { Console.WriteLine("Тут нікого немає."); Console.ReadKey(); }
                        }
                    }
                }
                else if (choice.ToUpper() == "Б" || choice.ToUpper() == "B")
                {
                    if (bossReady) StartBossFight(hero, location.Id);
                    else { Console.WriteLine("Рано ще."); Console.ReadKey(); }
                }
                else if (choice == "2") { hero.DungeonKills = 0; TravelMenu(hero); }
                else if (choice == "3")
                {
                    if (location.IsSafeZone)
                    {
                        hero.Heal(hero.MaxHp);
                        hero.RestoreMana();
                        Console.WriteLine("Сили відновлено.");
                    }
                    else Console.WriteLine("Тут небезпечно!");
                    Console.ReadKey();
                }
                else if (choice == "0") inGame = false;
            }
        }

        private void StartBossFight(Hero hero, int mapId)
        {
            Enemy boss = null;
            if (mapId == 9)
            {
                boss = new Enemy("КОРОЛЬ ГОБЛІНІВ", 1200, 70, 800, 200);
                boss.Spells.Add(new Spell("Брудна Бомба", 40, 80, false, new Effect("Отрута", EffectType.Poison, 3, 10)));
                boss.Spells.Add(new Spell("Королівський Наказ", 50, 0, false, new Effect("Оглушення", EffectType.Stun, 1, 0)));
                boss.LootTable.Add(new LootDrop(new Item("Корона Гобліна", ItemType.Armor, 15), 10));
                boss.LootTable.Add(new LootDrop(new Item("Королівська Булава", ItemType.Weapon, 25), 10));
            }
            if (mapId == 10)
            {
                boss = new Enemy("ОРК ВОЖДЬ", 2000, 110, 1000, 0);
                boss.Spells.Add(new Spell("Землетрус", 60, 100, false, new Effect("Ранення", EffectType.Stun, 1, 150)));
                boss.LootTable.Add(new LootDrop(new Item("Накидка Вождя Орків", ItemType.Armor, 100), 10));
                boss.LootTable.Add(new LootDrop(new Item("Молот Вождя Орків", ItemType.Weapon, 50), 10));
            }
            if (mapId == 11)
            {
                boss = new Enemy("ТЕМНИЙ ЛИЦАР", 1500, 100, 900, 500);
                boss.Spells.Add(new Spell("Темний Удар", 70, 120, false, new Effect("Прокляття Нежиті", EffectType.Poison, 3, 100)));
                boss.Spells.Add(new Spell("Кривава Завіса", 100, 0, false, new Effect("Відтік Життя", EffectType.Burn, 3, 150)));
                boss.LootTable.Add(new LootDrop(new Item("Броня Темного Лицаря", ItemType.Armor, 200), 10));
                boss.LootTable.Add(new LootDrop(new Item("Дворучний Меч Смерті", ItemType.Weapon, 150), 10));
            }

            if (boss != null)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nПЕРЕД ВАМИ {boss.Name}!");
                Console.ResetColor();
                Console.ReadKey();
                if (BattleLoop(hero, boss))
                {
                    Console.WriteLine("Дандж зачищено! Прогрес скинуто.");
                    hero.DungeonKills = 0;
                    Console.ReadKey();
                }
            }
        }

        private bool BattleLoop(Hero hero, Enemy enemy)
        {
            string lastRoundLog = "";
            while (!hero.IsDead && !enemy.IsDead)
            {
                Console.Clear();
                Console.WriteLine($"!!! БІЙ !!! {enemy.Name} (HP: {enemy.MaxHp})");
                Console.WriteLine($"\nВИ: {hero.CurrentHp}/{hero.MaxHp} HP | {hero.CurrentMana}/{hero.MaxMana} MP | Броня: {(hero.EquippedArmor?.Value ?? 0)}");
                Console.WriteLine($"ВОРОГ: {enemy.CurrentHp} HP");
                if (hero.ActiveEffects.Any()) Console.WriteLine($"Ефекти на вас: {string.Join(", ", hero.ActiveEffects.Select(e => e.Name))}");
                if (!string.IsNullOrEmpty(lastRoundLog))
                {
                    Console.WriteLine("\n--- ПОДІЇ ---");
                    Console.WriteLine(lastRoundLog);
                    Console.WriteLine("-------------");
                }
                Console.WriteLine("1. Атака");
                Console.WriteLine("2. Магія");
                Console.WriteLine("3. ІНВЕНТАР (Зброя/Зілля)");

                string choice = Console.ReadLine();
                string action = "";

                if (choice == "1") action = "1";
                else if (choice == "2")
                {
                    Console.WriteLine("\n--- Книга Заклять ---");
                    for (int i = 0; i < hero.Spells.Count; i++) Console.WriteLine($"{i + 1}. {hero.Spells[i].Name} ({hero.Spells[i].ManaCost} MP) -> {hero.Spells[i].InstantDamage}");
                    Console.WriteLine("0. Скасувати");
                    Console.Write("Вибір: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= hero.Spells.Count) action = $"MAGIC:{idx - 1}";
                    else continue;
                }
                else if (choice == "3")
                {
                    if (OpenInventory(hero)) action = "WAIT";
                    else continue;
                }
                else continue;

                lastRoundLog = _gameService.ProcessRound(hero, enemy, action);
            }

            if (hero.IsDead)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nВи програли... Вас евакуйовано в місто.");
                Console.ResetColor();
                hero.CurrentLocationId = 1;
                hero.DungeonKills = 0;
                hero.Heal(hero.MaxHp);
                hero.RestoreMana();
                _gameService.SaveResult(_currentUser, $"Поразка від {enemy.Name}");
                Console.ReadKey();
                return false;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nПЕРЕМОГА! Ви знищили {enemy.Name}!");
                string lvlMsg = hero.GainExperience(enemy.XpReward);
                Console.WriteLine($"+{enemy.XpReward} XP. {lvlMsg}");
                Item loot = _gameService.GenerateLoot(enemy);
                if (loot != null)
                {
                    hero.Inventory.Add(loot);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"ЛУТ: Отримано {loot.Name}!");
                }
                Console.ResetColor();
                _gameService.SaveResult(_currentUser, $"Перемога над {enemy.Name}");
                Console.ReadKey();
                return true;
            }
        }

        private void TravelMenu(Hero hero)
        {
            Console.Clear();
            Console.WriteLine("Куди йдемо?");
            var locations = _gameService.GetAllLocations();
            foreach (var loc in locations)
            {
                string safeTag = loc.IsSafeZone ? "[Безпечно]" : "[Бій]";
                Console.WriteLine($"{loc.Id}. {loc.Name} {safeTag}");
            }
            Console.Write("Номер: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                Console.WriteLine(_gameService.MoveHero(hero, id));
            Console.ReadKey();
        }

        private bool OpenInventory(Hero hero)
        {
            Console.Clear();
            Console.WriteLine("--- ІНВЕНТАР ---");
            Console.WriteLine($"В руках: {hero.EquippedWeapon?.Name ?? "Нічого"}");
            Console.WriteLine($"На тілі: {hero.EquippedArmor?.Name ?? "Нічого"}");
            Console.WriteLine("----------------");
            if (!hero.Inventory.Any()) { Console.WriteLine("Пусто."); Console.ReadKey(); return false; }
            for (int i = 0; i < hero.Inventory.Count; i++) Console.WriteLine($"{i + 1}. {hero.Inventory[i].Name} [{hero.Inventory[i].Type}] Val: {hero.Inventory[i].Value}");
            Console.WriteLine("0. Назад");
            Console.Write("Виберіть предмет: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= hero.Inventory.Count)
            {
                Item selected = hero.Inventory[idx - 1];
                if (selected.Type == ItemType.Potion) Console.WriteLine(hero.UsePotion(selected));
                else Console.WriteLine(hero.EquipItem(selected));
                Console.ReadKey();
                return true;
            }
            return false;
        }
    }
}