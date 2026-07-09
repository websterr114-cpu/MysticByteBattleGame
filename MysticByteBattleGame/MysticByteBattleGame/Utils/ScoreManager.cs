using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.Utils
{
    // Provides static methods for saving and loading player scores.
    // Handles file-based persistence for the scoreboard system.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public static class ScoreManager
    {
        // Path to the scoreboard file used for storing scores.
        private const string FilePath = "scoreboard.txt";

        // Saves a player's score to the scoreboard file.
        // Appends a new line with the format: "PlayerName: Score".
        public static void SaveScore(string playerName, int score)
        {
            try
            {
                File.AppendAllText(FilePath, $"{playerName}: {score}\n");
            }
            catch (Exception ex)
            {
#if DEBUG
                // Displays error message in debug mode if saving fails.
                MessageBox.Show("Error saving score: " + ex.Message);
#endif
            }
        }

        // Loads all scores from the scoreboard file.
        // Returns an array of score entries as strings.
        public static string[] LoadScores()
        {
            try
            {
                return File.ReadAllLines(FilePath);
            }
            catch
            {
                // Returns an empty array if the file is missing or unreadable.
                return new string[0];
            }
        }
    }
}

