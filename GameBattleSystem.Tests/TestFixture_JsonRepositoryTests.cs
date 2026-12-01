using System;
using System.Collections.Generic;
using System.IO;
using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;
using GameBattleSystem.Services;

namespace GameBattleSystem.Tests
{
    /// <summary>Unit tests for JSON persistence and file error handling.</summary>
    [TestClass]
    public class TestFixture_JsonRepositoryTests
    {
        private string tempFile;

        [TestInitialize]
        public void Setup()
        {
            tempFile = Path.Combine(Path.GetTempPath(), "gbs_test_" + Guid.NewGuid() + ".json");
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
        public void SaveAll_ThenLoadAll_ReturnsTheSameRecords()
        {
            JsonRepository<CharacterData> repository = new JsonRepository<CharacterData>(tempFile);
            List<CharacterData> original = new List<CharacterData>();
            original.Add(new CharacterData { Id = 1, Name = "Arthur", Type = "Knight", Health = 120, Attack = 18, Defence = 10 });
            original.Add(new CharacterData { Id = 5, Name = "Merlin", Type = "Mage", Health = 80, Attack = 20, Defence = 3 });

            repository.SaveAll(original);
            List<CharacterData> loaded = repository.LoadAll();

            Assert.HasCount(2, loaded);
            Assert.AreEqual("Arthur", loaded[0].Name);
            Assert.AreEqual(80, loaded[1].Health);
        }

        [TestMethod]
        public void LoadAll_FileDoesNotExist_ThrowsDataFileException()
        {
            JsonRepository<CharacterData> repository = new JsonRepository<CharacterData>(tempFile);

            DataFileException ex = Assert.ThrowsExactly<DataFileException>(() => repository.LoadAll());

            Assert.Contains("not found", ex.Message);
        }

        [TestMethod]
        public void LoadAll_MalformedJson_ThrowsDataFileException()
        {
            File.WriteAllText(tempFile, "[ { \"Id\": 1, \"Name\": ");
            JsonRepository<CharacterData> repository = new JsonRepository<CharacterData>(tempFile);

            Assert.ThrowsExactly<DataFileException>(() => repository.LoadAll());
        }

        [TestMethod]
        public void LoadAll_WrongDataType_ThrowsDataFileException()
        {
            File.WriteAllText(tempFile, "[ { \"Id\": \"abc\", \"Name\": \"Arthur\" } ]");
            JsonRepository<CharacterData> repository = new JsonRepository<CharacterData>(tempFile);

            Assert.ThrowsExactly<DataFileException>(() => repository.LoadAll());
        }

        [TestMethod]
        public void LoadAll_EmptyFile_ThrowsDataFileException()
        {
            File.WriteAllText(tempFile, "");
            JsonRepository<BattleRecord> repository = new JsonRepository<BattleRecord>(tempFile);

            Assert.ThrowsExactly<DataFileException>(() => repository.LoadAll());
        }
    }
}
