// put this at the top with the other using lines
using System.Windows.Forms;
using SpaceInvaders.Properties;

// and set the namespace to:
namespace SpaceInvaders.Views.GAMES.TicTacToe_Form
{
    public partial class TicTacToe : Form
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TicTacToe));
            this.label1 = new System.Windows.Forms.Label();
            this.lblPlayer = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.Panel();
            this.btn1 = new System.Windows.Forms.Button();
            this.btnResetGame = new Guna.UI2.WinForms.Guna2Button();
            this.btnRestartMatch = new Guna.UI2.WinForms.Guna2Button();
            this.lblPowerups = new System.Windows.Forms.Label();
            this.btnPUHeal = new System.Windows.Forms.Button();
            this.btnPUDisrupt = new System.Windows.Forms.Button();
            this.btnPUScan = new System.Windows.Forms.Button();
            this.lblAlienAbility = new System.Windows.Forms.Label();
            this.lblAlienAbilityDesc = new System.Windows.Forms.Label();
            this.dgvTicTacToeLeaderboard = new System.Windows.Forms.DataGridView();
            this.Player = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalWins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalXp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicTacToeLeaderboard)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Stencil", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(789, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 33);
            this.label1.TabIndex = 10;
            this.label1.Text = "Turn";
            // 
            // lblPlayer
            // 
            this.lblPlayer.AutoSize = true;
            this.lblPlayer.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer.Font = new System.Drawing.Font("Stencil", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer.ForeColor = System.Drawing.Color.White;
            this.lblPlayer.Location = new System.Drawing.Point(789, 213);
            this.lblPlayer.Name = "lblPlayer";
            this.lblPlayer.Size = new System.Drawing.Size(149, 33);
            this.lblPlayer.TabIndex = 11;
            this.lblPlayer.Tag = "player 1";
            this.lblPlayer.Text = "Player 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Stencil", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(789, 266);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 33);
            this.label3.TabIndex = 13;
            this.label3.Text = "Winner";
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.BackColor = System.Drawing.Color.Transparent;
            this.lblWinner.Font = new System.Drawing.Font("Stencil", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.White;
            this.lblWinner.Location = new System.Drawing.Point(789, 330);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(204, 33);
            this.lblWinner.TabIndex = 15;
            this.lblWinner.Text = "In progress";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(332, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(239, 45);
            this.label2.TabIndex = 17;
            this.label2.Text = "Tic-Tac-Toe";
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Image = ((System.Drawing.Image)(resources.GetObject("btn9.Image")));
            this.btn9.Location = new System.Drawing.Point(364, 317);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(103, 93);
            this.btn9.TabIndex = 54;
            this.btn9.Tag = "?";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.btnClick);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Image = ((System.Drawing.Image)(resources.GetObject("btn8.Image")));
            this.btn8.Location = new System.Drawing.Point(219, 317);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(103, 93);
            this.btn8.TabIndex = 53;
            this.btn8.Tag = "?";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.btnClick);
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Image = ((System.Drawing.Image)(resources.GetObject("btn7.Image")));
            this.btn7.Location = new System.Drawing.Point(81, 317);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(103, 93);
            this.btn7.TabIndex = 52;
            this.btn7.Tag = "?";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.btnClick);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Image = ((System.Drawing.Image)(resources.GetObject("btn6.Image")));
            this.btn6.Location = new System.Drawing.Point(364, 189);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(103, 93);
            this.btn6.TabIndex = 51;
            this.btn6.Tag = "?";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.btnClick);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Image = ((System.Drawing.Image)(resources.GetObject("btn5.Image")));
            this.btn5.Location = new System.Drawing.Point(219, 189);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(103, 93);
            this.btn5.TabIndex = 50;
            this.btn5.Tag = "?";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btnClick);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Image = ((System.Drawing.Image)(resources.GetObject("btn4.Image")));
            this.btn4.Location = new System.Drawing.Point(81, 189);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(103, 93);
            this.btn4.TabIndex = 49;
            this.btn4.Tag = "?";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btnClick);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Image = ((System.Drawing.Image)(resources.GetObject("btn3.Image")));
            this.btn3.Location = new System.Drawing.Point(364, 63);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(103, 93);
            this.btn3.TabIndex = 48;
            this.btn3.Tag = "?";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btnClick);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Image = ((System.Drawing.Image)(resources.GetObject("btn2.Image")));
            this.btn2.Location = new System.Drawing.Point(219, 63);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(103, 93);
            this.btn2.TabIndex = 47;
            this.btn2.Tag = "?";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btnClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn1);
            this.groupBox1.Controls.Add(this.btn7);
            this.groupBox1.Controls.Add(this.btn9);
            this.groupBox1.Controls.Add(this.btn8);
            this.groupBox1.Controls.Add(this.btn2);
            this.groupBox1.Controls.Add(this.btn3);
            this.groupBox1.Controls.Add(this.btn6);
            this.groupBox1.Controls.Add(this.btn4);
            this.groupBox1.Controls.Add(this.btn5);
            this.groupBox1.Location = new System.Drawing.Point(197, 129);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(556, 478);
            this.groupBox1.TabIndex = 56;
            this.groupBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.groupBox1_Paint);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Image = global::SpaceInvaders.Properties.Resources.question_mark_96;
            this.btn1.Location = new System.Drawing.Point(81, 63);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(103, 93);
            this.btn1.TabIndex = 55;
            this.btn1.Tag = "?";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btnClick);
            // 
            // btnResetGame
            // 
            this.btnResetGame.BorderRadius = 6;
            this.btnResetGame.FillColor = System.Drawing.Color.Transparent;
            this.btnResetGame.Font = new System.Drawing.Font("Segoe UI", 13.8F);
            this.btnResetGame.ForeColor = System.Drawing.Color.White;
            this.btnResetGame.Location = new System.Drawing.Point(783, 392);
            this.btnResetGame.Name = "btnResetGame";
            this.btnResetGame.Size = new System.Drawing.Size(210, 65);
            this.btnResetGame.TabIndex = 57;
            this.btnResetGame.Text = "Reset Match";
            this.btnResetGame.Click += new System.EventHandler(this.btnResetGame_Click_1);
            // 
            // btnRestartMatch
            // 
            this.btnRestartMatch.BorderRadius = 6;
            this.btnRestartMatch.FillColor = System.Drawing.Color.Transparent;
            this.btnRestartMatch.Font = new System.Drawing.Font("Segoe UI", 13.8F);
            this.btnRestartMatch.ForeColor = System.Drawing.Color.White;
            this.btnRestartMatch.Location = new System.Drawing.Point(555, 392);
            this.btnRestartMatch.Name = "btnRestartMatch";
            this.btnRestartMatch.Size = new System.Drawing.Size(210, 65);
            this.btnRestartMatch.TabIndex = 64;
            this.btnRestartMatch.Text = "Restart Match";
            this.btnRestartMatch.Click += new System.EventHandler(this.btnRestartMatch_Click);
            // 
            // lblPowerups
            // 
            this.lblPowerups.AutoSize = true;
            this.lblPowerups.BackColor = System.Drawing.Color.Transparent;
            this.lblPowerups.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPowerups.ForeColor = System.Drawing.Color.White;
            this.lblPowerups.Location = new System.Drawing.Point(22, 160);
            this.lblPowerups.Name = "lblPowerups";
            this.lblPowerups.Size = new System.Drawing.Size(90, 20);
            this.lblPowerups.TabIndex = 58;
            this.lblPowerups.Text = "POWERUPS";
            // 
            // btnPUHeal
            // 
            this.btnPUHeal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(18)))), ((int)(((byte)(32)))));
            this.btnPUHeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPUHeal.Image = global::SpaceInvaders.Properties.Resources.IconBait;
            this.btnPUHeal.Location = new System.Drawing.Point(44, 200);
            this.btnPUHeal.Name = "btnPUHeal";
            this.btnPUHeal.Size = new System.Drawing.Size(106, 99);
            this.btnPUHeal.TabIndex = 59;
            this.btnPUHeal.UseVisualStyleBackColor = false;
            this.btnPUHeal.Click += new System.EventHandler(this.PuBait_Click);
            // 
            // btnPUDisrupt
            // 
            this.btnPUDisrupt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(18)))), ((int)(((byte)(32)))));
            this.btnPUDisrupt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPUDisrupt.Image = global::SpaceInvaders.Properties.Resources.IconLockdown;
            this.btnPUDisrupt.Location = new System.Drawing.Point(44, 330);
            this.btnPUDisrupt.Name = "btnPUDisrupt";
            this.btnPUDisrupt.Size = new System.Drawing.Size(106, 99);
            this.btnPUDisrupt.TabIndex = 60;
            this.btnPUDisrupt.UseVisualStyleBackColor = false;
            this.btnPUDisrupt.Click += new System.EventHandler(this.PuLockdown_Click);
            // 
            // btnPUScan
            // 
            this.btnPUScan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(18)))), ((int)(((byte)(32)))));
            this.btnPUScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPUScan.Image = global::SpaceInvaders.Properties.Resources.IconRewind;
            this.btnPUScan.Location = new System.Drawing.Point(44, 462);
            this.btnPUScan.Name = "btnPUScan";
            this.btnPUScan.Size = new System.Drawing.Size(106, 99);
            this.btnPUScan.TabIndex = 61;
            this.btnPUScan.UseVisualStyleBackColor = false;
            this.btnPUScan.Click += new System.EventHandler(this.PuRewind_Click);
            // 
            // lblAlienAbility
            // 
            this.lblAlienAbility.AutoSize = true;
            this.lblAlienAbility.BackColor = System.Drawing.Color.Transparent;
            this.lblAlienAbility.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlienAbility.ForeColor = System.Drawing.Color.White;
            this.lblAlienAbility.Location = new System.Drawing.Point(779, 108);
            this.lblAlienAbility.Name = "lblAlienAbility";
            this.lblAlienAbility.Size = new System.Drawing.Size(153, 20);
            this.lblAlienAbility.TabIndex = 62;
            this.lblAlienAbility.Text = "ALIEN ABILITY: EMP";
            // 
            // lblAlienAbilityDesc
            // 
            this.lblAlienAbilityDesc.AutoSize = true;
            this.lblAlienAbilityDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblAlienAbilityDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAlienAbilityDesc.ForeColor = System.Drawing.Color.White;
            this.lblAlienAbilityDesc.Location = new System.Drawing.Point(779, 130);
            this.lblAlienAbilityDesc.Name = "lblAlienAbilityDesc";
            this.lblAlienAbilityDesc.Size = new System.Drawing.Size(0, 19);
            this.lblAlienAbilityDesc.TabIndex = 63;
            // 
            // dgvTicTacToeLeaderboard
            // 
            this.dgvTicTacToeLeaderboard.AllowUserToAddRows = false;
            this.dgvTicTacToeLeaderboard.AllowUserToDeleteRows = false;
            this.dgvTicTacToeLeaderboard.AllowUserToResizeColumns = false;
            this.dgvTicTacToeLeaderboard.AllowUserToResizeRows = false;
            this.dgvTicTacToeLeaderboard.ColumnHeadersHeight = 29;
            this.dgvTicTacToeLeaderboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTicTacToeLeaderboard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Player,
            this.TotalWins,
            this.TotalXp});
            this.dgvTicTacToeLeaderboard.Location = new System.Drawing.Point(795, 446);
            this.dgvTicTacToeLeaderboard.MultiSelect = false;
            this.dgvTicTacToeLeaderboard.Name = "dgvTicTacToeLeaderboard";
            this.dgvTicTacToeLeaderboard.ReadOnly = true;
            this.dgvTicTacToeLeaderboard.RowHeadersWidth = 51;
            this.dgvTicTacToeLeaderboard.RowTemplate.Height = 24;
            this.dgvTicTacToeLeaderboard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTicTacToeLeaderboard.Size = new System.Drawing.Size(240, 150);
            this.dgvTicTacToeLeaderboard.TabIndex = 65;
            // 
            // Player
            // 
            this.Player.HeaderText = "Player";
            this.Player.MinimumWidth = 6;
            this.Player.Name = "Player";
            this.Player.ReadOnly = true;
            this.Player.Width = 125;
            // 
            // TotalWins
            // 
            this.TotalWins.HeaderText = "Total Wins";
            this.TotalWins.MinimumWidth = 6;
            this.TotalWins.Name = "TotalWins";
            this.TotalWins.ReadOnly = true;
            this.TotalWins.Width = 125;
            // 
            // TotalXp
            // 
            this.TotalXp.HeaderText = "Total Xp";
            this.TotalXp.MinimumWidth = 6;
            this.TotalXp.Name = "TotalXp";
            this.TotalXp.ReadOnly = true;
            this.TotalXp.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(12)))), ((int)(((byte)(22)))));
            this.ClientSize = new System.Drawing.Size(1054, 619);
            this.Controls.Add(this.dgvTicTacToeLeaderboard);
            this.Controls.Add(this.btnRestartMatch);
            this.Controls.Add(this.lblAlienAbility);
            this.Controls.Add(this.lblAlienAbilityDesc);
            this.Controls.Add(this.btnPUScan);
            this.Controls.Add(this.btnPUDisrupt);
            this.Controls.Add(this.btnPUHeal);
            this.Controls.Add(this.lblPowerups);
            this.Controls.Add(this.btnResetGame);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPlayer);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "AliensVsPlayer";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTicTacToeLeaderboard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPlayer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Panel groupBox1;
        private Guna.UI2.WinForms.Guna2Button btnResetGame;
        private Guna.UI2.WinForms.Guna2Button btnRestartMatch;
        private System.Windows.Forms.Button btn1;

        private System.Windows.Forms.Label lblPowerups;
        private System.Windows.Forms.Button btnPUHeal;
        private System.Windows.Forms.Button btnPUDisrupt;
        private System.Windows.Forms.Button btnPUScan;
        private System.Windows.Forms.Label lblAlienAbility;
        private System.Windows.Forms.Label lblAlienAbilityDesc;
        private DataGridView dgvTicTacToeLeaderboard;
        private DataGridViewTextBoxColumn Player;
        private DataGridViewTextBoxColumn TotalWins;
        private DataGridViewTextBoxColumn TotalXp;
    }
}
