using MysticByteBattleGame.Logic;
using MysticByteBattleGame.Models;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.UI
{
    // Main UI form for MysticByte Battle Game.
    // Handles player input, game initialization, attack events, and scoreboard display.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    public partial class MainForm : Form
    {
        private GameEngine gameEngine;
        private bool gameStarted = false;

        // Constructor: Initializes the form and wires up button click events.
        public MainForm()
        {
            InitializeComponent();

            btnBasic.Click += (s, e) => HandleAttack(AttackType.Basic);
            btnPrime.Click += (s, e) => HandleAttack(AttackType.Prime);
            btnModulus.Click += (s, e) => HandleAttack(AttackType.Modulus);
            btnStart.Click += BtnStart_Click;

            DisableAttackButtons(); // Ensure buttons are disabled on launch
        }

        // Starts the game by validating player name, initializing GameEngine,
        // and setting up UI bindings and event listeners.
        private void BtnStart_Click(object sender, EventArgs e)
        {
            string name = txtPlayerName.Text.Trim();
            if (!Regex.IsMatch(name, @"^[A-Za-z]+$"))
            {
                MessageBox.Show("Please enter a valid name (letters only).");
                return;
            }

            gameEngine = new GameEngine(name);
            gameEngine.OnLogUpdate += msg =>
            {
                lstLog.Items.Add(msg);
                lstLog.TopIndex = lstLog.Items.Count - 1; // Auto-scroll
            };
            gameEngine.OnGameOver += () =>
            {
                gameStarted = false;
                DisableAttackButtons();
                ShowScoreboard();
            };

            lblPlayerHP.Text = $"Player HP: {gameEngine.Player.HP}";
            lblEnemyName.Text = $"Enemy: {gameEngine.Enemy.Name}";
            lblEnemyHP.Text = $"Enemy HP: {gameEngine.Enemy.HP}";

            gameStarted = true;
            EnableAttackButtons();
            lstLog.Items.Clear();
            lstScoreboard.Items.Clear();
        }

        // Executes the selected attack type and updates the UI with current HP values.
        private void HandleAttack(AttackType type)
        {
            if (!gameStarted)
            {
                MessageBox.Show("Please start the game first.");
                return;
            }

            gameEngine.PerformAttack(type);
            lblPlayerHP.Text = $"Player HP: {gameEngine.Player.HP}";
            lblEnemyHP.Text = $"Enemy HP: {gameEngine.Enemy.HP}";
        }

        // Enables all attack buttons to allow player interaction.
        private void EnableAttackButtons()
        {
            btnBasic.Enabled = btnPrime.Enabled = btnModulus.Enabled = true;
        }

        // Disables all attack buttons to prevent further interaction after game over.
        private void DisableAttackButtons()
        {
            btnBasic.Enabled = btnPrime.Enabled = btnModulus.Enabled = false;
        }

        // Loads and displays the scoreboard after game completion.
        private void ShowScoreboard()
        {
            var scores = ScoreManager.LoadScores();
            lstScoreboard.Items.Clear();
            lstScoreboard.Items.Add("Scoreboard:");
            foreach (var score in scores)
  
            {
                lstScoreboard.Items.Add(score);
            }
        }

        // Placeholder for future logic when scoreboard selection changes.
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}

