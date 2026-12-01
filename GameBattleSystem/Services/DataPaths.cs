using System;
using System.IO;

namespace GameBattleSystem.Services
{
    /// <summary>
    /// Holds the locations of the data files. The files live in a Data folder next to the program.
    /// </summary>
    public static class DataPaths
    {
        public static string DataFolder
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Data"); }
        }

        public static string CharactersFile
        {
            get { return Path.Combine(DataFolder, "characters.json"); }
        }

        public static string BattlesFile
        {
            get { return Path.Combine(DataFolder, "battles.json"); }
        }

        public static string LogFile
        {
            get { return Path.Combine(DataFolder, "battle_log.txt"); }
        }
    }
}
