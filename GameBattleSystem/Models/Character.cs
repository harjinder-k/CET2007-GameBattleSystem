using System;
using GameBattleSystem.Exceptions;

namespace GameBattleSystem.Models
{
    /// <summary>
    /// Abstract base class for every character (Weeks 1-3: classes, encapsulation, abstract classes).
    /// It holds the shared data (ID, name, health, attack, defence) and the shared battle behaviour.
    /// Each subclass must supply its own special ability (polymorphism).
    /// Implements IComparable so characters can be compared by ID (Week 8).
    /// </summary>
    public abstract class Character : IComparable<Character>
    {
        // Encapsulation: the data is private and can only be read through properties.
        private int id;
        private string name;
        private int health;
        private int maxHealth;
        private int attack;
        private int defence;
        private bool isDefending;

        /// <summary>
        /// Creates a character. Subclasses pass their values up using base(...) (Week 2).
        /// Invalid values cause an InvalidCharacterException (Week 4).
        /// </summary>
        protected Character(int id, string name, int health, int attack, int defence)
        {
            if (id <= 0)
            {
                throw new InvalidCharacterException("Character ID must be greater than 0.");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidCharacterException("Character name cannot be empty.");
            }
            if (health <= 0)
            {
                throw new InvalidCharacterException("Health must be greater than 0.");
            }
            if (attack < 0)
            {
                throw new InvalidCharacterException("Attack cannot be negative.");
            }
            if (defence < 0)
            {
                throw new InvalidCharacterException("Defence cannot be negative.");
            }

            this.id = id;
            this.name = name.Trim();
            this.health = health;
            this.maxHealth = health;
            this.attack = attack;
            this.defence = defence;
            this.isDefending = false;
        }

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
        }

        /// <summary>The character type, for example "Knight". Each subclass supplies its own value.</summary>
        public abstract string Type { get; }

        /// <summary>The name of the special ability, for example "Shield Bash".</summary>
        public abstract string SpecialAbilityName { get; }

        public int Health
        {
            get { return health; }
        }

        public int MaxHealth
        {
            get { return maxHealth; }
        }

        public int Attack
        {
            get { return attack; }
        }

        public int Defence
        {
            get { return defence; }
        }

        public bool IsDefending
        {
            get { return isDefending; }
        }

        public bool IsAlive
        {
            get { return health > 0; }
        }

        /// <summary>
        /// Performs this character's special ability. Every subclass overrides this method
        /// (abstract method = polymorphism). Returns a message describing what happened.
        /// </summary>
        public abstract string UseSpecialAbility(Character target);

        /// <summary>Normal damage = attack minus the target's defence, never less than 1.</summary>
        public int CalculateDamage(Character target)
        {
            int damage = attack - target.Defence;
            if (damage < 1)
            {
                damage = 1;
            }
            return damage;
        }

        /// <summary>A normal attack. Returns the damage that the target actually received.</summary>
        public int AttackTarget(Character target)
        {
            int damage = CalculateDamage(target);
            return target.TakeDamage(damage);
        }

        /// <summary>
        /// Reduces health. If the character is defending, the damage is halved (minimum 1)
        /// and the defending state ends, because defending only affects the next attack.
        /// Returns the damage that was really taken.
        /// </summary>
        public int TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be negative.");
            }

            if (isDefending)
            {
                damage = damage / 2;
                if (damage < 1)
                {
                    damage = 1;
                }
                isDefending = false;
            }

            health = health - damage;
            if (health < 0)
            {
                health = 0;
            }
            return damage;
        }

        /// <summary>Restores health but never above the maximum. Returns the amount restored.</summary>
        public int Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Heal amount cannot be negative.");
            }

            int before = health;
            health = health + amount;
            if (health > maxHealth)
            {
                health = maxHealth;
            }
            return health - before;
        }

        /// <summary>The defend action: the next attack against this character does less damage.</summary>
        public void Defend()
        {
            isDefending = true;
        }

        /// <summary>Compares characters by ID so that List.Sort and binary search work (Week 8).</summary>
        public int CompareTo(Character other)
        {
            return id.CompareTo(other.Id);
        }

        public override string ToString()
        {
            return string.Format("{0,-4}{1,-14}{2,-8}{3,7}{4,8}{5,9}   {6}",
                id, name, Type, health, attack, defence, SpecialAbilityName);
        }
    }
}
