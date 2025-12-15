using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceInvaders.Views.Alien_RPS_Form
{
    partial class RpsGameForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            pbPaper = new PictureBox();
            pbScissors = new PictureBox();
            pbRock = new PictureBox();
            pnlCenter = new Panel();
            lblTimer = new Label();
            label1 = new Label();
            lblPlayerScore = new Label();
            pnlPlayerBox = new Panel();
            pbPlayerChoice = new PictureBox();
            pnlAlienBox = new Panel();
            pbAlienChoice = new PictureBox();
            btnResult = new Button();
            lblVS = new Label();
            lblRoundTitle = new Label();
            pnlRight = new Panel();
            btnGoBack = new Button();
            btLeaderboards = new Button();
            pbAlienPortrait = new PictureBox();
            pnlAlienInfo = new Panel();
            lblTemp = new Label();
            lblAlienEnemyDetected = new Label();
            lblAlienInfo = new Label();
            pnlThreat = new Panel();
            lblPowerups = new Label();
            lblPotion = new Label();
            lblGamble = new Label();
            lblShield1 = new Label();
            pbPotionPowerup = new PictureBox();
            pbShield1 = new PictureBox();
            pbGamble = new PictureBox();
            pnlShieldGlow = new Panel();
            pnlGambleGlow = new Panel();
            pnlLeft.SuspendLayout();
            ((ISupportInitialize)pbPaper).BeginInit();
            ((ISupportInitialize)pbScissors).BeginInit();
            ((ISupportInitialize)pbRock).BeginInit();
            pnlCenter.SuspendLayout();
            pnlPlayerBox.SuspendLayout();
            ((ISupportInitialize)pbPlayerChoice).BeginInit();
            pnlAlienBox.SuspendLayout();
            ((ISupportInitialize)pbAlienChoice).BeginInit();
            pnlRight.SuspendLayout();
            ((ISupportInitialize)pbAlienPortrait).BeginInit();
            pnlAlienInfo.SuspendLayout();
            ((ISupportInitialize)pbPotionPowerup).BeginInit();
            ((ISupportInitialize)pbShield1).BeginInit();
            ((ISupportInitialize)pbGamble).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(15, 25, 40);
            pnlLeft.Controls.Add(pbPaper);
            pnlLeft.Controls.Add(pbScissors);
            pnlLeft.Controls.Add(pbRock);
            pnlLeft.Location = new Point(41, 52);
            pnlLeft.Margin = new Padding(4, 3, 4, 3);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(245, 750);
            pnlLeft.TabIndex = 0;
            // 
            // pbPaper
            // 
            pbPaper.BackColor = Color.FromArgb(8, 18, 30);
            pbPaper.Image = Properties.Resources.rps_paper;
            pbPaper.Location = new Point(15, 277);
            pbPaper.Margin = new Padding(4, 3, 4, 3);
            pbPaper.Name = "pbPaper";
            pbPaper.Size = new Size(212, 201);
            pbPaper.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPaper.TabIndex = 2;
            pbPaper.TabStop = false;
            // 
            // pbScissors
            // 
            pbScissors.BackColor = Color.FromArgb(8, 18, 30);
            pbScissors.Image = Properties.Resources.rps_scissor;
            pbScissors.Location = new Point(15, 524);
            pbScissors.Margin = new Padding(4, 3, 4, 3);
            pbScissors.Name = "pbScissors";
            pbScissors.Size = new Size(212, 201);
            pbScissors.SizeMode = PictureBoxSizeMode.StretchImage;
            pbScissors.TabIndex = 4;
            pbScissors.TabStop = false;
            // 
            // pbRock
            // 
            pbRock.BackColor = Color.FromArgb(8, 18, 30);
            pbRock.Image = Properties.Resources.rps_rock;
            pbRock.Location = new Point(15, 29);
            pbRock.Margin = new Padding(4, 3, 4, 3);
            pbRock.Name = "pbRock";
            pbRock.Size = new Size(212, 201);
            pbRock.SizeMode = PictureBoxSizeMode.StretchImage;
            pbRock.TabIndex = 0;
            pbRock.TabStop = false;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.FromArgb(10, 16, 28);
            pnlCenter.Controls.Add(lblTimer);
            pnlCenter.Controls.Add(label1);
            pnlCenter.Controls.Add(lblPlayerScore);
            pnlCenter.Controls.Add(pnlPlayerBox);
            pnlCenter.Controls.Add(pnlAlienBox);
            pnlCenter.Controls.Add(btnResult);
            pnlCenter.Controls.Add(lblVS);
            pnlCenter.Controls.Add(lblRoundTitle);
            pnlCenter.Location = new Point(313, 58);
            pnlCenter.Margin = new Padding(4, 3, 4, 3);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Size = new Size(840, 554);
            pnlCenter.TabIndex = 1;
            // 
            // lblTimer
            // 
            lblTimer.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTimer.ForeColor = Color.FromArgb(140, 220, 220);
            lblTimer.Location = new Point(189, 103);
            lblTimer.Margin = new Padding(4, 0, 4, 0);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(477, 29);
            lblTimer.TabIndex = 7;
            lblTimer.Text = "TIMER HERE";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(140, 220, 220);
            label1.Location = new Point(625, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(196, 29);
            label1.TabIndex = 6;
            label1.Text = "Alien Score Here";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPlayerScore
            // 
            lblPlayerScore.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPlayerScore.ForeColor = Color.FromArgb(140, 220, 220);
            lblPlayerScore.Location = new Point(31, 44);
            lblPlayerScore.Margin = new Padding(4, 0, 4, 0);
            lblPlayerScore.Name = "lblPlayerScore";
            lblPlayerScore.Size = new Size(181, 29);
            lblPlayerScore.TabIndex = 1;
            lblPlayerScore.Text = "PlayerScore here";
            lblPlayerScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlPlayerBox
            // 
            pnlPlayerBox.BackColor = Color.FromArgb(8, 18, 30);
            pnlPlayerBox.Controls.Add(pbPlayerChoice);
            pnlPlayerBox.Location = new Point(54, 144);
            pnlPlayerBox.Margin = new Padding(4, 3, 4, 3);
            pnlPlayerBox.Name = "pnlPlayerBox";
            pnlPlayerBox.Size = new Size(292, 288);
            pnlPlayerBox.TabIndex = 2;
            // 
            // pbPlayerChoice
            // 
            pbPlayerChoice.Image = Properties.Resources.default_player_move;
            pbPlayerChoice.Location = new Point(18, 17);
            pbPlayerChoice.Margin = new Padding(4, 3, 4, 3);
            pbPlayerChoice.Name = "pbPlayerChoice";
            pbPlayerChoice.Size = new Size(257, 254);
            pbPlayerChoice.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPlayerChoice.TabIndex = 0;
            pbPlayerChoice.TabStop = false;
            // 
            // pnlAlienBox
            // 
            pnlAlienBox.BackColor = Color.FromArgb(8, 18, 30);
            pnlAlienBox.Controls.Add(pbAlienChoice);
            pnlAlienBox.Location = new Point(505, 144);
            pnlAlienBox.Margin = new Padding(4, 3, 4, 3);
            pnlAlienBox.Name = "pnlAlienBox";
            pnlAlienBox.Size = new Size(292, 288);
            pnlAlienBox.TabIndex = 4;
            pnlAlienBox.Paint += pnlAlienBox_Paint;
            // 
            // pbAlienChoice
            // 
            pbAlienChoice.Image = Properties.Resources.default_alien_move;
            pbAlienChoice.Location = new Point(19, 18);
            pbAlienChoice.Margin = new Padding(4, 3, 4, 3);
            pbAlienChoice.Name = "pbAlienChoice";
            pbAlienChoice.Size = new Size(257, 254);
            pbAlienChoice.SizeMode = PictureBoxSizeMode.Zoom;
            pbAlienChoice.TabIndex = 0;
            pbAlienChoice.TabStop = false;
            // 
            // btnResult
            // 
            btnResult.BackColor = Color.FromArgb(10, 25, 38);
            btnResult.FlatAppearance.BorderColor = Color.FromArgb(67, 222, 202);
            btnResult.FlatAppearance.BorderSize = 2;
            btnResult.FlatStyle = FlatStyle.Flat;
            btnResult.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            btnResult.ForeColor = Color.FromArgb(67, 222, 202);
            btnResult.Location = new Point(128, 456);
            btnResult.Margin = new Padding(4, 3, 4, 3);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(583, 75);
            btnResult.TabIndex = 5;
            btnResult.Text = "RESULT";
            btnResult.UseVisualStyleBackColor = false;
            // 
            // lblVS
            // 
            lblVS.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            lblVS.ForeColor = Color.FromArgb(67, 222, 202);
            lblVS.Location = new Point(337, 231);
            lblVS.Margin = new Padding(4, 0, 4, 0);
            lblVS.Name = "lblVS";
            lblVS.Size = new Size(184, 97);
            lblVS.TabIndex = 3;
            lblVS.Text = "VS";
            lblVS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRoundTitle
            // 
            lblRoundTitle.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            lblRoundTitle.ForeColor = Color.FromArgb(67, 222, 202);
            lblRoundTitle.Location = new Point(54, 10);
            lblRoundTitle.Margin = new Padding(4, 0, 4, 0);
            lblRoundTitle.Name = "lblRoundTitle";
            lblRoundTitle.Size = new Size(761, 92);
            lblRoundTitle.TabIndex = 0;
            lblRoundTitle.Text = "ROUND 1";
            lblRoundTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(12, 20, 34);
            pnlRight.Controls.Add(btnGoBack);
            pnlRight.Controls.Add(btLeaderboards);
            pnlRight.Controls.Add(pbAlienPortrait);
            pnlRight.Controls.Add(pnlAlienInfo);
            pnlRight.Location = new Point(1184, 52);
            pnlRight.Margin = new Padding(4, 3, 4, 3);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(292, 750);
            pnlRight.TabIndex = 2;
            // 
            // btnGoBack
            // 
            btnGoBack.BackColor = Color.FromArgb(10, 25, 38);
            btnGoBack.FlatAppearance.BorderColor = Color.FromArgb(67, 222, 202);
            btnGoBack.FlatAppearance.BorderSize = 2;
            btnGoBack.FlatStyle = FlatStyle.Flat;
            btnGoBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGoBack.ForeColor = Color.FromArgb(67, 222, 202);
            btnGoBack.Location = new Point(47, 667);
            btnGoBack.Margin = new Padding(4, 3, 4, 3);
            btnGoBack.Name = "btnGoBack";
            btnGoBack.Size = new Size(198, 55);
            btnGoBack.TabIndex = 3;
            btnGoBack.Text = "GO BACK";
            btnGoBack.UseVisualStyleBackColor = false;
            btnGoBack.Click += btnGoBack_Click;
            // 
            // btLeaderboards
            // 
            btLeaderboards.BackColor = Color.FromArgb(10, 25, 38);
            btLeaderboards.FlatAppearance.BorderColor = Color.FromArgb(67, 222, 202);
            btLeaderboards.FlatAppearance.BorderSize = 2;
            btLeaderboards.FlatStyle = FlatStyle.Flat;
            btLeaderboards.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btLeaderboards.ForeColor = Color.FromArgb(67, 222, 202);
            btLeaderboards.Location = new Point(47, 599);
            btLeaderboards.Margin = new Padding(4, 3, 4, 3);
            btLeaderboards.Name = "btLeaderboards";
            btLeaderboards.Size = new Size(198, 55);
            btLeaderboards.TabIndex = 4;
            btLeaderboards.Text = "LEADERBOARDS";
            btLeaderboards.UseVisualStyleBackColor = false;
            btLeaderboards.Click += btLeaderboards_Click;
            // 
            // pbAlienPortrait
            // 
            pbAlienPortrait.BackColor = Color.FromArgb(8, 18, 30);
            pbAlienPortrait.Location = new Point(26, 20);
            pbAlienPortrait.Margin = new Padding(4, 3, 4, 3);
            pbAlienPortrait.Name = "pbAlienPortrait";
            pbAlienPortrait.Size = new Size(247, 407);
            pbAlienPortrait.SizeMode = PictureBoxSizeMode.StretchImage;
            pbAlienPortrait.TabIndex = 0;
            pbAlienPortrait.TabStop = false;
            pbAlienPortrait.Click += pbAlienPortrait_Click;
            // 
            // pnlAlienInfo
            // 
            pnlAlienInfo.BackColor = Color.FromArgb(12, 20, 34);
            pnlAlienInfo.Controls.Add(lblTemp);
            pnlAlienInfo.Controls.Add(lblAlienEnemyDetected);
            pnlAlienInfo.Controls.Add(lblAlienInfo);
            pnlAlienInfo.ForeColor = Color.Transparent;
            pnlAlienInfo.Location = new Point(14, 434);
            pnlAlienInfo.Margin = new Padding(4, 3, 4, 3);
            pnlAlienInfo.Name = "pnlAlienInfo";
            pnlAlienInfo.Size = new Size(262, 150);
            pnlAlienInfo.TabIndex = 8;
            pnlAlienInfo.Paint += pnlAlienInfo_Paint;
            // 
            // lblTemp
            // 
            lblTemp.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTemp.ForeColor = Color.FromArgb(140, 220, 220);
            lblTemp.Location = new Point(13, 44);
            lblTemp.Margin = new Padding(4, 0, 4, 0);
            lblTemp.Name = "lblTemp";
            lblTemp.Size = new Size(240, 46);
            lblTemp.TabIndex = 9;
            lblTemp.Text = "WIGGLETON \n";
            lblTemp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAlienEnemyDetected
            // 
            lblAlienEnemyDetected.BackColor = Color.Transparent;
            lblAlienEnemyDetected.Font = new Font("Segoe UI Black", 13F, FontStyle.Bold);
            lblAlienEnemyDetected.ForeColor = Color.Red;
            lblAlienEnemyDetected.Location = new Point(18, 8);
            lblAlienEnemyDetected.Margin = new Padding(4, 0, 4, 0);
            lblAlienEnemyDetected.Name = "lblAlienEnemyDetected";
            lblAlienEnemyDetected.Size = new Size(222, 36);
            lblAlienEnemyDetected.TabIndex = 1;
            lblAlienEnemyDetected.Text = "THREAT DETECTED";
            lblAlienEnemyDetected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAlienInfo
            // 
            lblAlienInfo.Font = new Font("Segoe UI", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAlienInfo.ForeColor = Color.FromArgb(140, 220, 220);
            lblAlienInfo.Location = new Point(19, 92);
            lblAlienInfo.Margin = new Padding(4, 0, 4, 0);
            lblAlienInfo.Name = "lblAlienInfo";
            lblAlienInfo.Size = new Size(231, 36);
            lblAlienInfo.TabIndex = 8;
            lblAlienInfo.Text = "XENOTYPE: BISAYAX";
            lblAlienInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlThreat
            // 
            pnlThreat.BackColor = Color.FromArgb(5, 10, 18);
            pnlThreat.ForeColor = Color.Transparent;
            pnlThreat.Location = new Point(408, 639);
            pnlThreat.Margin = new Padding(4, 3, 4, 3);
            pnlThreat.Name = "pnlThreat";
            pnlThreat.Size = new Size(194, 171);
            pnlThreat.TabIndex = 5;
            pnlThreat.Paint += pnlThreat_Paint;
            // 
            // lblPowerups
            // 
            lblPowerups.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPowerups.ForeColor = Color.FromArgb(67, 222, 202);
            lblPowerups.Location = new Point(643, 614);
            lblPowerups.Margin = new Padding(4, 0, 4, 0);
            lblPowerups.Name = "lblPowerups";
            lblPowerups.Size = new Size(216, 22);
            lblPowerups.TabIndex = 7;
            lblPowerups.Text = "POWERUPS";
            lblPowerups.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPotion
            // 
            lblPotion.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPotion.ForeColor = Color.FromArgb(67, 222, 202);
            lblPotion.Location = new Point(413, 816);
            lblPotion.Margin = new Padding(4, 0, 4, 0);
            lblPotion.Name = "lblPotion";
            lblPotion.Size = new Size(175, 29);
            lblPotion.TabIndex = 9;
            lblPotion.Text = "POTION";
            lblPotion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGamble
            // 
            lblGamble.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblGamble.ForeColor = Color.FromArgb(67, 222, 202);
            lblGamble.Location = new Point(904, 813);
            lblGamble.Margin = new Padding(4, 0, 4, 0);
            lblGamble.Name = "lblGamble";
            lblGamble.Size = new Size(175, 29);
            lblGamble.TabIndex = 13;
            lblGamble.Text = "GAMBLE";
            lblGamble.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblShield1
            // 
            lblShield1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblShield1.ForeColor = Color.FromArgb(67, 222, 202);
            lblShield1.Location = new Point(663, 816);
            lblShield1.Margin = new Padding(4, 0, 4, 0);
            lblShield1.Name = "lblShield1";
            lblShield1.Size = new Size(175, 27);
            lblShield1.TabIndex = 11;
            lblShield1.Text = "SHIELD";
            lblShield1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbPotionPowerup
            // 
            pbPotionPowerup.BackColor = Color.FromArgb(8, 18, 30);
            pbPotionPowerup.Image = Properties.Resources.pu_potion;
            pbPotionPowerup.Location = new Point(418, 647);
            pbPotionPowerup.Margin = new Padding(4, 3, 4, 3);
            pbPotionPowerup.Name = "pbPotionPowerup";
            pbPotionPowerup.Size = new Size(175, 155);
            pbPotionPowerup.SizeMode = PictureBoxSizeMode.Zoom;
            pbPotionPowerup.TabIndex = 8;
            pbPotionPowerup.TabStop = false;
            // 
            // pbShield1
            // 
            pbShield1.BackColor = Color.FromArgb(8, 18, 30);
            pbShield1.Image = Properties.Resources.pu_shield;
            pbShield1.Location = new Point(663, 647);
            pbShield1.Margin = new Padding(4, 3, 4, 3);
            pbShield1.Name = "pbShield1";
            pbShield1.Size = new Size(175, 155);
            pbShield1.SizeMode = PictureBoxSizeMode.StretchImage;
            pbShield1.TabIndex = 10;
            pbShield1.TabStop = false;
            // 
            // pbGamble
            // 
            pbGamble.BackColor = Color.FromArgb(8, 18, 30);
            pbGamble.Image = Properties.Resources.pu_gamble;
            pbGamble.Location = new Point(904, 647);
            pbGamble.Margin = new Padding(4, 3, 4, 3);
            pbGamble.Name = "pbGamble";
            pbGamble.Size = new Size(175, 155);
            pbGamble.SizeMode = PictureBoxSizeMode.StretchImage;
            pbGamble.TabIndex = 12;
            pbGamble.TabStop = false;
            // 
            // pnlShieldGlow
            // 
            pnlShieldGlow.BackColor = Color.FromArgb(5, 10, 18);
            pnlShieldGlow.ForeColor = Color.Transparent;
            pnlShieldGlow.Location = new Point(653, 639);
            pnlShieldGlow.Margin = new Padding(4, 3, 4, 3);
            pnlShieldGlow.Name = "pnlShieldGlow";
            pnlShieldGlow.Size = new Size(194, 171);
            pnlShieldGlow.TabIndex = 6;
            // 
            // pnlGambleGlow
            // 
            pnlGambleGlow.BackColor = Color.FromArgb(5, 10, 18);
            pnlGambleGlow.ForeColor = Color.Transparent;
            pnlGambleGlow.Location = new Point(894, 639);
            pnlGambleGlow.Margin = new Padding(4, 3, 4, 3);
            pnlGambleGlow.Name = "pnlGambleGlow";
            pnlGambleGlow.Size = new Size(194, 171);
            pnlGambleGlow.TabIndex = 7;
            // 
            // RpsGameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(5, 10, 18);
            ClientSize = new Size(1517, 865);
            Controls.Add(pnlLeft);
            Controls.Add(pbPotionPowerup);
            Controls.Add(pnlCenter);
            Controls.Add(pnlThreat);
            Controls.Add(pbShield1);
            Controls.Add(pnlRight);
            Controls.Add(lblPotion);
            Controls.Add(pbGamble);
            Controls.Add(lblGamble);
            Controls.Add(lblShield1);
            Controls.Add(lblPowerups);
            Controls.Add(pnlShieldGlow);
            Controls.Add(pnlGambleGlow);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "RpsGameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RpsGameForm";
            Load += RpsGameForm_Load;
            pnlLeft.ResumeLayout(false);
            ((ISupportInitialize)pbPaper).EndInit();
            ((ISupportInitialize)pbScissors).EndInit();
            ((ISupportInitialize)pbRock).EndInit();
            pnlCenter.ResumeLayout(false);
            pnlPlayerBox.ResumeLayout(false);
            ((ISupportInitialize)pbPlayerChoice).EndInit();
            pnlAlienBox.ResumeLayout(false);
            ((ISupportInitialize)pbAlienChoice).EndInit();
            pnlRight.ResumeLayout(false);
            ((ISupportInitialize)pbAlienPortrait).EndInit();
            pnlAlienInfo.ResumeLayout(false);
            ((ISupportInitialize)pbPotionPowerup).EndInit();
            ((ISupportInitialize)pbShield1).EndInit();
            ((ISupportInitialize)pbGamble).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.PictureBox pbPaper;
        private System.Windows.Forms.PictureBox pbScissors;
        private System.Windows.Forms.PictureBox pbRock;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPlayerScore;
        private System.Windows.Forms.Panel pnlPlayerBox;
        private System.Windows.Forms.PictureBox pbPlayerChoice;
        private System.Windows.Forms.Panel pnlAlienBox;
        private System.Windows.Forms.PictureBox pbAlienChoice;
        private System.Windows.Forms.Button btnResult;
        private System.Windows.Forms.Label lblVS;
        private System.Windows.Forms.Label lblRoundTitle;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Button btnGoBack;
        private System.Windows.Forms.Button btLeaderboards;
        private System.Windows.Forms.PictureBox pbAlienPortrait;
        private System.Windows.Forms.Panel pnlAlienInfo;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblAlienEnemyDetected;
        private System.Windows.Forms.Label lblAlienInfo;
        private System.Windows.Forms.Panel pnlThreat;
        private System.Windows.Forms.Label lblPowerups;
        private System.Windows.Forms.Label lblPotion;
        private System.Windows.Forms.Label lblGamble;
        private System.Windows.Forms.Label lblShield1;
        private System.Windows.Forms.PictureBox pbPotionPowerup;
        private System.Windows.Forms.PictureBox pbShield1;
        private System.Windows.Forms.PictureBox pbGamble;
        private System.Windows.Forms.Panel pnlShieldGlow;
        private System.Windows.Forms.Panel pnlGambleGlow;
    }
}
