using System;
using System.IO;

namespace GameBattleSystem.UI
{
    /// <summary>
    /// Reads and validates user input (Week 4: exception handling inside a loop).
    /// The program keeps asking until the user types a valid value, so bad input never crashes it.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>Reads any whole number.</summary>
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    return int.Parse(ReadLineOrThrow().Trim());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a whole number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("That number is too large or too small. Please try again.");
                }
            }
        }

        /// <summary>Method overloading (Week 3): reads a whole number that must be between min and max.</summary>
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Invalid selection. Please enter a number between " + min + " and " + max + ".");
            }
        }

        /// <summary>Reads text that is not empty.</summary>
        public static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLineOrThrow().Trim();
                if (text.Length > 0)
                {
                    return text;
                }
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        private static string ReadLineOrThrow()
        {
            string line = Console.ReadLine();
            if (line == null)
            {
                throw new EndOfStreamException("The input stream was closed.");
            }
            return line;
        }
    }
}
