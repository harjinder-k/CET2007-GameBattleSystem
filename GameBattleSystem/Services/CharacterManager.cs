using System;
using System.Collections.Generic;
using GameBattleSystem.Algorithms;
using GameBattleSystem.Exceptions;
using GameBattleSystem.Interfaces;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;

namespace GameBattleSystem.Services
{
    /// <summary>
    /// Manages the collection of characters (List of Character - Week 6): adding, loading,
    /// saving, searching, sorting and choosing an enemy. It uses the repository interface for
    /// JSON, so it does not need to know how the file is read.
    /// </summary>
    public class CharacterManager
    {
        private List<Character> characters;
        private IRepository<CharacterData> repository;

        public CharacterManager(IRepository<CharacterData> repository)
        {
            this.repository = repository;
            characters = new List<Character>();
        }

        public int Count
        {
            get { return characters.Count; }
        }

        /// <summary>Returns a copy of the list so outside code cannot change the collection (encapsulation).</summary>
        public List<Character> GetAll()
        {
            return new List<Character>(characters);
        }

        /// <summary>Adds a character. Two characters cannot share the same ID.</summary>
        public void Add(Character character)
        {
            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].Id == character.Id)
                {
                    throw new InvalidCharacterException("A character with ID " + character.Id + " already exists.");
                }
            }
            characters.Add(character);
        }

        /// <summary>
        /// Loads characters from JSON. Invalid records are skipped and logged.
        /// A missing or malformed file throws DataFileException. Returns the number of skipped records.
        /// </summary>
        public int LoadCharacters()
        {
            List<CharacterData> dataList = repository.LoadAll();
            characters.Clear();
            int skipped = 0;

            foreach (CharacterData data in dataList)
            {
                try
                {
                    Add(CharacterFactory.CreateFromData(data));
                }
                catch (InvalidCharacterException ex)
                {
                    skipped++;
                    Logger.GetInstance().Log("Skipped invalid character record: " + ex.Message);
                }
            }
            return skipped;
        }

        /// <summary>Saves all characters to JSON.</summary>
        public void SaveCharacters()
        {
            List<CharacterData> dataList = new List<CharacterData>();
            foreach (Character character in characters)
            {
                dataList.Add(new CharacterData(character));
            }
            repository.SaveAll(dataList);
        }

        /// <summary>Replaces the collection with the built-in starting roster (used when no valid file exists).</summary>
        public void LoadDefaultCharacters()
        {
            characters.Clear();
            Add(CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10));
            Add(CharacterFactory.Create("Knight", 2, "Lancelot", 130, 16, 12));
            Add(CharacterFactory.Create("Archer", 3, "Legolas", 90, 22, 5));
            Add(CharacterFactory.Create("Archer", 4, "Robin", 85, 24, 4));
            Add(CharacterFactory.Create("Mage", 5, "Merlin", 80, 20, 3));
            Add(CharacterFactory.Create("Mage", 6, "Gandalf", 75, 22, 2));
        }

        /// <summary>
        /// Finds a character by ID. The list is first sorted by ID (insertion sort) because
        /// binary search only works on sorted data.
        /// </summary>
        public Character FindById(int id)
        {
            List<Character> sorted = GetAll();
            CharacterSorter.InsertionSort(sorted, SortCriteria.Id, true);
            return CharacterSearcher.BinarySearchById(sorted, id);
        }

        /// <summary>Finds all characters whose name contains the text (linear search).</summary>
        public List<Character> FindByName(string text)
        {
            return CharacterSearcher.LinearSearchByName(characters, text);
        }

        /// <summary>Sorts the stored collection using the manual insertion sort.</summary>
        public void SortBy(SortCriteria criteria, bool ascending)
        {
            CharacterSorter.InsertionSort(characters, criteria, ascending);
        }

        /// <summary>
        /// Picks a random enemy that is not the player's character and returns a fresh copy of it
        /// (made by the factory) so the stored characters are never damaged by a battle.
        /// </summary>
        public Character CreateRandomEnemy(Character player, Random random)
        {
            List<Character> others = new List<Character>();
            foreach (Character character in characters)
            {
                if (character.Id != player.Id)
                {
                    others.Add(character);
                }
            }

            if (others.Count == 0)
            {
                throw new InvalidOperationException("At least two characters are needed to start a battle.");
            }

            Character chosen = others[random.Next(others.Count)];
            return CharacterFactory.CreateBattleCopy(chosen);
        }
    }
}
