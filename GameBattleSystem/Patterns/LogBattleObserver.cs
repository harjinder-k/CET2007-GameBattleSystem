using GameBattleSystem.Interfaces;

namespace GameBattleSystem.Patterns
{
    /// <summary>Concrete observer (Week 5): records each battle event in the TXT log through the Singleton Logger.</summary>
    public class LogBattleObserver : IBattleObserver
    {
        public void Update(string message)
        {
            Logger.GetInstance().Log("BATTLE: " + message);
        }
    }
}
