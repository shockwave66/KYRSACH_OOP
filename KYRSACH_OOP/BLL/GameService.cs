using KYRSACH_OOP.DAL;
using KYRSACH_OOP.Domain;
using KYRSACH_OOP.Entities;
using RpgGame.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KYRSACH_OOP.BLL
{
    public class GameService : IGameService
    {
        private readonly DbContext _db;
        private readonly ILocationRepository _locationRepo;

        public GameService(DbContext dbContext, ILocationRepository locationRepository)
        {
            _db = dbContext;
            _locationRepo = locationRepository;
        }

        public IEnumerable<LocationEntity> GetAllLocations()
        {
            return _locationRepo.GetAll();
        }

        public string MoveHero(Hero hero, int newLocationId)
        {
            var location = _db.GetLocation(newLocationId);
            if (location == null) return "Такої локації не існує.";
            hero.CurrentLocationId = newLocationId;
            return $"Ви прибули в: {location.Name}";
        }

        public LocationEntity GetCurrentLocation(Hero hero) => _db.GetLocation(hero.CurrentLocationId);

        public Enemy CreateEnemyForLocation(int locationId)
        {
            var location = _db.GetLocation(locationId);
            if (location.IsSafeZone || !location.EnemyChances.Any()) return null;

            int totalWeight = location.EnemyChances.Values.Sum();
            Random rnd = new Random();
            int randomValue = rnd.Next(1, totalWeight + 1);
            string selectedEnemyType = "";

            foreach (var enemyPair in location.EnemyChances)
            {
                randomValue -= enemyPair.Value;
                if (randomValue <= 0) { selectedEnemyType = enemyPair.Key; break; }
            }

            switch (selectedEnemyType)
            {
                case "Wolf":
                    var wolf = new Enemy("Вовк", rnd.Next(150, 180), rnd.Next(12, 18), 40);
                    wolf.LootTable.Add(new LootDrop(new Item("Вовча шкура", ItemType.Armor, 5), 10));
                    wolf.LootTable.Add(new LootDrop(new Item("Вовче ікло", ItemType.Weapon, 8), 5));
                    return wolf;
                case "Bear":
                    var bear = new Enemy("Ведмідь", rnd.Next(380, 450), rnd.Next(25, 40), 100);
                    bear.LootTable.Add(new LootDrop(new Item("Ведмежа шкура", ItemType.Armor, 10), 10));
                    return bear;
                case "Forest Spirit":
                    var spirit = new Enemy("Дух Лісу", rnd.Next(500, 600), rnd.Next(20, 30), 140, 200);
                    spirit.Spells.Add(new Spell("Коріння", 30, 40, false, new Effect("Оглушення", EffectType.Stun, 1, 0)));
                    spirit.LootTable.Add(new LootDrop(new Item("Есенція лісу", ItemType.Potion, 50), 5));
                    return spirit;
                case "Snake":
                    var snake = new Enemy("Змія", rnd.Next(40, 55), rnd.Next(8, 12), 15);
                    snake.Spells.Add(new Spell("Отруйний Укус", 0, 10, false, new Effect("Отрута", EffectType.Poison, 3, 5)));
                    return snake;
                case "Hermit":
                    var hermit = new Enemy("Відлюдник", rnd.Next(250, 300), rnd.Next(30, 45), 80, 100);
                    hermit.Spells.Add(new Spell("Вогняна куля", 20, 50, false, new Effect("Підпал", EffectType.Burn, 2, 10)));
                    hermit.LootTable.Add(new LootDrop(new Item("Посох Відлюдника", ItemType.Weapon, 20), 5));
                    return hermit;
                case "Skeleton":
                    var skel = new Enemy("Скелет", rnd.Next(140, 170), rnd.Next(15, 20), 45);
                    skel.LootTable.Add(new LootDrop(new Item("Зламана кістка", ItemType.Weapon, 10), 15));
                    return skel;
                case "Armored Skeleton":
                    var armSkel = new Enemy("Броньований Скелет", rnd.Next(350, 400), rnd.Next(18, 25), 90);
                    armSkel.LootTable.Add(new LootDrop(new Item("Іржавий шолом", ItemType.Armor, 15), 8));
                    return armSkel;
                case "Skeleton Archer":
                    return new Enemy("Скелет Лучник", rnd.Next(100, 130), rnd.Next(25, 35), 50);
                case "Lich":
                    var lich = new Enemy("Ліч", rnd.Next(1500, 1800), rnd.Next(80, 110), 600, 500);
                    lich.Spells.Add(new Spell("Крижаний Шип", 40, 100, false, new Effect("Заморозка", EffectType.Stun, 1, 0)));
                    lich.Spells.Add(new Spell("Тління", 30, 50, false, new Effect("Прокляття", EffectType.Poison, 5, 20)));
                    lich.LootTable.Add(new LootDrop(new Item("Череп Ліча", ItemType.Weapon, 40), 5));
                    lich.LootTable.Add(new LootDrop(new Item("Еліксир Мани", ItemType.Potion, 100), 10));
                    return lich;
                case "Zombie":
                    return new Enemy("Зомбі", rnd.Next(180, 220), rnd.Next(10, 15), 35);
                case "Minotaur":
                    var mino = new Enemy("Мінотавр", 1000, rnd.Next(50, 75), 300);
                    mino.LootTable.Add(new LootDrop(new Item("Сокира Мінотавра", ItemType.Weapon, 50), 5));
                    return mino;
                case "Golem":
                    var golem = new Enemy("Голем", 2500, rnd.Next(40, 60), 500);
                    golem.LootTable.Add(new LootDrop(new Item("Кам'яне Серце", ItemType.Armor, 40), 5));
                    return golem;
                case "Dark Knight":
                    var dk = new Enemy("Прислужник Золотого Дракона", 3000, rnd.Next(100, 140), 1200, 400);
                    dk.Spells.Add(new Spell("Темний Удар", 60, 180));
                    dk.LootTable.Add(new LootDrop(new Item("Темний Клинок", ItemType.Weapon, 80), 10));
                    return dk;
                case "Bandit Thief":
                    var thief = new Enemy("Бандит Злодій", rnd.Next(150, 190), rnd.Next(18, 25), 55);
                    thief.LootTable.Add(new LootDrop(new Item("Заточка", ItemType.Weapon, 15), 10));
                    thief.LootTable.Add(new LootDrop(new Item("Мале зілля", ItemType.Potion, 30), 15));
                    return thief;
                case "Bandit Fighter":
                    return new Enemy("Бандит Вбивця", rnd.Next(400, 480), rnd.Next(30, 45), 120);
                case "Bandit Leader":
                    var leader = new Enemy("Лідер Бандитів", 900, rnd.Next(60, 90), 280);
                    leader.LootTable.Add(new LootDrop(new Item("Довгий Меч", ItemType.Weapon, 35), 10));
                    return leader;
                case "Black Wizard":
                    var bWiz = new Enemy("Чорний Маг", 750, rnd.Next(90, 120), 300, 300);
                    bWiz.Spells.Add(new Spell("Темна Блискавка", 50, 150));
                    bWiz.LootTable.Add(new LootDrop(new Item("Книга Магії", ItemType.Weapon, 30), 5));
                    return bWiz;
                case "Orc Grunt":
                    return new Enemy("Орк Солдат", rnd.Next(350, 420), rnd.Next(22, 35), 90);
                case "Orc Brute":
                    var orcBrute = new Enemy("Орк Брут", rnd.Next(700, 850), rnd.Next(45, 60), 200);
                    orcBrute.LootTable.Add(new LootDrop(new Item("Важка Броня", ItemType.Armor, 25), 5));
                    return orcBrute;
                case "Orc Shaman":
                    var orcShaman = new Enemy("Орк Шаман", rnd.Next(500, 600), rnd.Next(40, 70), 180, 150);
                    orcShaman.Spells.Add(new Spell("Бойовий Клич", 20, 50, true));
                    orcShaman.LootTable.Add(new LootDrop(new Item("Амулет Орка", ItemType.Armor, 10), 8));
                    return orcShaman;
                case "Goblin Worker":
                    return new Enemy("Гоблін Робочий", rnd.Next(70, 90), rnd.Next(6, 10), 20);
                case "Goblin Warrior":
                    var gobWar = new Enemy("Гоблін Воїн", rnd.Next(160, 200), rnd.Next(15, 22), 50);
                    gobWar.LootTable.Add(new LootDrop(new Item("Кривий Ніж", ItemType.Weapon, 12), 10));
                    return gobWar;
                case "Goblin Shaman":
                    var gobShaman = new Enemy("Гоблін Шаман", rnd.Next(140, 180), rnd.Next(20, 40), 60, 80);
                    gobShaman.Spells.Add(new Spell("Вогняна іскра", 15, 40, false, new Effect("Підпал", EffectType.Burn, 2, 5)));
                    return gobShaman;
                case "Green Slime":
                    return new Enemy("Зелений Слайм", rnd.Next(45, 60), rnd.Next(4, 7), 10);
                case "Blue Slime":
                    return new Enemy("Синій Слайм", rnd.Next(60, 80), rnd.Next(5, 9), 15);
                case "Magic Slime":
                    var magSlime = new Enemy("Магічний Слайм", rnd.Next(150, 250), rnd.Next(10, 30), 100, 100);
                    magSlime.Spells.Add(new Spell("Арканний Вибух", 20, 60));
                    magSlime.LootTable.Add(new LootDrop(new Item("Слиз Мани", ItemType.Potion, 40), 20));
                    return magSlime;
                case "Evil Slime":
                    return new Enemy("Злий Слайм", rnd.Next(100, 130), rnd.Next(10, 15), 30);
                case "Earth Dragon":
                    var ed = new Enemy("Земляний Дракон", 5000, rnd.Next(100, 150), 2000, 500);
                    ed.Spells.Add(new Spell("Землетрус", 60, 250, false, new Effect("Оглушення", EffectType.Stun, 1, 0)));
                    ed.LootTable.Add(new LootDrop(new Item("Луска Землі", ItemType.Armor, 80), 5));
                    return ed;
                case "Fire Dragon":
                    var fd = new Enemy("Вогняний Дракон", 4000, rnd.Next(180, 250), 2200, 500);
                    fd.Spells.Add(new Spell("Інферно", 70, 300, false, new Effect("Пекло", EffectType.Burn, 3, 50)));
                    fd.LootTable.Add(new LootDrop(new Item("Серце Дракона", ItemType.Weapon, 100), 5));
                    return fd;
                case "Hydra":
                    var hydra = new Enemy("Гідра", 6000, rnd.Next(80, 110), 2500, 0);
                    hydra.LootTable.Add(new LootDrop(new Item("Голова Гідри", ItemType.Armor, 70), 5));
                    return hydra;
                case "Frost Dragon":
                    var frd = new Enemy("Крижаний Дракон", 4500, rnd.Next(140, 180), 2100, 500);
                    frd.Spells.Add(new Spell("Абсолютний Нуль", 60, 200, false, new Effect("Заморозка", EffectType.Stun, 2, 0)));
                    frd.LootTable.Add(new LootDrop(new Item("Крижаний Шип", ItemType.Weapon, 120), 5));
                    return frd;
                default: return new Enemy("Тінь", 30, rnd.Next(3, 6), 5);
            }
        }

        public string HeroCastSpell(Hero hero, Enemy enemy, int spellIndex)
        {
            if (spellIndex < 0 || spellIndex >= hero.Spells.Count) return "Невірний вибір.";
            Spell spell = hero.Spells[spellIndex];
            if (hero.CurrentMana < spell.ManaCost) return "Недостатньо мани!";
            hero.CurrentMana -= spell.ManaCost;

            if (spell.IsHeal)
            {
                hero.Heal(spell.InstantDamage);
                if (spell.SpellEffect != null) hero.ActiveEffects.Add(new Effect(spell.SpellEffect.Name, spell.SpellEffect.Type, spell.SpellEffect.Duration, spell.SpellEffect.Power));
                return $"Ви використали {spell.Name} (+{spell.InstantDamage} HP).";
            }
            else
            {
                enemy.TakeDamage(spell.InstantDamage);
                string effMsg = "";
                if (spell.SpellEffect != null)
                {
                    enemy.ActiveEffects.Add(new Effect(spell.SpellEffect.Name, spell.SpellEffect.Type, spell.SpellEffect.Duration, spell.SpellEffect.Power));
                    effMsg = $" Накладено: {spell.SpellEffect.Name}!";
                }
                return $"Ви кастуєте {spell.Name}! Урон: {spell.InstantDamage}.{effMsg}";
            }
        }

        public string ProcessRound(Hero hero, Enemy enemy, string action)
        {
            string log = "";
            log += hero.ApplyEffects();
            log += enemy.ApplyEffects();

            if (hero.IsDead || enemy.IsDead) return log + (enemy.IsDead ? $"\n{enemy.Name} помирає від ефектів!" : "");

            if (hero.IsStunned())
            {
                log += "\n[ГРАВЕЦЬ] Ви оглушені і пропускаєте хід!\n";
            }
            else
            {
                if (action == "WAIT") log += "\n[ГРАВЕЦЬ] Ви використали час на спорядження...\n";
                else if (action == "1")
                {
                    int dmg = hero.Attack(enemy);
                    log += $"\n[ГРАВЕЦЬ] Ви вдарили {enemy.Name} на {dmg} урону.\n";
                }
                else if (action.StartsWith("MAGIC:"))
                {
                    int spellIndex = int.Parse(action.Split(':')[1]);
                    string spellResult = HeroCastSpell(hero, enemy, spellIndex);
                    if (spellResult.Contains("Недостатньо мани")) return spellResult;
                    log += $"\n[ГРАВЕЦЬ] {spellResult}\n";
                }
            }

            if (enemy.IsDead) return log + $"\n{enemy.Name} переможений!";

            if (enemy.IsStunned())
            {
                log += $"[ВОРОГ] {enemy.Name} оглушений і пропускає хід!\n";
            }
            else
            {
                Random rnd = new Random();
                bool canCast = enemy.Spells.Any() && enemy.CurrentMana >= 10;
                bool wantCast = rnd.Next(0, 100) < 30;

                if (canCast && wantCast)
                {
                    Spell enemySpell = enemy.Spells[rnd.Next(enemy.Spells.Count)];
                    if (enemy.CurrentMana >= enemySpell.ManaCost)
                    {
                        enemy.CurrentMana -= enemySpell.ManaCost;
                        if (enemySpell.IsHeal)
                        {
                            enemy.Heal(enemySpell.InstantDamage);
                            log += $"[ВОРОГ] {enemy.Name} лікується {enemySpell.Name} (+{enemySpell.InstantDamage}).";
                        }
                        else
                        {
                            hero.TakeDamage(enemySpell.InstantDamage);
                            if (enemySpell.SpellEffect != null) hero.ActiveEffects.Add(new Effect(enemySpell.SpellEffect.Name, enemySpell.SpellEffect.Type, enemySpell.SpellEffect.Duration, enemySpell.SpellEffect.Power));
                            log += $"[ВОРОГ] {enemy.Name} кастує {enemySpell.Name}! Ви втратили {enemySpell.InstantDamage} HP.";
                        }
                    }
                    else
                    {
                        int dmg = enemy.Attack(hero);
                        log += $"[ВОРОГ] {enemy.Name} (немає мани) б'є вас на {dmg} урону.";
                    }
                }
                else
                {
                    int enemyDmg = enemy.Attack(hero);
                    log += $"[ВОРОГ] {enemy.Name} вдарив вас на {enemyDmg} урону.";
                }
            }
            return log;
        }

        public Item GenerateLoot(Enemy enemy)
        {
            Random rnd = new Random();
            if (!enemy.LootTable.Any() || rnd.Next(0, 100) > 40) return null;
            int totalWeight = enemy.LootTable.Sum(x => x.Weight);
            int randomValue = rnd.Next(1, totalWeight + 1);
            foreach (var drop in enemy.LootTable)
            {
                randomValue -= drop.Weight;
                if (randomValue <= 0) return new Item(drop.Item.Name, drop.Item.Type, drop.Item.Value);
            }
            return null;
        }

        public void SaveResult(UserEntity user, string result)
        {
            user.History.Add($"{DateTime.Now}: {result}");
            if (result.Contains("Перемога")) user.Rating += 10;
        }

        public string PrayAtChurch(Hero hero)
        {
            string log = "Ви стаєте на коліна перед вівтарем...\n";
            bool learnedSomething = false;

            if (hero.Level >= 5 && !hero.Spells.Exists(s => s.Name == "Крижана Стріла"))
            {
                hero.Spells.Add(new Spell("Крижана Стріла", 30, 40, false, new Effect("Заморозка", EffectType.Stun, 1, 0)));
                log += ">> Вивчено: [Крижана Стріла] (Заморожує ворога)!\n";
                learnedSomething = true;
            }
            if (hero.Level >= 10 && !hero.Spells.Exists(s => s.Name == "Благословення"))
            {
                hero.Spells.Add(new Spell("Благословення", 50, 60, true, new Effect("Регенерація", EffectType.Regen, 4, 10)));
                log += ">> Вивчено: [Благословення] (Потужне лікування)!\n";
                learnedSomething = true;
            }
            if (hero.Level >= 15 && !hero.Spells.Exists(s => s.Name == "Отруйна Хмара"))
            {
                hero.Spells.Add(new Spell("Отруйна Хмара", 60, 50, false, new Effect("Смертельна Отрута", EffectType.Poison, 5, 20)));
                log += ">> Вивчено: [Отруйна Хмара] (Сильна отрута на 5 ходів)!\n";
                learnedSomething = true;
            }
            if (hero.Level >= 20 && !hero.Spells.Exists(s => s.Name == "Метеорит"))
            {
                hero.Spells.Add(new Spell("Метеорит", 100, 300, false, new Effect("Підпал", EffectType.Burn, 3, 50)));
                log += ">> Вивчено: [Метеорит] (Смертельна магія вогню)!\n";
                learnedSomething = true;
            }

            if (!learnedSomething)
            {
                log += "Монах каже: 'Ти ще не готовий до нових знань. Приходь, коли станеш сильнішим (кожні 5 рівнів).'";
            }
            else
            {
                hero.RestoreMana();
                log += "Ваш дух зміцнів, а мана відновилась.";
            }
            return log;
        }
    }
}