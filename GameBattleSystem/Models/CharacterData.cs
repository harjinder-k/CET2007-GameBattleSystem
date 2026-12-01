namespace GameBattleSystem.Models
{
    /// <summary>
    /// Simple data class used for JSON files (Week 7: keep serialised classes simple,
    /// with public properties). A Character is converted to CharacterData to save it and
    /// CharacterData is converted back to a Character (by the factory) when it is loaded.
    /// </summary>
    public class CharacterData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defence { get; set; }

        /// <summary>Parameterless constructor needed by the JSON deserialiser.</summary>
        public CharacterData()
        {
        }

        /// <summary>Creates the data object from a character (constructor overloading).</summary>
        public CharacterData(Character character)
        {
            Id = character.Id;
            Name = character.Name;
            Type = character.Type;
            Health = character.Health;
            Attack = character.Attack;
            Defence = character.Defence;
        }
    }
}
