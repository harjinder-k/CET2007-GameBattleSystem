using System;

namespace GameBattleSystem.Exceptions
{
    /// <summary>
    /// Custom exception (Week 4) thrown when character data is not valid,
    /// for example a negative health value, an empty name or an unknown type.
    /// </summary>
    public class InvalidCharacterException : Exception
    {
        public InvalidCharacterException(string message) : base(message)
        {
        }

        public InvalidCharacterException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
