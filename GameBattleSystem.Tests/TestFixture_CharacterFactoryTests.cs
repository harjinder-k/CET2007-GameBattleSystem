using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;

namespace GameBattleSystem.Tests
{
    /// <summary>Unit tests for the Factory pattern class.</summary>
    [TestClass]
    public class TestFixture_CharacterFactoryTests
    {
        [TestMethod]
        public void Create_KnightType_ReturnsKnightObject()
        {
            Character character = CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10);

            Assert.IsInstanceOfType<Knight>(character);
            Assert.AreEqual("Shield Bash", character.SpecialAbilityName);
        }

        [TestMethod]
        public void Create_TypeInDifferentCase_StillReturnsCorrectType()
        {
            Character character = CharacterFactory.Create("  mAgE ", 5, "Merlin", 80, 20, 3);

            Assert.IsInstanceOfType<Mage>(character);
        }

        [TestMethod]
        public void Create_UnknownType_ThrowsInvalidCharacterException()
        {
            Assert.ThrowsExactly<InvalidCharacterException>(() => CharacterFactory.Create("Wizard", 9, "Harry", 50, 10, 5));
        }

        [TestMethod]
        public void CreateBattleCopy_DamagedOriginal_ReturnsFullHealthCopy()
        {
            Character original = CharacterFactory.Create("Archer", 3, "Legolas", 90, 22, 5);
            original.TakeDamage(40);

            Character copy = CharacterFactory.CreateBattleCopy(original);

            Assert.AreEqual(90, copy.Health);
            Assert.AreEqual(original.Id, copy.Id);
            Assert.AreNotSame(original, copy);
        }
    }
}
