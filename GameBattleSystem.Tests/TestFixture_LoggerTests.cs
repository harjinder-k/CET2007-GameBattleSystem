using System;
using System.IO;
using GameBattleSystem.Patterns;

namespace GameBattleSystem.Tests
{
    /// <summary>Unit tests for the Singleton Logger.</summary>
    [TestClass]
    public class TestFixture_LoggerTests
    {
        private string tempLog;

        [TestInitialize]
        public void Setup()
        {
            tempLog = Path.Combine(Path.GetTempPath(), "gbs_log_" + Guid.NewGuid() + ".txt");
            Logger.GetInstance().LogFilePath = tempLog;
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(tempLog))
            {
                File.Delete(tempLog);
            }
        }

        [TestMethod]
        public void GetInstance_CalledTwice_ReturnsTheSameObject()
        {
            Logger first = Logger.GetInstance();
            Logger second = Logger.GetInstance();

            Assert.AreSame(first, second);
        }

        [TestMethod]
        public void Log_WritesTimeStampedLineToTextFile()
        {
            Logger.GetInstance().Log("Test message");

            string content = File.ReadAllText(tempLog);
            Assert.Contains("Test message", content);
            Assert.StartsWith("[", content);
        }

        [TestMethod]
        public void Log_CalledTwice_AppendsTwoLines()
        {
            Logger.GetInstance().Log("First");
            Logger.GetInstance().Log("Second");

            string[] lines = File.ReadAllLines(tempLog);
            Assert.HasCount(2, lines);
        }
    }
}
