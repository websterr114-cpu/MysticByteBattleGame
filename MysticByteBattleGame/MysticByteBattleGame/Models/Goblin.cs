using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Represents a Goblin enemy in MysticByte Battle Game.
    // Implements IEnemy interface with predefined stats and weakness logic.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public class Goblin : IEnemy
    {
        // The name of the enemy.
        public string Name => "Goblin";

        // Current hit points of the Goblin.
        public int HP { get; set; } = 40;

        // The Goblin's level, used in damage calculations.
        public int Level { get; set; } = 3;

        // The Goblin's weakness type (Prime-based attacks).
        public WeaknessType Weakness => WeaknessType.Prime;

        // Applies damage to the Goblin by reducing its HP.
        public void TakeDamage(int amount) => HP -= amount;

        // Checks whether the Goblin has been defeated (HP ≤ 0).
        public bool IsDefeated() => HP <= 0;
    }
}


