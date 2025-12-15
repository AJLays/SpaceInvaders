namespace SpaceInvaders
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pbGifBackground = new PictureBox();
            pnlCard = new Panel();
            lblHudTitle = new Label();
            pnlProfile = new Panel();
            picAvatar = new PictureBox();
            lblWelcome = new Label();
            lblRank = new Label();
            lblXP = new Label();
            lblSub = new Label();
            pnlMission = new Panel();
            lblMissionHeader = new Label();
            lblMissionObjective = new Label(); // ✅ NEW
            btnDeploy = new Button();
            btnMIA = new Button();
            pnlSideTopActions = new Panel();
            lblSideTopHeader = new Label();
            pnlSideBottomActions = new Panel();
            lblSideBottomHeader = new Label();
            pnlQuestStrip = new Panel();
            lblQuestStripTitle = new Label();
            btnQuest1 = new Button();
            btnQuest2 = new Button();
            btnQuest3 = new Button();
            pnlTime = new Panel();
            lblTimeHeader = new Label();
            lblTimeValue = new Label();
            pnlStatus = new Panel();
            lblStatusHeader = new Label();
            pbStatusArc = new ProgressBar();
            lblCritical = new Label();
            pnlLogs = new Panel();
            lblLogsHeader = new Label();
            pbAdminLogo = new PictureBox();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).BeginInit();
            pnlCard.SuspendLayout();
            pnlProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            pnlMission.SuspendLayout();
            pnlSideTopActions.SuspendLayout();
            pnlSideBottomActions.SuspendLayout();
            pnlQuestStrip.SuspendLayout();
            pnlTime.SuspendLayout();
            pnlStatus.SuspendLayout();
            pnlLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbAdminLogo).BeginInit();
            SuspendLayout();
            // 
            // pbGifBackground
            // 
            pbGifBackground.Dock = DockStyle.Fill;
            pbGifBackground.Location = new Point(0, 0);
            pbGifBackground.Name = "pbGifBackground";
            pbGifBackground.Size = new Size(1280, 720);
            pbGifBackground.SizeMode = PictureBoxSizeMode.StretchImage;
            pbGifBackground.TabIndex = 999;
            pbGifBackground.TabStop = false;
            pbGifBackground.Visible = false;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.FromArgb(7, 22, 28);
            pnlCard.Controls.Add(lblHudTitle);
            pnlCard.Controls.Add(pnlProfile);
            pnlCard.Controls.Add(pnlMission);
            pnlCard.Controls.Add(pnlSideTopActions);
            pnlCard.Controls.Add(pnlSideBottomActions);
            pnlCard.Controls.Add(pnlQuestStrip);
            pnlCard.Controls.Add(pnlTime);
            pnlCard.Controls.Add(pnlStatus);
            pnlCard.Controls.Add(pnlLogs);
            pnlCard.Controls.Add(btnLogout);
            pnlCard.Location = new Point(46, 35);
            pnlCard.Margin = new Padding(4);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1400, 761);
            pnlCard.TabIndex = 0;
            // 
            // lblHudTitle
            // 
            lblHudTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblHudTitle.ForeColor = Color.White;
            lblHudTitle.Location = new Point(0, 11);
            lblHudTitle.Margin = new Padding(4, 0, 4, 0);
            lblHudTitle.Name = "lblHudTitle";
            lblHudTitle.Size = new Size(1400, 78);
            lblHudTitle.TabIndex = 0;
            lblHudTitle.Text = "SPACE INVADERS";
            lblHudTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlProfile
            // 
            pnlProfile.Controls.Add(picAvatar);
            pnlProfile.Controls.Add(lblWelcome);
            pnlProfile.Controls.Add(lblRank);
            pnlProfile.Controls.Add(lblXP);
            pnlProfile.Controls.Add(lblSub);
            pnlProfile.Location = new Point(46, 104);
            pnlProfile.Margin = new Padding(4);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(326, 600);
            pnlProfile.TabIndex = 1;
            // 
            // picAvatar
            // 
            picAvatar.Location = new Point(70, 23);
            picAvatar.Margin = new Padding(4);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(186, 185);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(70, 231);
            lblWelcome.Margin = new Padding(4, 0, 4, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(127, 30);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Lt. Shadow";
            // 
            // lblRank
            // 
            lblRank.AutoSize = true;
            lblRank.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRank.ForeColor = Color.White;
            lblRank.Location = new Point(70, 277);
            lblRank.Margin = new Padding(4, 0, 4, 0);
            lblRank.Name = "lblRank";
            lblRank.Size = new Size(102, 20);
            lblRank.TabIndex = 2;
            lblRank.Text = "LIEUTENANT";
            // 
            // lblXP
            // 
            lblXP.AutoSize = true;
            lblXP.Font = new Font("Segoe UI", 11F);
            lblXP.ForeColor = Color.White;
            lblXP.Location = new Point(70, 317);
            lblXP.Margin = new Padding(4, 0, 4, 0);
            lblXP.Name = "lblXP";
            lblXP.Size = new Size(38, 20);
            lblXP.TabIndex = 3;
            lblXP.Text = "0 XP";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSub.ForeColor = Color.White;
            lblSub.Location = new Point(70, 392);
            lblSub.Margin = new Padding(4, 0, 4, 0);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(109, 21);
            lblSub.TabIndex = 4;
            lblSub.Text = "SIDE QUESTS";
            // 
            // pnlMission
            // 
            pnlMission.Controls.Add(lblMissionHeader);
            pnlMission.Controls.Add(lblMissionObjective); // ✅ NEW
            pnlMission.Controls.Add(btnDeploy);
            pnlMission.Controls.Add(btnMIA);
            pnlMission.Location = new Point(409, 173);
            pnlMission.Margin = new Padding(4);
            pnlMission.Name = "pnlMission";
            pnlMission.Size = new Size(374, 415);
            pnlMission.TabIndex = 2;
            // 
            // lblMissionHeader
            // 
            lblMissionHeader.AutoSize = true;
            lblMissionHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMissionHeader.ForeColor = Color.White;
            lblMissionHeader.Location = new Point(24, 23);
            lblMissionHeader.Margin = new Padding(4, 0, 4, 0);
            lblMissionHeader.Name = "lblMissionHeader";
            lblMissionHeader.Size = new Size(148, 21);
            lblMissionHeader.TabIndex = 0;
            lblMissionHeader.Text = "TODAY'S MISSION";
            // 
            // lblMissionObjective
            // 
            lblMissionObjective.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMissionObjective.ForeColor = Color.White;
            lblMissionObjective.Location = new Point(24, 58);
            lblMissionObjective.Margin = new Padding(4, 0, 4, 0);
            lblMissionObjective.Name = "lblMissionObjective";
            lblMissionObjective.Size = new Size(326, 34);
            lblMissionObjective.TabIndex = 3;
            lblMissionObjective.Text = "INVADE PLANET ZORLAX";
            lblMissionObjective.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDeploy
            // 
            btnDeploy.Location = new Point(24, 110);
            btnDeploy.Margin = new Padding(4);
            btnDeploy.Name = "btnDeploy";
            btnDeploy.Size = new Size(326, 81);
            btnDeploy.TabIndex = 1;
            btnDeploy.Text = "DEPLOY";
            // 
            // btnMIA
            // 
            btnMIA.Location = new Point(24, 214);
            btnMIA.Margin = new Padding(4);
            btnMIA.Name = "btnMIA";
            btnMIA.Size = new Size(326, 81);
            btnMIA.TabIndex = 2;
            btnMIA.Text = "LEAVE BATTLEFIELD";
            // 
            // pnlSideTopActions
            // 
            pnlSideTopActions.Controls.Add(lblSideTopHeader);
            pnlSideTopActions.Location = new Point(805, 173);
            pnlSideTopActions.Margin = new Padding(4);
            pnlSideTopActions.Name = "pnlSideTopActions";
            pnlSideTopActions.Size = new Size(374, 196);
            pnlSideTopActions.TabIndex = 3;
            // 
            // lblSideTopHeader
            // 
            lblSideTopHeader.AutoSize = true;
            lblSideTopHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSideTopHeader.ForeColor = Color.White;
            lblSideTopHeader.Location = new Point(24, 23);
            lblSideTopHeader.Margin = new Padding(4, 0, 4, 0);
            lblSideTopHeader.Name = "lblSideTopHeader";
            lblSideTopHeader.Size = new Size(132, 21);
            lblSideTopHeader.TabIndex = 0;
            lblSideTopHeader.Text = "ACHIEVEMENTS";
            // 
            // pnlSideBottomActions
            // 
            pnlSideBottomActions.Controls.Add(lblSideBottomHeader);
            pnlSideBottomActions.Location = new Point(805, 392);
            pnlSideBottomActions.Margin = new Padding(4);
            pnlSideBottomActions.Name = "pnlSideBottomActions";
            pnlSideBottomActions.Size = new Size(374, 196);
            pnlSideBottomActions.TabIndex = 4;
            // 
            // lblSideBottomHeader
            // 
            lblSideBottomHeader.AutoSize = true;
            lblSideBottomHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSideBottomHeader.ForeColor = Color.White;
            lblSideBottomHeader.Location = new Point(24, 23);
            lblSideBottomHeader.Margin = new Padding(4, 0, 4, 0);
            lblSideBottomHeader.Name = "lblSideBottomHeader";
            lblSideBottomHeader.Size = new Size(133, 21);
            lblSideBottomHeader.TabIndex = 0;
            lblSideBottomHeader.Text = "LEADERBOARDS";
            // 
            // pnlQuestStrip
            // 
            pnlQuestStrip.Controls.Add(lblQuestStripTitle);
            pnlQuestStrip.Controls.Add(btnQuest1);
            pnlQuestStrip.Controls.Add(btnQuest2);
            pnlQuestStrip.Controls.Add(btnQuest3);
            pnlQuestStrip.Location = new Point(46, 542);
            pnlQuestStrip.Margin = new Padding(4);
            pnlQuestStrip.Name = "pnlQuestStrip";
            pnlQuestStrip.Size = new Size(1050, 231);
            pnlQuestStrip.TabIndex = 5;
            // 
            // lblQuestStripTitle
            // 
            lblQuestStripTitle.AutoSize = true;
            lblQuestStripTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuestStripTitle.ForeColor = Color.White;
            lblQuestStripTitle.Location = new Point(21, 11);
            lblQuestStripTitle.Margin = new Padding(4, 0, 4, 0);
            lblQuestStripTitle.Name = "lblQuestStripTitle";
            lblQuestStripTitle.Size = new Size(133, 20);
            lblQuestStripTitle.TabIndex = 0;
            lblQuestStripTitle.Text = "SIDE QUEST FILES";
            // 
            // btnQuest1
            // 
            btnQuest1.Location = new Point(21, 58);
            btnQuest1.Margin = new Padding(4);
            btnQuest1.Name = "btnQuest1";
            btnQuest1.Size = new Size(304, 139);
            btnQuest1.TabIndex = 1;
            btnQuest1.Text = "ROCK PAPERS AND METEORS";
            // 
            // btnQuest2
            // 
            btnQuest2.Location = new Point(361, 58);
            btnQuest2.Margin = new Padding(4);
            btnQuest2.Name = "btnQuest2";
            btnQuest2.Size = new Size(304, 139);
            btnQuest2.TabIndex = 2;
            btnQuest2.Text = "TXC TXC TXE";
            // 
            // btnQuest3
            // 
            btnQuest3.Location = new Point(703, 58);
            btnQuest3.Margin = new Padding(4);
            btnQuest3.Name = "btnQuest3";
            btnQuest3.Size = new Size(304, 139);
            btnQuest3.TabIndex = 3;
            btnQuest3.Text = "SNAKE PROTOCOL";
            // 
            // pnlTime
            // 
            pnlTime.Controls.Add(lblTimeHeader);
            pnlTime.Controls.Add(lblTimeValue);
            pnlTime.Location = new Point(1190, 542);
            pnlTime.Margin = new Padding(4);
            pnlTime.Name = "pnlTime";
            pnlTime.Size = new Size(304, 127);
            pnlTime.TabIndex = 6;
            // 
            // lblTimeHeader
            // 
            lblTimeHeader.AutoSize = true;
            lblTimeHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTimeHeader.ForeColor = Color.White;
            lblTimeHeader.Location = new Point(21, 14);
            lblTimeHeader.Margin = new Padding(4, 0, 4, 0);
            lblTimeHeader.Name = "lblTimeHeader";
            lblTimeHeader.Size = new Size(96, 20);
            lblTimeHeader.TabIndex = 0;
            lblTimeHeader.Text = "LOCAL TIME";
            // 
            // lblTimeValue
            // 
            lblTimeValue.Dock = DockStyle.Fill;
            lblTimeValue.Font = new Font("Consolas", 22F, FontStyle.Bold);
            lblTimeValue.ForeColor = Color.White;
            lblTimeValue.Location = new Point(0, 0);
            lblTimeValue.Margin = new Padding(4, 0, 4, 0);
            lblTimeValue.Name = "lblTimeValue";
            lblTimeValue.Size = new Size(304, 127);
            lblTimeValue.TabIndex = 1;
            lblTimeValue.Text = "00:00:00";
            lblTimeValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatus
            // 
            pnlStatus.Controls.Add(lblStatusHeader);
            pnlStatus.Controls.Add(pbStatusArc);
            pnlStatus.Controls.Add(lblCritical);
            pnlStatus.Location = new Point(1190, 104);
            pnlStatus.Margin = new Padding(4);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(304, 254);
            pnlStatus.TabIndex = 7;
            // 
            // lblStatusHeader
            // 
            lblStatusHeader.AutoSize = true;
            lblStatusHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatusHeader.ForeColor = Color.White;
            lblStatusHeader.Location = new Point(24, 23);
            lblStatusHeader.Margin = new Padding(4, 0, 4, 0);
            lblStatusHeader.Name = "lblStatusHeader";
            lblStatusHeader.Size = new Size(67, 21);
            lblStatusHeader.TabIndex = 0;
            lblStatusHeader.Text = "STATUS";
            // 
            // pbStatusArc
            // 
            pbStatusArc.Location = new Point(24, 81);
            pbStatusArc.Margin = new Padding(4);
            pbStatusArc.Name = "pbStatusArc";
            pbStatusArc.Size = new Size(256, 29);
            pbStatusArc.TabIndex = 1;
            pbStatusArc.Value = 35;
            // 
            // lblCritical
            // 
            lblCritical.AutoSize = true;
            lblCritical.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCritical.ForeColor = Color.Red;
            lblCritical.Location = new Point(81, 127);
            lblCritical.Margin = new Padding(4, 0, 4, 0);
            lblCritical.Name = "lblCritical";
            lblCritical.Size = new Size(150, 30);
            lblCritical.TabIndex = 2;
            lblCritical.Text = "ON STANDBY";
            // 
            // pnlLogs
            // 
            pnlLogs.Controls.Add(lblLogsHeader);
            pnlLogs.Controls.Add(pbAdminLogo);
            pnlLogs.Location = new Point(1190, 369);
            pnlLogs.Margin = new Padding(4);
            pnlLogs.Name = "pnlLogs";
            pnlLogs.Size = new Size(304, 369);
            pnlLogs.TabIndex = 8;
            // 
            // lblLogsHeader
            // 
            lblLogsHeader.AutoSize = true;
            lblLogsHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLogsHeader.ForeColor = Color.White;
            lblLogsHeader.Location = new Point(24, 23);
            lblLogsHeader.Margin = new Padding(4, 0, 4, 0);
            lblLogsHeader.Name = "lblLogsHeader";
            lblLogsHeader.Size = new Size(158, 21);
            lblLogsHeader.TabIndex = 0;
            lblLogsHeader.Text = "CLASSIFIED ACCESS";
            // 
            // pbAdminLogo
            // 
            pbAdminLogo.BackColor = Color.Transparent;
            pbAdminLogo.Cursor = Cursors.Hand;
            pbAdminLogo.Location = new Point(21, 127);
            pbAdminLogo.Margin = new Padding(4);
            pbAdminLogo.Name = "pbAdminLogo";
            pbAdminLogo.Size = new Size(224, 242);
            pbAdminLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbAdminLogo.TabIndex = 1;
            pbAdminLogo.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1190, 681);
            btnLogout.Margin = new Padding(4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(304, 92);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "LOGOUT";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1494, 831);
            Controls.Add(pnlCard);
            DoubleBuffered = true;
            Margin = new Padding(4);
            Name = "DashboardForm";
            Text = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).EndInit();
            pnlCard.ResumeLayout(false);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            pnlMission.ResumeLayout(false);
            pnlMission.PerformLayout();
            pnlSideTopActions.ResumeLayout(false);
            pnlSideTopActions.PerformLayout();
            pnlSideBottomActions.ResumeLayout(false);
            pnlSideBottomActions.PerformLayout();
            pnlQuestStrip.ResumeLayout(false);
            pnlQuestStrip.PerformLayout();
            pnlTime.ResumeLayout(false);
            pnlTime.PerformLayout();
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            pnlLogs.ResumeLayout(false);
            pnlLogs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbAdminLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pbGifBackground;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblHudTitle;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRank;
        private System.Windows.Forms.Label lblXP;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlMission;
        private System.Windows.Forms.Label lblMissionHeader;

        private System.Windows.Forms.Label lblMissionObjective; // ✅ NEW

        private System.Windows.Forms.Button btnDeploy;
        private System.Windows.Forms.Button btnMIA;
        private System.Windows.Forms.Panel pnlSideTopActions;
        private System.Windows.Forms.Label lblSideTopHeader;
        private System.Windows.Forms.Panel pnlSideBottomActions;
        private System.Windows.Forms.Label lblSideBottomHeader;
        private System.Windows.Forms.Panel pnlQuestStrip;
        private System.Windows.Forms.Label lblQuestStripTitle;
        private System.Windows.Forms.Button btnQuest1;
        private System.Windows.Forms.Button btnQuest2;
        private System.Windows.Forms.Button btnQuest3;
        private System.Windows.Forms.Panel pnlTime;
        private System.Windows.Forms.Label lblTimeHeader;
        private System.Windows.Forms.Label lblTimeValue;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatusHeader;
        private System.Windows.Forms.ProgressBar pbStatusArc;
        private System.Windows.Forms.Label lblCritical;
        private System.Windows.Forms.Panel pnlLogs;
        private System.Windows.Forms.Label lblLogsHeader;
        private System.Windows.Forms.PictureBox pbAdminLogo;
        private System.Windows.Forms.Button btnLogout;
    }
}
