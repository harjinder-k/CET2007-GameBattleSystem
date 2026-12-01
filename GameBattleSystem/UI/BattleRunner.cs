using System;
using System.Collections.Generic;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;
using GameBattleSystem.Services;

namespace GameBattleSystem.UI
{
    /// <summary>
    /// Runs one interactive battle on the console: choose a character, then keep asking the
    /// player for an action until the battle is over. The battle rules themselves are in the Battle class.
    /// </summary>
    public class BattleRunner
    {
        private CharacterManager characterManager;
        private Random random;

        public BattleRunner(CharacterManager characterManager, Random random)
        {
            this.characterManager = characterManager;
            this.random = random;
        }

        /// <summary>Runs a battle and returns its record, or null if the player cancelled before it started.</summary>
        public BattleRecord Run()
        {
            if (characterManager.Count < 2)
            {
                Console.WriteLine("At least two characters are needed to start a battle.");
                return null;
            }

            Character chosen = ChooseCharacter();
            if (chosen == null)
            {
                return null;
            }

            Character player = CharacterFactory.CreateBattleCopy(chosen);
            Character enemy = characterManager.CreateRandomEnemy(chosen, random);

            Battle battle = new Battle(player, enemy);
            battle.Attach(new ConsoleBattleObserver());
            battle.Attach(new LogBattleObserver());

            Console.WriteLine();
            Console.WriteLine("========== BATTLE ==========");
            battle.Start();

            while (!battle.IsOver)
            {
                ShowBattleStatus(battle);
                PlayerTurn(battle);
            }

            Console.WriteLine();
            Console.WriteLine("Battle result: " + battle.Result);
            return battle.CreateRecord();
        }

        private Character ChooseCharacter()
        {
            ConsoleDisplay.ShowCharacterTable(characterManager.GetAll());

            while (true)
            {
                int id = InputHelper.ReadInt("Enter the ID of the character to fight with (0 to cancel): ");
                if (id == 0)
                {
                    return null;
                }

                Character found = characterManager.FindById(id);
                if (found != null)
                {
                    return found;
                }
                Console.WriteLine("No character has the ID " + id + ". Please try again.");
            }
        }

        private void ShowBattleStatus(Battle battle)
        {
            Console.WriteLine();
            Console.WriteLine("--- Round " + (battle.Round + 1) + " ---");
            Console.WriteLine(battle.Player.Name + " HP: " + battle.Player.Health + "/" + battle.Player.MaxHealth
                              + "   |   " + battle.Enemy.Name + " HP: " + battle.Enemy.Health + "/" + battle.Enemy.MaxHealth);
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Defend");
            Console.WriteLine("3. Use special ability (" + battle.Player.SpecialAbilityName + ")");
            Console.WriteLine("4. View character information");
            Console.WriteLine("5. Quit battle");
        }

        private void PlayerTurn(Battle battle)
        {
            int choice = InputHelper.ReadInt("Choose an action (1-5): ", 1, 5);

            switch (choice)
            {
                case 1:
                    battle.PlayerAttack();
                    break;
                case 2:
                    battle.PlayerDefend();
                    break;
                case 3:
                    battle.PlayerUseSpecialAbility();
                    break;
                case 4:
                    ShowBattleCharacterInfo(battle);
                    break;
                default:
                    battle.PlayerQuit();
                    break;
            }
        }

        /// <summary>Viewing information is not a battle action, so the enemy does not attack afterwards.</summary>
        private void ShowBattleCharacterInfo(Battle battle)
        {
            List<Character> fighters = new List<Character>();
            fighters.Add(battle.Player);
            fighters.Add(battle.Enemy);

            Console.WriteLine();
            Console.WriteLine("Characters in this battle (first = you, second = enemy):");
            ConsoleDisplay.ShowCharacterTable(fighters);
            Console.WriteLine("Defending: " + battle.Player.Name + " = " + battle.Player.IsDefending
                              + ", " + battle.Enemy.Name + " = " + battle.Enemy.IsDefending);
        }
    }
}
