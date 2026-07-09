using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Represents the player character in MysticByte Battle Game.
    // Tracks player stats and defeat condition.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public class Player
    {
        // The player's name, entered at game start.
        public string Name { get; set; }

        // The player's current hit points.
        public int HP { get; set; } = 100;

        // The player's level, used for scaling damage in Modulus attacks.
        public int Level { get; set; } = 1;

        // Checks whether the player has been defeated (HP ≤ 0).
        public bool IsDefeated() => HP <= 0;
    }
}



