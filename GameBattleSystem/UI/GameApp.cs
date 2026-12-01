using System;
using System.Collections.Generic;
using System.IO;
using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;
using GameBattleSystem.Services;

namespace GameBattleSystem.UI
{
    /// <summary>
    /// The main application class. Program.cs only creates this object and calls Run(),
    /// so all the menu logic lives here (encapsulation of functionality).
    /// </summary>
    public class GameApp
    {
        private CharacterManager characterManager;
        private JsonRepository<BattleRecord> battleRepository;
        private List<BattleRecord> battleHistory;
        private BattleRunner battleRunner;
        private Logger logger;

        public GameApp()
        {
            logger = Logger.GetInstance();
            characterManager = new CharacterManager(new JsonRepository<CharacterData>(DataPaths.CharactersFile));
            battleRepository = new JsonRepository<BattleRecord>(DataPaths.BattlesFile);
            battleHistory = new List<BattleRecord>();
            battleRunner = new BattleRunner(characterManager, new Random());
        }

        public void Run()
        {
            logger.Log("Application started.");
            try
            {
                LoadData();
                bool running = true;

                while (running)
                {
                    ConsoleDisplay.ShowMainMenu();
                    int choice = InputHelper.ReadInt("Enter your choice (1-5): ", 1, 5);

                    switch (choice)
                    {
                        case 1:
                            StartBattle();
                            break;
                        case 2:
                            SearchCharacters();
                            break;
                        case 3:
                            SortCharacters();
                            break;
                        case 4:
                            ViewCharacterInformation();
                            break;
                        default:
                            running = false;
                            break;
                    }
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("Input was closed. The program will save and exit.");
                logger.Log("Input stream closed. Exiting.");
            }
            catch (Exception ex)
            {
                // Last line of defence: an unexpected error is reported and logged, then the data is still saved.
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
                logger.Log("Unexpected error: " + ex);
            }

            SaveData();
            logger.Log("Application closed.");
            Console.WriteLine("Goodbye!");
        }

        // ----- Loading and saving (JSON) -----

        private void LoadData()
        {
            try
            {
                int skipped = characterManager.LoadCharacters();
                logger.Log("Loaded " + characterManager.Count + " characters from characters.json.");
                if (skipped > 0)
                {
                    Console.WriteLine("Warning: " + skipped + " invalid character record(s) were skipped.");
                }
            }
            catch (DataFileException ex)
            {
                Console.WriteLine("Warning: " + ex.Message);
                Console.WriteLine("The default characters will be used instead.");
                logger.Log("Character file problem: " + ex.Message + " Default characters loaded.");
                characterManager.LoadDefaultCharacters();
            }

            if (characterManager.Count == 0)
            {
                Console.WriteLine("No valid characters were found. The default characters will be used.");
                logger.Log("No valid characters found. Default characters loaded.");
                characterManager.LoadDefaultCharacters();
            }

            try
            {
                battleHistory = battleRepository.LoadAll();
                logger.Log("Loaded " + battleHistory.Count + " battle records from battles.json.");
            }
            catch (DataFileException ex)
            {
                Console.WriteLine("Warning: " + ex.Message);
                Console.WriteLine("The battle history will start empty.");
                logger.Log("Battle file problem: " + ex.Message + " Starting with empty history.");
                battleHistory = new List<BattleRecord>();
            }
        }

        private void SaveData()
        {
            try
            {
                characterManager.SaveCharacters();
                battleRepository.SaveAll(battleHistory);
                logger.Log("Characters and battle history saved to JSON.");
                Console.WriteLine("Data saved.");
            }
            catch (DataFileException ex)
            {
                Console.WriteLine("Error: the data could not be saved. " + ex.Message);
                logger.Log("Save failed: " + ex.Message);
            }
        }

        // ----- Menu option 1: Start Battle -----

        private void StartBattle()
        {
            BattleRecord record = battleRunner.Run();
            if (record == null)
            {
                return;
            }

            battleHistory.Add(record);
            logger.Log("Battle recorded: " + record);

            try
            {
                battleRepository.SaveAll(battleHistory);
            }
            catch (DataFileException ex)
            {
                Console.WriteLine("Error: the battle could not be saved. " + ex.Message);
                logger.Log("Battle save failed: " + ex.Message);
            }
        }

        // ----- Menu option 2: Search Characters -----

        private void SearchCharacters()
        {
            Console.WriteLine();
            Console.WriteLine("1. Search by ID (binary search)");
            Console.WriteLine("2. Search by name (linear search)");
            int choice = InputHelper.ReadInt("Choose a search type (1-2): ", 1, 2);

            if (choice == 1)
            {
                int id = InputHelper.ReadInt("Enter the character ID: ");
                Character found = characterManager.FindById(id);
                List<Character> results = new List<Character>();
                if (found != null)
                {
                    results.Add(found);
                }
                ShowSearchResults(results, "ID " + id);
            }
            else
            {
                string text = InputHelper.ReadText("Enter all or part of the character name: ");
                ShowSearchResults(characterManager.FindByName(text), "name \"" + text + "\"");
            }
        }

        private void ShowSearchResults(List<Character> results, string searchedFor)
        {
            if (results.Count == 0)
            {
                Console.WriteLine("No characters found for " + searchedFor + ".");
            }
            else
            {
                ConsoleDisplay.ShowCharacterTable(results);
            }
            logger.Log("Search for " + searchedFor + ": " + results.Count + " result(s).");
        }

        // ----- Menu option 3: Sort Characters -----

        private void SortCharacters()
        {
            Console.WriteLine();
            Console.WriteLine("Sort by:");
            Console.WriteLine("1. ID");
            Console.WriteLine("2. Name");
            Console.WriteLine("3. Type");
            Console.WriteLine("4. Health");
            Console.WriteLine("5. Attack");
            Console.WriteLine("6. Defence");
            int fieldChoice = InputHelper.ReadInt("Choose a field (1-6): ", 1, 6);

            Console.WriteLine("1. Ascending");
            Console.WriteLine("2. Descending");
            int orderChoice = InputHelper.ReadInt("Choose an order (1-2): ", 1, 2);

            SortCriteria criteria = (SortCriteria)(fieldChoice - 1);
            bool ascending = (orderChoice == 1);

            characterManager.SortBy(criteria, ascending);
            ConsoleDisplay.ShowCharacterTable(characterManager.GetAll());

            string order = ascending ? "ascending" : "descending";
            logger.Log("Characters sorted by " + criteria + " (" + order + ").");
        }

        // ----- Menu option 4: View Character Information -----

        private void ViewCharacterInformation()
        {
            ConsoleDisplay.ShowCharacterTable(characterManager.GetAll());
            ConsoleDisplay.ShowBattleHistory(battleHistory);
            logger.Log("Character information viewed.");
        }
    }
}
