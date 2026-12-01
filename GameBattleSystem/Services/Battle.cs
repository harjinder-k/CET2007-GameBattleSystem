using System;
using System.Collections.Generic;
using GameBattleSystem.Interfaces;
using GameBattleSystem.Models;

namespace GameBattleSystem.Services
{
    /// <summary>
    /// The battle rules (turn-based). This class is also the SUBJECT of the OBSERVER pattern
    /// (design pattern 3, Week 5): it keeps a list of observers and notifies all of them
    /// whenever something happens in the battle. It does not know whether the observers
    /// print to the console or write to the log file.
    /// </summary>
    public class Battle
    {
        public const string InProgress = "In Progress";
        public const string Victory = "Victory";
        public const string Defeat = "Defeat";
        public const string Quit = "Quit";

        private List<IBattleObserver> observers;
        private Character player;
        private Character enemy;
        private int round;
        private string result;

        public Battle(Character player, Character enemy)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }
            if (enemy == null)
            {
                throw new ArgumentNullException(nameof(enemy));
            }

            this.player = player;
            this.enemy = enemy;
            observers = new List<IBattleObserver>();
            round = 0;
            result = InProgress;
        }

        public Character Player
        {
            get { return player; }
        }

        public Character Enemy
        {
            get { return enemy; }
        }

        public int Round
        {
            get { return round; }
        }

        public string Result
        {
            get { return result; }
        }

        public bool IsOver
        {
            get { return result != InProgress; }
        }

        // ----- Observer pattern: attach / detach / notify -----

        public void Attach(IBattleObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(IBattleObserver observer)
        {
            observers.Remove(observer);
        }

        private void Notify(string message)
        {
            foreach (IBattleObserver observer in observers)
            {
                observer.Update(message);
            }
        }

        // ----- Battle actions -----

        public void Start()
        {
            Notify("Battle started: " + player.Name + " (" + player.Type + ") vs " + enemy.Name + " (" + enemy.Type + ").");
        }

        /// <summary>Player action 1: normal attack, then the enemy attacks.</summary>
        public void PlayerAttack()
        {
            StartRound();
            int damage = player.AttackTarget(enemy);
            Notify("Round " + round + ": " + player.Name + " attacks " + enemy.Name + " for " + damage + " damage.");
            FinishRound();
        }

        /// <summary>Player action 2: defend, which reduces the damage of the enemy's next attack.</summary>
        public void PlayerDefend()
        {
            StartRound();
            player.Defend();
            Notify("Round " + round + ": " + player.Name + " defends and braces for the next attack.");
            FinishRound();
        }

        /// <summary>Player action 3: use the character's special ability.</summary>
        public void PlayerUseSpecialAbility()
        {
            StartRound();
            string message = player.UseSpecialAbility(enemy);
            Notify("Round " + round + ": " + message);
            FinishRound();
        }

        /// <summary>Player action 5: quit. The battle ends immediately.</summary>
        public void PlayerQuit()
        {
            EnsureBattleIsActive();
            result = Quit;
            Notify("Battle ended: " + player.Name + " quit the battle.");
        }

        public BattleRecord CreateRecord()
        {
            BattleRecord record = new BattleRecord();
            record.Date = DateTime.Now;
            record.PlayerName = player.Name;
            record.EnemyName = enemy.Name;
            record.Result = result;
            record.Rounds = round;
            record.PlayerHealthRemaining = player.Health;
            record.EnemyHealthRemaining = enemy.Health;
            return record;
        }

        // ----- Private helpers -----

        private void EnsureBattleIsActive()
        {
            if (IsOver)
            {
                throw new InvalidOperationException("The battle is already over.");
            }
        }

        private void StartRound()
        {
            EnsureBattleIsActive();
            round++;
        }

        /// <summary>After every player action the enemy performs a normal attack (unless it was defeated).</summary>
        private void FinishRound()
        {
            if (!enemy.IsAlive)
            {
                result = Victory;
                Notify("Battle ended: " + enemy.Name + " is defeated. " + player.Name + " wins!");
                return;
            }

            bool playerWasDefending = player.IsDefending;
            int damage = enemy.AttackTarget(player);
            string message = "Round " + round + ": " + enemy.Name + " attacks " + player.Name + " for " + damage + " damage.";
            if (playerWasDefending)
            {
                message = message + " (reduced because " + player.Name + " was defending)";
            }
            Notify(message);

            if (!player.IsAlive)
            {
                result = Defeat;
                Notify("Battle ended: " + player.Name + " is defeated. " + enemy.Name + " wins!");
            }
        }
    }
}
