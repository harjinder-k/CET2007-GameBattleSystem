using System;
using System.Collections.Generic;
using System.IO;
using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;
using GameBattleSystem.Services;

namespace GameBattleSystem.Tests
{
    /// <summary>Tests for the CharacterManager (collection, persistence, search and enemy selection).</summary>
    [TestClass]
    public class TestFixture_CharacterManagerTests
    {
        private string tempFile;
        private CharacterManager manager;

        [TestInitialize]
        public void Setup()
        {
            tempFile = Path.Combine(Path.GetTempPath(), "gbs_chars_" + Guid.NewGuid() + ".json");
            manager = new CharacterManager(new JsonRepository<CharacterData>(tempFile));
            Logger.GetInstance().LogFilePath = Path.Combine(Path.GetTempPath(), "gbs_test_log_" + Guid.NewGuid() + ".txt");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void Add_DuplicateId_ThrowsInvalidCharacterException()
        {
            manager.Add(CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10));
            Character duplicate = CharacterFactory.Create("Mage", 1, "Merlin", 80, 20, 3);

            Assert.ThrowsExactly<InvalidCharacterException>(() => manager.Add(duplicate));
        }

        [TestMethod]
        public void SaveCharacters_ThenLoadCharacters_RestoresAllCharacters()
        {
            manager.LoadDefaultCharacters();
            manager.SaveCharacters();
            CharacterManager second = new CharacterManager(new JsonRepository<CharacterData>(tempFile));

            int skipped = second.LoadCharacters();

            Assert.AreEqual(0, skipped);
            Assert.AreEqual(6, second.Count);
            Assert.AreEqual("Legolas", second.FindById(3).Name);
            Assert.IsInstanceOfType<Archer>(second.FindById(3));
        }

        [TestMethod]
        public void LoadCharacters_FileContainsInvalidRecord_SkipsOnlyTheInvalidRecord()
        {
            string json = "[ { \"Id\": 1, \"Name\": \"Arthur\", \"Type\": \"Knight\", \"Health\": 120, \"Attack\": 18, \"Defence\": 10 },"
                        + "  { \"Id\": 2, \"Name\": \"Broken\", \"Type\": \"Knight\", \"Health\": -50, \"Attack\": 10, \"Defence\": 5 },"
                        + "  { \"Id\": 3, \"Name\": \"Alien\", \"Type\": \"Alien\", \"Health\": 50, \"Attack\": 10, \"Defence\": 5 } ]";
            File.WriteAllText(tempFile, json);

            int skipped = manager.LoadCharacters();

            Assert.AreEqual(2, skipped);
            Assert.AreEqual(1, manager.Count);
        }

        [TestMethod]
        public void FindById_ListSortedDifferently_StillFindsCharacter()
        {
            manager.LoadDefaultCharacters();
            manager.SortBy(SortCriteria.Attack, false); // storage order is no longer by ID

            Character found = manager.FindById(5);

            Assert.IsNotNull(found);
            Assert.AreEqual("Merlin", found.Name);
        }

        [TestMethod]
        public void FindByName_PartOfName_ReturnsMatchingCharacters()
        {
            manager.LoadDefaultCharacters();

            List<Character> results = manager.FindByName("LA");  // "la" is inside Lancelot and Legolas

            Assert.HasCount(2, results);
            Assert.AreEqual("Lancelot", results[0].Name);
            Assert.AreEqual("Legolas", results[1].Name);
        }

        [TestMethod]
        public void CreateRandomEnemy_ManyTries_NeverReturnsThePlayerAndNeverDamagesStoredCharacters()
        {
            manager.LoadDefaultCharacters();
            Character player = manager.FindById(1);
            Random random = new Random(42);

            for (int i = 0; i < 50; i++)
            {
                Character enemy = manager.CreateRandomEnemy(player, random);
                enemy.TakeDamage(10);
                Assert.AreNotEqual(player.Id, enemy.Id);
            }

            Character stored = manager.FindById(3);
            Assert.AreEqual(stored.MaxHealth, stored.Health);
        }

        [TestMethod]
        public void CreateRandomEnemy_OnlyOneCharacter_ThrowsInvalidOperationException()
        {
            Character only = CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10);
            manager.Add(only);

            Assert.ThrowsExactly<InvalidOperationException>(() => manager.CreateRandomEnemy(only, new Random()));
        }
    }
}
