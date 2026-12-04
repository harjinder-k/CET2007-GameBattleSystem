using System;
using System.Collections.Generic;
using GameBattleSystem.Models;
 
namespace GameBattleSystem.Algorithms
{
    /// <summary>Manual searching algorithms (Week 8).</summary>
    public static class CharacterSearcher
    {
        /// <summary>
        /// BINARY SEARCH by ID. The list MUST already be sorted by ID.
        /// It halves the search area each step: O(log n). Returns null if the ID is not found.
        /// </summary>
        public static Character BinarySearchById(List<Character> sortedById, int id)
        {
            int left = 0;
            int right = sortedById.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (sortedById[mid].Id == id)
                {
                    return sortedById[mid];
                }
                else if (sortedById[mid].Id < id)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return null;
        }

        /// <summary>
        /// LINEAR SEARCH by name. Checks every character one by one: O(n).
        /// Matches part of the name and ignores upper/lower case, so "mer" finds "Merlin".
        /// </summary>
        public static List<Character> LinearSearchByName(List<Character> characters, string text)
        {
            List<Character> matches = new List<Character>();
            string searchText = text.Trim().ToLower();

            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].Name.ToLower().Contains(searchText))
                {
                    matches.Add(characters[i]);
                }
            }
            return matches;
        }
    }
}
