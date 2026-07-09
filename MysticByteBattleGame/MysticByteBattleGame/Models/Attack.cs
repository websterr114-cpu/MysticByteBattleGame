using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Represents a player attack in MysticByte Battle Game.
    // Shows attack type, name, effectiveness logic, and damage calculation.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public class Attack
    {
        // The type of attack (Basic, Prime, Modulus).
        public AttackType Type { get; set; }

        // The display name of the attack.
        public string Name { get; set; }

        // Shared random number generator for damage rolls.
        private static readonly Random rand = new();

        // Determines whether the attack is effective against the given enemy.
        // Basic is always effective; Prime checks if enemy HP is prime;
        // Modulus checks if enemy HP is divisible by 3.
        public bool IsEffective(IEnemy enemy)
        {
            return Type switch
            {
                AttackType.Basic => true,
                AttackType.Prime => MathHelper.IsPrime(enemy.HP),
                AttackType.Modulus => enemy.HP % 3 == 0,
                _ => false
            };
        }

        // Calculates the damage dealt by this attack based on type and context.
        // Basic: random 6–12; Prime: next prime ≥ random 10–19;
        // Modulus: (playerLevel % enemyLevel) + 5.
        public int GetDamage(Player player, IEnemy enemy)
        {
            return Type switch
            {
                AttackType.Basic => rand.Next(6, 13), // Random damage from 6 to 12
                AttackType.Prime => GetNextPrimeDamage(),
                AttackType.Modulus => CalculateModulusDamage(player.Level, enemy.Level),
                _ => 5
            };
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
        private int CalculateModulusDamage(int playerLevel, int enemyLevel)
        {
            int safePlayer = Math.Max(playerLevel, 1);
            int safeEnemy = Math.Max(enemyLevel, 1);
            return (safePlayer % safeEnemy) + 5;
        }
    }
}

