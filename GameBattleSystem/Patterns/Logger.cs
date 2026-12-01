using System;
using System.IO;
using GameBattleSystem.Services;

namespace GameBattleSystem.Patterns
{
    /// <summary>
    /// DESIGN PATTERN 1 - SINGLETON (Week 5, extended in Week 7).
    /// Only one Logger object exists, so every class writes to the same text log file.
    /// The constructor is private and GetInstance() returns the single shared object.
    /// </summary>
    public class Logger
    {
        private static Logger instance;
        private string logFilePath;

        private Logger()
        {
            logFilePath = DataPaths.LogFile;
        }

        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        /// <summary>The text file that log messages are appended to (can be changed, for example by tests).</summary>
        public string LogFilePath
        {
            get { return logFilePath; }
            set { logFilePath = value; }
        }

        /// <summary>Appends one time-stamped line to the TXT log. A logging problem never crashes the game.</summary>
        public void Log(string message)
        {
            string entry = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message;
            try
            {
                string folder = Path.GetDirectoryName(logFilePath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                File.AppendAllText(logFilePath, entry + Environment.NewLine);
            }
            catch (IOException)
            {
                Console.WriteLine("Warning: the log file could not be written.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Warning: no permission to write the log file.");
            }
        }
    }
}
