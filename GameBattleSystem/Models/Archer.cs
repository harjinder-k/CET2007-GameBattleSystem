namespace GameBattleSystem.Models
{
    /// <summary>Archer: special ability is Power Shot, which deals increased damage.</summary>
    public class Archer : Character
    {
        public Archer(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence)
        {
        }

        public override string Type
        {
            get { return "Archer"; }
        }

        public override string SpecialAbilityName
        {
            get { return "Power Shot"; }
        }

        /// <summary>Power Shot = double the attack value, minus the target's defence (minimum 1).</summary>
        public override string UseSpecialAbility(Character target)
        {
            int damage = (Attack * 2) - target.Defence;
            if (damage < 1)
            {
                damage = 1;
            }
            int dealt = target.TakeDamage(damage);
            return Name + " uses Power Shot on " + target.Name + " for " + dealt + " damage!";
        }
    }
}
