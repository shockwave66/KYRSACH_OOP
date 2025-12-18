using System;
using System.Collections.Generic;

namespace KYRSACH_OOP.Domain
{
    public class Hero : Character
    {
        public int Level { get; private set; } = 1;
        public int Experience { get; private set; } = 0;
        private int ExperienceToNextLevel => Level * 100;
        public int CurrentLocationId { get; set; } = 1;
        public int DungeonKills { get; set; } = 0;
        public List<Item> Inventory { get; set; } = new List<Item>();
        public Item EquippedWeapon { get; set; }
        public Item EquippedArmor { get; set; }

        public Hero(string name) : base(name, 100, 20, 100) { }

        public string GainExperience(int xp)
        {
            Experience += xp;
            string log = "";
            while (Experience >= ExperienceToNextLevel)
            {
                Experience -= ExperienceToNextLevel;
                Level++;
                MaxHp += 50;
                Damage += 5;
                MaxMana += 10;
                CurrentHp = MaxHp;
                CurrentMana = MaxMana;
                log += $"РІВЕНЬ ПІДНЯВСЯ! Ви досягли {Level} рівня! ";
            }
            return log;
        }

        public void RestoreMana() => CurrentMana = MaxMana;

        public string UsePotion(Item potion)
        {
            if (potion.Type != ItemType.Potion) return "Це не зілля!";
            Heal(potion.Value);
            Inventory.Remove(potion);
            return $"Ви використали {potion.Name} і відновили {potion.Value} HP.";
        }

        public string EquipItem(Item item)
        {
            if (item.Type == ItemType.Weapon)
            {
                if (EquippedWeapon != null) Inventory.Add(EquippedWeapon);
                EquippedWeapon = item;
            }
            else if (item.Type == ItemType.Armor)
            {
                if (EquippedArmor != null) Inventory.Add(EquippedArmor);
                EquippedArmor = item;
            }
            else
            {
                return "Цей предмет не можна екіпірувати.";
            }
            Inventory.Remove(item);
            return $"Ви екіпірували {item.Name}.";
        }

        public override int Attack(Character target)
        {
            int baseDamage = Damage + (EquippedWeapon?.Value ?? 0);
            Random _rnd = new Random();
            int spread = (int)(baseDamage * 0.2);
            if (spread < 1) spread = 1;
            int actualDamage = _rnd.Next(baseDamage - spread, baseDamage + spread + 1);
            target.TakeDamage(actualDamage);
            return actualDamage;
        }

        public override void TakeDamage(int damage)
        {
            int armor = EquippedArmor?.Value ?? 0;
            int finalDamage = Math.Max(1, damage - armor);
            CurrentHp -= finalDamage;
        }
    }
}