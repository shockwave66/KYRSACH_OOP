namespace KYRSACH_OOP.Domain
{
    public enum EffectType
    {
        Burn,
        Poison,
        Stun,
        Regen
    }

    public class Effect
    {
        public string Name { get; set; }
        public EffectType Type { get; set; }
        public int Duration { get; set; }
        public int Power { get; set; }

        public Effect(string name, EffectType type, int duration, int power)
        {
            Name = name;
            Type = type;
            Duration = duration;
            Power = power;
        }
    }
}