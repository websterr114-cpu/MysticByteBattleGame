using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Represents a Slime enemy in MysticByte Battle Game.
    // Implements IEnemy interface with predefined stats and a modulus-based weakness.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public class Slime : IEnemy
    {
        // The name of the enemy.
        public string Name => "Slime";

        // Current hit points of the Slime.
        public int HP { get; set; } = 30;

        // The Slime's level, used in damage calculations.
        public int Level { get; set; } = 3;

        // The Slime's weakness type (vulnerable to Modulus attacks).
        public WeaknessType Weakness => WeaknessType.DivisibleBy3;

        // Applies damage to the Slime by reducing its HP.
        public void TakeDamage(int amount) => HP -= amount;

        // Checks whether the Slime has been defeated (HP ≤ 0).
        public bool IsDefeated() => HP <= 0;
    }
}

