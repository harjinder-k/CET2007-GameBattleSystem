using System;

namespace GameBattleSystem.Exceptions
{
    /// <summary>
    /// Custom exception (Week 4) thrown by the persistence layer when a JSON file
    /// is missing, malformed or cannot be read/written. The original exception is
    /// kept as the inner exception.
    /// </summary>
    public class DataFileException : Exception
    {
        public DataFileException(string message) : base(message)
        {
        }

        public DataFileException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
