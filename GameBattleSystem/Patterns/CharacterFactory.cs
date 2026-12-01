using GameBattleSystem.Exceptions;
using GameBattleSystem.Models;

namespace GameBattleSystem.Patterns
{
    /// <summary>
    /// DESIGN PATTERN 2 - FACTORY (Week 5).
    /// The rest of the program asks the factory for a character by type name and receives a
    /// Character. It never needs to use "new Knight(...)" itself, so adding a new character
    /// type only means changing this one class.
    /// </summary>
    public static class CharacterFactory
    {
        public static Character Create(string type, int id, string name, int health, int attack, int defence)
        {
            if (string.IsNullOrWhiteSpace(type))
            {
                throw new InvalidCharacterException("Character type cannot be empty.");
            }

            switch (type.Trim().ToLower())
            {
                case "knight":
                    return new Knight(id, name, health, attack, defence);
                case "archer":
                    return new Archer(id, name, health, attack, defence);
                case "mage":
                    return new Mage(id, name, health, attack, defence);
                default:
                    throw new InvalidCharacterException("Unknown character type: " + type);
            }
        }

        /// <summary>Builds a character from a record loaded from the JSON file.</summary>
        public static Character CreateFromData(CharacterData data)
        {
            if (data == null)
            {
                throw new InvalidCharacterException("The character record is empty.");
            }
            return Create(data.Type, data.Id, data.Name, data.Health, data.Attack, data.Defence);
        }

        /// <summary>Creates a fresh, full-health copy of a character to be used in a battle.</summary>
        public static Character CreateBattleCopy(Character original)
        {
            return Create(original.Type, original.Id, original.Name, original.MaxHealth, original.Attack, original.Defence);
        }
    }
}
