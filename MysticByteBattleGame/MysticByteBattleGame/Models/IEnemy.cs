using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Defines the contract for all enemy types in MysticByte Battle Game.
    // Enemies must implement basic combat properties and behaviors.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public interface IEnemy
    {
        // The name of the enemy (e.g., Goblin, Slime).
        string Name { get; }

        // Current hit points of the enemy.
        int HP { get; set; }

        // The enemy's level, used in damage calculations.
        int Level { get; }

        // The enemy's weakness type (used to determine attack effectiveness).
        WeaknessType Weakness { get; }

        // Applies damage to the enemy by reducing its HP.
        void TakeDamage(int amount);

        // Checks whether the enemy has been defeated (HP ≤ 0).
        bool IsDefeated();
    }
}

