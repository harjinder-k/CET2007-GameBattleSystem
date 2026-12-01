using System.Collections.Generic;

namespace GameBattleSystem.Interfaces
{
    /// <summary>
    /// Generic interface (Week 6) for loading and saving a list of records.
    /// T is the type of record, for example CharacterData or BattleRecord.
    /// </summary>
    public interface IRepository<T>
    {
        List<T> LoadAll();

        void SaveAll(List<T> items);
    }
}
