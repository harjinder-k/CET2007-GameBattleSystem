using System;
using System.Collections.Generic;
using GameBattleSystem.Models;

namespace GameBattleSystem.Algorithms
{
    /// <summary>
    /// Manual sorting algorithm (Week 8): INSERTION SORT, written by hand without List.Sort().
    /// Time complexity: best O(n), average and worst O(n squared). It is suitable here because
    /// a roster of characters is small.
    /// </summary>
    public static class CharacterSorter
    {
        /// <summary>Sorts the list in place by the chosen field, ascending or descending.</summary>
        public static void InsertionSort(List<Character> characters, SortCriteria criteria, bool ascending)
        {
            for (int i = 1; i < characters.Count; i++)
            {
                Character key = characters[i];
                int j = i - 1;

                while (j >= 0 && IsOutOfOrder(characters[j], key, criteria, ascending))
                {
                    characters[j + 1] = characters[j];
                    j--;
                }
                characters[j + 1] = key;
            }
        }

        /// <summary>True when 'first' must be placed after 'second' for the requested order.</summary>
        private static bool IsOutOfOrder(Character first, Character second, SortCriteria criteria, bool ascending)
        {
            int result = Compare(first, second, criteria);
            if (ascending)
            {
                return result > 0;
            }
            return result < 0;
        }

        /// <summary>Negative if a comes before b, 0 if equal, positive if a comes after b.</summary>
        private static int Compare(Character a, Character b, SortCriteria criteria)
        {
            switch (criteria)
            {
                case SortCriteria.Id:
                    return a.CompareTo(b);
                case SortCriteria.Name:
                    return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                case SortCriteria.Type:
                    return string.Compare(a.Type, b.Type, StringComparison.OrdinalIgnoreCase);
                case SortCriteria.Health:
                    return a.Health.CompareTo(b.Health);
                case SortCriteria.Attack:
                    return a.Attack.CompareTo(b.Attack);
                default:
                    return a.Defence.CompareTo(b.Defence);
            }
        }
    }
}
