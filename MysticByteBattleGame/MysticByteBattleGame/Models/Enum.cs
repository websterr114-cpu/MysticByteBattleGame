using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Models
{
    // Defines the types of attacks available to the player.
    // Used to determine damage logic and effectiveness against enemies.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public enum AttackType
    {
        Basic,       // Always effective; deals random damage
        Prime,       // Effective if enemy HP is a prime number
        Modulus      // Effective if enemy HP is divisible by 3
    }

    // Defines enemy weaknesses used for strategic targeting.
    // Helps determine which attack types are most effective.
    public enum WeaknessType
    {
        Prime,         // Enemy is vulnerable to prime-based attacks
        DivisibleBy3   // Enemy is vulnerable to modulus-based attacks
    }
}

