using System;
using System.Windows.Forms;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame
{
    // Entry point for MysticByte Battle Game.
    // Initializes application settings and launches the main UI form.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    static class Program
    {
        // Main method: configures rendering and starts the application.
       
        static void Main()
        {
#if DEBUG
            // Outputs debug message to console when in debug mode.
            Console.WriteLine("Debug mode active");
#endif
            // Enables modern visual styles for Windows Forms controls.
            Application.EnableVisualStyles();

            // Ensures consistent text rendering across platforms.
            Application.SetCompatibleTextRenderingDefault(false);

            // Launches the main game UI.
            Application.Run(new UI.MainForm());
        }
    }
}

