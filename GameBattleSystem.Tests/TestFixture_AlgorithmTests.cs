using System.Collections.Generic;
using GameBattleSystem.Algorithms;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;

namespace GameBattleSystem.Tests
{
    /// <summary>Unit tests for the manual sorting and searching algorithms using real character data.</summary>
    [TestClass]
    public class TestFixture_AlgorithmTests
    {
        private List<Character> CreateRoster()
        {
            List<Character> roster = new List<Character>();
            roster.Add(CharacterFactory.Create("Archer", 4, "Robin", 85, 24, 4));
            roster.Add(CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10));
            roster.Add(CharacterFactory.Create("Mage", 5, "Merlin", 80, 20, 3));
            roster.Add(CharacterFactory.Create("Knight", 2, "Lancelot", 130, 16, 12));
            return roster;
        }

        [TestMethod]
        public void InsertionSort_ByAttackAscending_OrdersLowestFirst()
        {
            List<Character> roster = CreateRoster();

            CharacterSorter.InsertionSort(roster, SortCriteria.Attack, true);

            Assert.AreEqual("Lancelot", roster[0].Name); // attack 16
            Assert.AreEqual("Robin", roster[3].Name);    // attack 24
        }

        [TestMethod]
        public void InsertionSort_ByHealthDescending_OrdersHighestFirst()
        {
            List<Character> roster = CreateRoster();

            CharacterSorter.InsertionSort(roster, SortCriteria.Health, false);

            Assert.AreEqual(130, roster[0].Health);
            Assert.AreEqual(80, roster[3].Health);
        }

        [TestMethod]
        public void InsertionSort_ByNameAscending_OrdersAlphabetically()
        {
            List<Character> roster = CreateRoster();

            CharacterSorter.InsertionSort(roster, SortCriteria.Name, true);

            Assert.AreEqual("Arthur", roster[0].Name);
            Assert.AreEqual("Lancelot", roster[1].Name);
            Assert.AreEqual("Merlin", roster[2].Name);
            Assert.AreEqual("Robin", roster[3].Name);
        }

        [TestMethod]
        public void InsertionSort_EmptyList_DoesNotThrow()
        {
            List<Character> empty = new List<Character>();

            CharacterSorter.InsertionSort(empty, SortCriteria.Id, true);

            Assert.IsEmpty(empty);
        }

        [TestMethod]
        public void BinarySearchById_ExistingId_ReturnsCharacter()
        {
            List<Character> roster = CreateRoster();
            CharacterSorter.InsertionSort(roster, SortCriteria.Id, true);

            Character found = CharacterSearcher.BinarySearchById(roster, 4);

            Assert.IsNotNull(found);
            Assert.AreEqual("Robin", found.Name);
        }

        [TestMethod]
        public void BinarySearchById_MissingId_ReturnsNull()
        {
            List<Character> roster = CreateRoster();
            CharacterSorter.InsertionSort(roster, SortCriteria.Id, true);

            Character found = CharacterSearcher.BinarySearchById(roster, 99);

            Assert.IsNull(found);
        }

        [TestMethod]
        public void LinearSearchByName_PartialTextInLowerCase_FindsCharacter()
        {
            List<Character> roster = CreateRoster();

            List<Character> matches = CharacterSearcher.LinearSearchByName(roster, "mer");

            Assert.HasCount(1, matches);
            Assert.AreEqual("Merlin", matches[0].Name);
        }

        [TestMethod]
        public void LinearSearchByName_NoMatch_ReturnsEmptyList()
        {
            List<Character> roster = CreateRoster();

            List<Character> matches = CharacterSearcher.LinearSearchByName(roster, "zzz");

            Assert.IsEmpty(matches);
        }
    }
}
