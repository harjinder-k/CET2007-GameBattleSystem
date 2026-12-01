using System.Collections.Generic;
using GameBattleSystem.Interfaces;
using GameBattleSystem.Models;
using GameBattleSystem.Patterns;
using GameBattleSystem.Services;

namespace GameBattleSystem.Tests
{
    /// <summary>
    /// A fake observer (Week 10: "fakes") that simply stores every message it receives,
    /// so the tests can check what the battle announced.
    /// </summary>
    public class FakeBattleObserver : IBattleObserver
    {
        public List<string> Messages = new List<string>();

        public void Update(string message)
        {
            Messages.Add(message);
        }
    }

    /// <summary>Unit tests and integration tests for the Battle class (battle rules + Observer pattern).</summary>
    [TestClass]
    public class TestFixture_BattleTests
    {
        private Character player;
        private Character enemy;
        private Battle battle;

        [TestInitialize]
        public void Setup()
        {
            player = CharacterFactory.Create("Knight", 1, "Arthur", 120, 18, 10);
            enemy = CharacterFactory.Create("Archer", 3, "Legolas", 90, 22, 5);
            battle = new Battle(player, enemy);
        }

        [TestMethod]
        public void PlayerAttack_EnemyStillAlive_EnemyAttacksBackInSameRound()
        {
            battle.PlayerAttack();

            Assert.AreEqual(90 - 13, enemy.Health);   // 18 - 5 = 13 damage
            Assert.AreEqual(120 - 12, player.Health); // 22 - 10 = 12 damage
            Assert.AreEqual(1, battle.Round);
            Assert.AreEqual(Battle.InProgress, battle.Result);
        }

        [TestMethod]
        public void PlayerDefend_EnemyAttacks_DamageIsHalvedComparedWithNoDefence()
        {
            battle.PlayerDefend();

            Assert.AreEqual(120 - 6, player.Health); // 12 damage halved = 6
            Assert.IsFalse(player.IsDefending);      // defending only lasts for one attack
        }

        [TestMethod]
        public void PlayerAttack_EnemyHealthReachesZero_ResultIsVictoryAndEnemyDoesNotAttack()
        {
            enemy.TakeDamage(85); // enemy has 5 health left

            battle.PlayerAttack();

            Assert.AreEqual(Battle.Victory, battle.Result);
            Assert.IsTrue(battle.IsOver);
            Assert.AreEqual(120, player.Health); // the defeated enemy did not strike back
        }

        [TestMethod]
        public void PlayerAttack_PlayerHealthReachesZero_ResultIsDefeat()
        {
            player.TakeDamage(115); // player has 5 health left

            battle.PlayerAttack();

            Assert.AreEqual(Battle.Defeat, battle.Result);
            Assert.AreEqual(0, player.Health);
        }

        [TestMethod]
        public void PlayerQuit_BattleInProgress_ResultIsQuit()
        {
            battle.PlayerQuit();

            Assert.AreEqual(Battle.Quit, battle.Result);
            Assert.IsTrue(battle.IsOver);
        }

        [TestMethod]
        public void PlayerAttack_AfterBattleIsOver_ThrowsInvalidOperationException()
        {
            battle.PlayerQuit();

            Assert.ThrowsExactly<System.InvalidOperationException>(() => battle.PlayerAttack());
        }

        [TestMethod]
        public void Notify_ObserverAttached_ReceivesBattleMessages()
        {
            FakeBattleObserver observer = new FakeBattleObserver();
            battle.Attach(observer);

            battle.Start();
            battle.PlayerAttack();

            Assert.HasCount(3, observer.Messages); // start message + player attack + enemy attack
            Assert.Contains("Arthur attacks Legolas", observer.Messages[1]);
        }

        [TestMethod]
        public void Notify_ObserverDetached_ReceivesNothing()
        {
            FakeBattleObserver observer = new FakeBattleObserver();
            battle.Attach(observer);
            battle.Detach(observer);

            battle.Start();

            Assert.IsEmpty(observer.Messages);
        }

        [TestMethod]
        public void CreateRecord_AfterVictory_ContainsCorrectBattleData()
        {
            enemy.TakeDamage(85);
            battle.PlayerAttack();

            BattleRecord record = battle.CreateRecord();

            Assert.AreEqual("Arthur", record.PlayerName);
            Assert.AreEqual("Legolas", record.EnemyName);
            Assert.AreEqual("Victory", record.Result);
            Assert.AreEqual(1, record.Rounds);
        }

        [TestMethod]
        public void FullBattle_PlayerKeepsAttacking_EndsWithAWinnerAndEveryActionIsAnnounced()
        {
            // Integration test: Character + Battle + Observer working together.
            FakeBattleObserver observer = new FakeBattleObserver();
            battle.Attach(observer);
            battle.Start();

            int safetyCounter = 0;
            while (!battle.IsOver && safetyCounter < 100)
            {
                battle.PlayerAttack();
                safetyCounter++;
            }

            Assert.IsTrue(battle.IsOver);
            Assert.IsTrue(battle.Result == Battle.Victory || battle.Result == Battle.Defeat);
            Assert.IsTrue(player.Health == 0 || enemy.Health == 0);
            Assert.IsGreaterThan(battle.Round, observer.Messages.Count); // at least one message per round plus start/end
        }
    }
}
