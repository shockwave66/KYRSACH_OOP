using System.Collections.Generic;

namespace KYRSACH_OOP.Domain
{
    public class Enemy : Character
    {
        public int XpReward { get; private set; }
        public List<LootDrop> LootTable { get; set; } = new List<LootDrop>();
        public Enemy(string name, int hp, int damage, int xpReward, int mana = 0)
            : base(name, hp, damage, mana)
        {
            XpReward = xpReward;
        }
    }
}