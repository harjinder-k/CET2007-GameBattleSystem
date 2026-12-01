using System;
using GameBattleSystem.Interfaces;

namespace GameBattleSystem.Patterns
{
    /// <summary>Concrete observer (Week 5): shows each battle event on the console.</summary>
    public class ConsoleBattleObserver : IBattleObserver
    {
        public void Update(string message)
        {
            Console.WriteLine(message);
        }
    }
}
