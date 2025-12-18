using KYRSACH_OOP.Entities;
using System.Collections.Generic;
using System.Linq;

namespace RpgGame.DAL
{
    public class DbContext
    {
        public List<UserEntity> Users { get; set; }
        public List<LocationEntity> Locations { get; set; }

        public DbContext()
        {
            Users = new List<UserEntity>();
            Locations = new List<LocationEntity>();

            SeedData();
        }

        public LocationEntity GetLocation(int id)
        {
            return Locations.FirstOrDefault(x => x.Id == id);
        }

        private void SeedData()
        {
            // --- ІНІЦІАЛІЗАЦІЯ КОРИСТУВАЧІВ ---
            Users.Add(new UserEntity { Id = 1, Login = "admin", Password = "123", Rating = 0 });

            // --- ІНІЦІАЛІЗАЦІЯ МАПИ (з використанням LocationEntity) ---

            // Міста 
            var town = new LocationEntity { Id = 1, Name = "Місто Героїв", Description = "Безпечне місце. Тут можна відпочити.", IsSafeZone = true };
            var town1 = new LocationEntity { Id = 2, Name = "Криптос", Description = "Безпечне місце. Тут можна відпочити.", IsSafeZone = true };
            var town2 = new LocationEntity { Id = 3, Name = "Ельдорадо", Description = "Безпечне місце. Тут можна відпочити.", IsSafeZone = true };
            var town3 = new LocationEntity { Id = 4, Name = "Ельдорія", Description = "Безпечне місце. Тут можна відпочити.", IsSafeZone = true };

            //Галявина
            var glade = new LocationEntity { Id = 5, Name = "Галявина", Description = "Тиха галявина біля лісу.", IsSafeZone = false };
            glade.EnemyChances.Add("Green Slime", 10);
            glade.EnemyChances.Add("Blue Slime", 8);
            glade.EnemyChances.Add("Magic Slime", 1);
            glade.EnemyChances.Add("Evil Slime", 4);
            glade.EnemyChances.Add("Snake", 7);
            glade.EnemyChances.Add("Goblin Worker", 5);
            glade.EnemyChances.Add("Forest Spirit", 1);

            // Ліси
            var forest = new LocationEntity { Id = 6, Name = "Передміський Ліс", Description = "На перший погляд, звичайний ліс.", IsSafeZone = false };
            forest.EnemyChances.Add("Snake", 8);
            forest.EnemyChances.Add("Green Slime", 8);
            forest.EnemyChances.Add("Blue Slime", 6);
            forest.EnemyChances.Add("Evil Slime", 5);
            forest.EnemyChances.Add("Goblin Worker", 6);
            forest.EnemyChances.Add("Bandit Thief", 4);
            forest.EnemyChances.Add("Bear", 3);
            forest.EnemyChances.Add("Hermit", 1);
            forest.EnemyChances.Add("Magic Slime", 2);

            var forest1 = new LocationEntity { Id = 7, Name = "Темний Ліс", Description = "Ліс, де страшно перебувати.", IsSafeZone = false };
            forest1.EnemyChances.Add("Zombie", 9);
            forest1.EnemyChances.Add("Skeleton", 8);
            forest1.EnemyChances.Add("Armored Skeleton", 5);
            forest1.EnemyChances.Add("Evil Slime", 4);
            forest1.EnemyChances.Add("Forest Spirit", 2);
            forest1.EnemyChances.Add("Bandit Thief", 6);
            forest1.EnemyChances.Add("Orc Grunt", 5);
            forest1.EnemyChances.Add("Orc Brute", 2);
            forest1.EnemyChances.Add("Hermit", 3);
            forest1.EnemyChances.Add("Bandit Fighter", 3);

            var forest2 = new LocationEntity { Id = 8, Name = "Ліс Смерті", Description = "Ліс, де кров стине в жилах.", IsSafeZone = false };
            forest2.EnemyChances.Add("Armored Skeleton", 7);
            forest2.EnemyChances.Add("Skeleton Archer", 7);
            forest2.EnemyChances.Add("Lich", 4);
            forest2.EnemyChances.Add("Black Wizard", 6);
            forest2.EnemyChances.Add("Forest Spirit", 5);
            forest2.EnemyChances.Add("Orc Brute", 5);
            forest2.EnemyChances.Add("Minotaur", 3);
            forest2.EnemyChances.Add("Fire Dragon", 1);
            forest2.EnemyChances.Add("Earth Dragon", 1);

            // Печера
            var cave = new LocationEntity { Id = 9, Name = "Печера Гоблінів", Description = "Лігво, де панує хаос і запах гнилі.", IsSafeZone = false };
            cave.EnemyChances.Add("Goblin Worker", 10);
            cave.EnemyChances.Add("Goblin Warrior", 6);
            cave.EnemyChances.Add("Goblin Shaman", 4);

            var cave1 = new LocationEntity { Id = 10, Name = "Печера Орків", Description = "Темна печера, де живуть орки.", IsSafeZone = false };
            cave1.EnemyChances.Add("Orc Grunt", 8);
            cave1.EnemyChances.Add("Orc Brute", 5);
            cave1.EnemyChances.Add("Orc Shaman", 4);

            // Дандж
            var dungeon = new LocationEntity { Id = 11, Name = "Дандж Легенд", Description = "Місце, де живуть найсильніші вороги.", IsSafeZone = false };
            dungeon.EnemyChances.Add("Skeleton", 8);
            dungeon.EnemyChances.Add("Armored Skeleton", 7);
            dungeon.EnemyChances.Add("Skeleton Archer", 6);
            dungeon.EnemyChances.Add("Minotaur", 5);
            dungeon.EnemyChances.Add("Golem", 5);
            dungeon.EnemyChances.Add("Goblin Warrior", 6);
            dungeon.EnemyChances.Add("Goblin Shaman", 5);
            dungeon.EnemyChances.Add("Orc Grunt", 7);
            dungeon.EnemyChances.Add("Orc Brute", 6);
            dungeon.EnemyChances.Add("Orc Shaman", 4);
            dungeon.EnemyChances.Add("Evil Slime", 7);

            var dungeon1 = new LocationEntity { Id = 12, Name = "Храм Води", Description = "Храм, де є щось більше, ніж віра", IsSafeZone = false };

            var church = new LocationEntity { Id = 13, Name = "Церква Криптоса", Description = "Величний собор, де монахи навчають вищій магії.", IsSafeZone = true };

            var castle = new LocationEntity { Id = 14, Name = "Замок Жаху", Description = "Замок закритий горами, де проживає справжня легенда і кошмар", IsSafeZone = false };
            castle.EnemyChances.Add("Dark Knight", 1);

            Locations.AddRange(new List<LocationEntity>
            {
                town, town1, town2, town3, glade, forest, forest1, forest2,
                cave, cave1, dungeon, dungeon1, church, castle
            });
        }
    }
}