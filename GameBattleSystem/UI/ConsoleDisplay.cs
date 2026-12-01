using System;
using System.Collections.Generic;
using GameBattleSystem.Models;

namespace GameBattleSystem.UI
{
    /// <summary>Prints tables and menus. Keeping output code here keeps the other classes simple.</summary>
    public static class ConsoleDisplay
    {
        public static void ShowCharacterTable(List<Character> characters)
        {
            Console.WriteLine();
            Console.WriteLine(string.Format("{0,-4}{1,-14}{2,-8}{3,7}{4,8}{5,9}   {6}",
                "ID", "Name", "Type", "Health", "Attack", "Defence", "Special Ability"));
            Console.WriteLine(new string('-', 66));

            foreach (Character character in characters)
            {
                Console.WriteLine(character);
            }
        }

        public static void ShowBattleHistory(List<BattleRecord> history)
        {
            Console.WriteLine();
            Console.WriteLine("Battle history (" + history.Count + " battles):");
            if (history.Count == 0)
            {
                Console.WriteLine("No battles have been fought yet.");
                return;
            }

            foreach (BattleRecord record in history)
            {
                Console.WriteLine(record);
            }
        }

        public static void ShowMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====== GAME CHARACTER & BATTLE SYSTEM ======");
            Console.WriteLine("1. Start Battle");
            Console.WriteLine("2. Search Characters");
            Console.WriteLine("3. Sort Characters");
            Console.WriteLine("4. View Character Information");
            Console.WriteLine("5. Exit");
        }
    }
}
