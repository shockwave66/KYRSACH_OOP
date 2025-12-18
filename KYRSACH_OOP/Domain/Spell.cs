namespace KYRSACH_OOP.Domain
{
    public class Spell
    {
        public string Name { get; set; }
        public int ManaCost { get; set; }
        public int InstantDamage { get; set; }
        public bool IsHeal { get; set; }
        public Effect SpellEffect { get; set; }

        public Spell(string name, int cost, int val, bool isHeal = false, Effect effect = null)
        {
            Name = name;
            ManaCost = cost;
            InstantDamage = val;
            IsHeal = isHeal;
            SpellEffect = effect;
        }
    }
}