using MysticByteBattleGame.Models;
using MysticByteBattleGame.Utils;
using System;
using System.Collections.Generic;

namespace MysticByteBattleGame.Logic
{
    // Core game logic engine for MysticByte Battle Game.
    // Manages player and enemy states, attack resolution, and game lifecycle events.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public class GameEngine
    {
        // The player instance participating in the battle.
        public Player Player { get; private set; }

        // The current enemy instance being fought.
        public IEnemy Enemy { get; private set; }

        // List of available attacks the player can use.
        public List<Attack> Attacks { get; private set; }

        // Random number generator for damage and enemy selection.
        private Random rand = new Random();

        // Event triggered when a combat log message should be displayed.
        public event Action<string> OnLogUpdate;

        // Event triggered when the game ends (win or loss).
        public event Action OnGameOver;

        // Initializes the game engine with a player name, random enemy, and attack list.
        public GameEngine(string playerName)
        {
            Player = new Player { Name = playerName, HP = 100, Level = 5 };
            Enemy = GenerateEnemy();
            Attacks = new List<Attack>
            {
                new Attack { Type = AttackType.Basic, Name = "Basic Strike" },
                new Attack { Type = AttackType.Prime, Name = "Prime Strike" },
                new Attack { Type = AttackType.Modulus, Name = "Modulus Strike" },
            };
        }

        // Randomly selects either a Slime or Goblin as the enemy.
        private IEnemy GenerateEnemy()
        {
            return rand.Next(2) == 0 ? new Slime() : new Goblin();
        }

        // Executes the selected attack type and handles combat flow.
        // Applies damage, logs results, checks for defeat, and triggers game over if needed.
        public void PerformAttack(AttackType type)
        {
            var attack = Attacks.Find(a => a.Type == type);
            if (attack == null) return;

            if (attack.IsEffective(Enemy))
            {
                int damage = attack.GetDamage(Player, Enemy);
                Enemy.TakeDamage(damage);
                OnLogUpdate?.Invoke($"{attack.Name} hits for {damage}. {Enemy.Name} HP is now {Enemy.HP}");
            }
            else
            {
                OnLogUpdate?.Invoke($"{attack.Name} missed.");
            }

            if (Enemy.IsDefeated())
            {
                OnLogUpdate?.Invoke($"{Player.Name} defeated the {Enemy.Name}.");
                ScoreManager.SaveScore(Player.Name, Player.HP);
                OnGameOver?.Invoke();
                return;
            }

            int counterDamage = rand.Next(5, 15);
            Player.HP -= counterDamage;
            OnLogUpdate?.Invoke($"{Enemy.Name} counterattacks. {Player.Name} HP is now {Player.HP}");

            if (Player.IsDefeated())
            {
                OnLogUpdate?.Invoke($"{Player.Name} was defeated by the {Enemy.Name}.");
                OnGameOver?.Invoke();
            }
        }

        // Generates a prime number ≥ random base damage between 10 and 19.
        private int GetNextPrimeDamage()
        {
            int baseDamage = rand.Next(10, 20);
            while (!MathHelper.IsPrime(baseDamage))
            {
                baseDamage++;
            }
            return baseDamage;
        }

        // Calculates damage for Modulus attack using level-based modulus logic.
        private int CalculateModulusDamage()
        {
            int playerLevel = Math.Max(Player.Level, 1);
            int enemyLevel = Math.Max(Enemy.Level, 1);
            return (playerLevel % enemyLevel) + 5;
        }
    }
}

