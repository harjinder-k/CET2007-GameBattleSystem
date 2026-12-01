namespace GameBattleSystem.Models
{
    /// <summary>Knight: special ability is Shield Bash, which deals additional damage.</summary>
    public class Knight : Character
    {
        private const int ShieldBashBonus = 8;

        public Knight(int id, string name, int health, int attack, int defence)
            : base(id, name, health, attack, defence)
        {
        }

        public override string Type
        {
            get { return "Knight"; }
        }

        public override string SpecialAbilityName
        {
            get { return "Shield Bash"; }
        }

        /// <summary>Shield Bash = normal damage + 8 additional damage.</summary>
        public override string UseSpecialAbility(Character target)
        {
            int damage = CalculateDamage(target) + ShieldBashBonus;
            int dealt = target.TakeDamage(damage);
            return Name + " uses Shield Bash on " + target.Name + " for " + dealt + " damage!";
        }
    }
}
