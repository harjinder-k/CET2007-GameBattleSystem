namespace GameBattleSystem.Models
{
    /// <summary>Mage: special ability is Heal, which restores health to the mage.</summary>
    public class Mage : Character
    {
        private const int HealAmount = 25;

        public Mage(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence)
        {
        }

        public override string Type
        {
            get { return "Mage"; }
        }

        public override string SpecialAbilityName
        {
            get { return "Heal"; }
        }

        /// <summary>Heal restores 25 health (never above maximum). The target parameter is not used.</summary>
        public override string UseSpecialAbility(Character target)
        {
            int restored = Heal(HealAmount);
            return Name + " uses Heal and restores " + restored + " health (HP " + Health + "/" + MaxHealth + ").";
        }
    }
}
