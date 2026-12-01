using System;

namespace GameBattleSystem.Models
{
    /// <summary>
    /// The saved result of one battle. A list of BattleRecord objects is stored in battles.json.
    /// </summary>
    public class BattleRecord
    {
        public DateTime Date { get; set; }
        public string PlayerName { get; set; }
        public string EnemyName { get; set; }
        public string Result { get; set; }
        public int Rounds { get; set; }
        public int PlayerHealthRemaining { get; set; }
        public int EnemyHealthRemaining { get; set; }

        public override string ToString()
        {
            return Date.ToString("yyyy-MM-dd HH:mm") + " | " + PlayerName + " vs " + EnemyName
                   + " | " + Result + " | Rounds: " + Rounds
                   + " | HP left: " + PlayerHealthRemaining + " / " + EnemyHealthRemaining;
        }
    }
}
