using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;

namespace GameBattleSystem.Tests
{
    /// <summary>Unit tests for the Character class and its subclasses (Knight, Archer, Mage).</summary>
    [TestClass]
    public class TestFixture_CharacterTests
    {
        [TestMethod]
        public void Constructor_NegativeHealth_ThrowsInvalidCharacterException()
        {
            // Arrange + Act + Assert (invalid data)
            Assert.ThrowsExactly<InvalidCharacterException>(() => new Knight(1, "Arthur", -5, 18, 10));
        }

        [TestMethod]
        public void Constructor_EmptyName_ThrowsInvalidCharacterException()
        {
            Assert.ThrowsExactly<InvalidCharacterException>(() => new Archer(1, "   ", 90, 22, 5));
        }

        [TestMethod]
        public void AttackTarget_NormalAttack_ReducesHealthByAttackMinusDefence()
        {
            // Arrange
            Character attacker = new Archer(1, "Legolas", 90, 22, 5);
            Character target = new Knight(2, "Arthur", 120, 18, 10);

            // Act
            int damage = attacker.AttackTarget(target);

            // Assert: 22 attack - 10 defence = 12
            Assert.AreEqual(12, damage);
            Assert.AreEqual(108, target.Health);
        }

        [TestMethod]
        public void CalculateDamage_DefenceHigherThanAttack_ReturnsMinimumOfOne()
        {
            Character weak = new Mage(1, "Merlin", 80, 5, 3);
            Character tank = new Knight(2, "Lancelot", 130, 16, 50);

            Assert.AreEqual(1, weak.CalculateDamage(tank));
        }

        [TestMethod]
        public void TakeDamage_DamageGreaterThanHealth_HealthStopsAtZero()
        {
            Character knight = new Knight(1, "Arthur", 20, 18, 10);

            knight.TakeDamage(500);

            Assert.AreEqual(0, knight.Health);
            Assert.IsFalse(knight.IsAlive);
        }

        [TestMethod]
        public void TakeDamage_WhenDefending_HalvesDamageAndEndsDefending()
        {
            Character knight = new Knight(1, "Arthur", 120, 18, 10);
            knight.Defend();

            int taken = knight.TakeDamage(20);

            Assert.AreEqual(10, taken);
            Assert.AreEqual(110, knight.Health);
            Assert.IsFalse(knight.IsDefending);
        }

        [TestMethod]
        public void UseSpecialAbility_KnightShieldBash_DealsMoreThanNormalAttack()
        {
            Character knight = new Knight(1, "Arthur", 120, 18, 10);
            Character normalTarget = new Archer(2, "Legolas", 90, 22, 5);
            Character bashTarget = new Archer(3, "Robin", 90, 22, 5);

            int normalDamage = knight.AttackTarget(normalTarget);
            knight.UseSpecialAbility(bashTarget);
            int bashDamage = bashTarget.MaxHealth - bashTarget.Health;

            Assert.IsGreaterThan(normalDamage, bashDamage);
            Assert.AreEqual(21, bashDamage); // (18 - 5) + 8 bonus
        }

        [TestMethod]
        public void UseSpecialAbility_ArcherPowerShot_DealsDoubleAttackMinusDefence()
        {
            Character archer = new Archer(1, "Legolas", 90, 22, 5);
            Character target = new Knight(2, "Arthur", 120, 18, 10);

            archer.UseSpecialAbility(target);

            Assert.AreEqual(120 - 34, target.Health); // (22 * 2) - 10 = 34
        }

        [TestMethod]
        public void UseSpecialAbility_MageHeal_RestoresHealthButNotAboveMaximum()
        {
            Character mage = new Mage(1, "Merlin", 80, 20, 3);
            Character enemy = new Knight(2, "Arthur", 120, 18, 10);
            mage.TakeDamage(10); // health 70

            mage.UseSpecialAbility(enemy);

            Assert.AreEqual(80, mage.Health); // 70 + 25 would be 95, capped at 80
        }

        [TestMethod]
        public void Heal_AlreadyAtFullHealth_RestoresZero()
        {
            Character mage = new Mage(1, "Merlin", 80, 20, 3);

            int restored = mage.Heal(25);

            Assert.AreEqual(0, restored);
            Assert.AreEqual(80, mage.Health);
        }

        [TestMethod]
        public void CompareTo_LowerIdComesFirst_ReturnsNegative()
        {
            Character first = new Knight(1, "Arthur", 120, 18, 10);
            Character second = new Knight(2, "Lancelot", 130, 16, 12);

            Assert.IsLessThan(0, first.CompareTo(second));
        }
    }
}
