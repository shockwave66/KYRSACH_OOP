using System;
using System.Collections.Generic;

namespace KYRSACH_OOP.Domain
{
    public abstract class Character : BaseDomainEntity
    {
        public string Name { get; protected set; }
        public int MaxHp { get; protected set; }
        public int Damage { get; protected set; }
        public int MaxMana { get; protected set; }
        private int _currentMana;
        public int CurrentMana
        {
            get => _currentMana;
            set => _currentMana = Math.Clamp(value, 0, MaxMana);
        }
        private int _currentHp;
        public int CurrentHp
        {
            get => _currentHp;
            set => _currentHp = Math.Clamp(value, 0, MaxHp);
        }
        public bool IsDead => CurrentHp <= 0;
        public List<Spell> Spells { get; set; } = new List<Spell>();
        public List<Effect> ActiveEffects { get; set; } = new List<Effect>();

        protected Character(string name, int maxHp, int damage, int maxMana)
        {
            Name = name;
            MaxHp = maxHp;
            CurrentHp = maxHp;
            Damage = damage;
            MaxMana = maxMana;
            CurrentMana = maxMana;
        }

        public string ApplyEffects()
        {
            string log = "";
            for (int i = ActiveEffects.Count - 1; i >= 0; i--)
            {
                var effect = ActiveEffects[i];
                switch (effect.Type)
                {
                    case EffectType.Burn:
                    case EffectType.Poison:
                        CurrentHp -= effect.Power;
                        log += $"[{Name}] втрачає {effect.Power} HP від {effect.Name}. ";
                        break;
                    case EffectType.Regen:
                        CurrentHp += effect.Power;
                        log += $"[{Name}] відновлює {effect.Power} HP від {effect.Name}. ";
                        break;
                }
                effect.Duration--;
                if (effect.Duration <= 0)
                {
                    log += $"(Ефект {effect.Name} закінчився). ";
                    ActiveEffects.RemoveAt(i);
                }
            }
            return log;
        }

        public bool IsStunned() => ActiveEffects.Exists(e => e.Type == EffectType.Stun);

        public virtual int Attack(Character target)
        {
            Random _rnd = new Random();
            int spread = (int)(Damage * 0.2);
            if (spread < 1) spread = 1;
            int actualDamage = _rnd.Next(Damage - spread, Damage + spread + 1);
            target.TakeDamage(actualDamage);
            return actualDamage;
        }

        public virtual void TakeDamage(int damage)
        {
            CurrentHp -= damage;
        }

        public void Heal(int amount) => CurrentHp += amount;
    }
}