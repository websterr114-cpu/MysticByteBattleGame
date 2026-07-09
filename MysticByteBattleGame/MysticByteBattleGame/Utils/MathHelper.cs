using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MysticByteBattleGame.Utils
{
    // Provides mathematical utility functions for MysticByte Battle Game.
    // Currently supports prime number detection for attack logic.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public static class MathHelper
    {
        // Checks whether a given number is prime.
        // Used by Prime-type attacks to determine effectiveness and damage.
        public static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
                if (number % i == 0) return false;
            return true;
        }
    }
}

