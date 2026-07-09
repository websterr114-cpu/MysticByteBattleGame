using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MysticByteBattleGame.Utils;

namespace MysticByteBattleGame.UI
{
    // Partial class for MainForm.
    // Handles UI component initialization and layout for MysticByte Battle Game.
    // Author: Ryan [MysticByte]
    // Date: 2025-08-28
    partial class MainForm
    {
        // Container for designer-managed components.
        private System.ComponentModel.IContainer components = null;

        // Disposes resources used by the form.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Initializes and configures all UI components on the form.
        private void InitializeComponent()
        {
            txtPlayerName = new TextBox();
            btnStart = new Button();
            lblPlayerHP = new Label();
            lblEnemyName = new Label();
            lblEnemyHP = new Label();
            btnBasic = new Button();
            btnPrime = new Button();
            btnModulus = new Button();
            lstLog = new ListBox();
            lstScoreboard = new ListBox();
            SuspendLayout();

            // Player name input textbox
            txtPlayerName.Location = new Point(30, 38);
            txtPlayerName.Margin = new Padding(3, 4, 3, 4);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new Size(200, 27);
            txtPlayerName.TabIndex = 0;

            // Start game button
            btnStart.Location = new Point(250, 38);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 29);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start Game";
            btnStart.UseVisualStyleBackColor = true;

            // Player HP label
            lblPlayerHP.AutoSize = true;
            lblPlayerHP.Location = new Point(30, 88);
            lblPlayerHP.Name = "lblPlayerHP";
            lblPlayerHP.Size = new Size(75, 20);
            lblPlayerHP.TabIndex = 2;
            lblPlayerHP.Text = "Player HP:";

            // Enemy name label
            lblEnemyName.AutoSize = true;
            lblEnemyName.Location = new Point(30, 125);
            lblEnemyName.Name = "lblEnemyName";
            lblEnemyName.Size = new Size(100, 20);
            lblEnemyName.TabIndex = 3;
            lblEnemyName.Text = "Enemy Name:";

            // Enemy HP label
            lblEnemyHP.AutoSize = true;
            lblEnemyHP.Location = new Point(30, 162);
            lblEnemyHP.Name = "lblEnemyHP";
            lblEnemyHP.Size = new Size(79, 20);
            lblEnemyHP.TabIndex = 4;
            lblEnemyHP.Text = "Enemy HP:";

            // Basic attack button
            btnBasic.Location = new Point(30, 212);
            btnBasic.Margin = new Padding(3, 4, 3, 4);
            btnBasic.Name = "btnBasic";
            btnBasic.Size = new Size(100, 38);
            btnBasic.TabIndex = 5;
            btnBasic.Text = "Basic Strike";
            btnBasic.UseVisualStyleBackColor = true;

            // Prime attack button
            btnPrime.Location = new Point(140, 212);
            btnPrime.Margin = new Padding(3, 4, 3, 4);
            btnPrime.Name = "btnPrime";
            btnPrime.Size = new Size(100, 38);
            btnPrime.TabIndex = 6;
            btnPrime.Text = "Prime Strike";
            btnPrime.UseVisualStyleBackColor = true;

            // Modulus attack button
            btnModulus.Location = new Point(250, 212);
            btnModulus.Margin = new Padding(3, 4, 3, 4);
            btnModulus.Name = "btnModulus";
            btnModulus.Size = new Size(100, 38);
            btnModulus.TabIndex = 7;
            btnModulus.Text = "Modulus Strike";
            btnModulus.UseVisualStyleBackColor = true;

            // Battle log list box
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(30, 275);
            lstLog.Margin = new Padding(3, 4, 3, 4);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(320, 224);
            lstLog.TabIndex = 8;

            // Scoreboard list box
            lstScoreboard.FormattingEnabled = true;
            lstScoreboard.Location = new Point(399, 88);
            lstScoreboard.Name = "lstScoreboard";
            lstScoreboard.Size = new Size(150, 244);
            lstScoreboard.TabIndex = 9;
            lstScoreboard.SelectedIndexChanged += this.listBox1_SelectedIndexChanged;

            // MainForm layout and configuration
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 538);
            Controls.Add(lstScoreboard);
            Controls.Add(lstLog);
            Controls.Add(btnModulus);
            Controls.Add(btnPrime);
            Controls.Add(btnBasic);
            Controls.Add(lblEnemyHP);
            Controls.Add(lblEnemyName);
            Controls.Add(lblPlayerHP);
            Controls.Add(btnStart);
            Controls.Add(txtPlayerName);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "a";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // UI control declarations
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblPlayerHP;
        private System.Windows.Forms.Label lblEnemyName;
        private System.Windows.Forms.Label lblEnemyHP;
        private System.Windows.Forms.Button btnBasic;
        private System.Windows.Forms.Button btnPrime;
        private System.Windows.Forms.Button btnModulus;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.ListBox lstScoreboard;
    }
}


