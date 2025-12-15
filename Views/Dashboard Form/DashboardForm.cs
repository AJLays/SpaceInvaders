using MySql.Data.MySqlClient;
using SpaceInvaders.Data;
using SpaceInvaders.Views.Alien_RPS_Form;
using SpaceInvaders.Views.GAMES.Snake_Protocol_Form;
using SpaceInvaders.Views.GAMES.TicTacToe_Form;

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceInvaders
{
    public partial class DashboardForm : Form
    {
        private Panel shadow;
        private readonly int currentUserId;

        private System.Windows.Forms.Timer hudClockTimer;

        private const string ADMIN_PASSWORD = "xtremeadmin";
        private bool isDeployed = false;

        // ✅ XP progress block
        private Label lblXpNextTitle;
        private ProgressBar pbXpNext;
        private Label lblXpNextValue;
        private int currentXp = 0;
        private const int RankXpThreshold = 5000;

        // =====================
        // RANDOM MISSIONS
        // =====================
        private readonly string[] MissionPool =
        {
            "INVADE PLANET ZORLAX",
            "SECURE MOON VELTRON",
            "PATROL ASTEROID NEXUS",
            "ELIMINATE THREATS ON ORION-9",
            "RECON PLANET KRYPTON-X"
        };
        private readonly Random missionRng = new Random();

        // ✅ Rank ladder (no DB)
        private readonly string[] RankNames =
        {
            "LIEUTENANT",
            "CAPTAIN",
            "MAJOR",
            "COLONEL",
            "GENERAL"
        };

        // ✅ Mission / Deployment Timers
        private Label lblMissionCountdown;
        private System.Windows.Forms.Timer missionCountdownTimer;

        // NEW rules:
        // Deploy: 10 minutes max, +150 XP per minute
        // Cooldown: 1 hour
        private const int DeployTotalSeconds = 10 * 60;           // 10 minutes
        private const int DeployXpPerMinute = 150;                // +150 XP per minute
        private const int MissionCooldownTotalSeconds = 60 * 60;  // 1 hour

        private int deploySecondsRemaining = 0;
        private int cooldownSecondsRemaining = 0;
        private int deployedSecondsElapsed = 0;

        // Leaderboard dynamic refs
        private readonly List<Panel> leaderboardSlots = new List<Panel>();
        private readonly List<Label> leaderboardLabels = new List<Label>();
        private Button btnViewLeaderboards;

        // Achievements dynamic refs (page shows 3)
        private readonly List<Panel> achievementSlots = new List<Panel>();
        private readonly List<PictureBox> achievementIcons = new List<PictureBox>();
        private readonly List<Label> achievementTitles = new List<Label>();
        private readonly List<Label> achievementLocks = new List<Label>();

        // Pagination controls
        private Button btnAchPrev;
        private Button btnAchNext;
        private Label lblAchPage;

        // Achievements data (many)
        private List<Achievement> allAchievements = new List<Achievement>();
        private const int AchievementsPerPage = 3;
        private int achievementsPageIndex = 0;

        private class Achievement
        {
            public string Title;
            public string Description;
            public string LockedHint;
            public bool Unlocked;

            public Achievement(string title, string desc, string lockedHint, bool unlocked)
            {
                Title = title;
                Description = desc;
                LockedHint = lockedHint;
                Unlocked = unlocked;
            }
        }

        public DashboardForm(int userId)
        {
            InitializeComponent();

            currentUserId = userId;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;

            Load += DashboardForm_Load;
            Resize += DashboardForm_Resize;
            KeyPreview = true;
            KeyDown += DashboardForm_KeyDown;

            btnLogout.Click += BtnLogout_Click;

            btnDeploy.Click += BtnDeploy_Click;
            btnMIA.Click += BtnLeaveBattlefield_Click;

            btnQuest1.Click += BtnQuest1_Click;
            btnQuest2.Click += BtnQuest2_Click;
            btnQuest3.Click += BtnQuest3_Click;

            if (pbAdminLogo != null)
                pbAdminLogo.Click += PbAdminLogo_Click;

            if (picAvatar != null)
            {
                picAvatar.Cursor = Cursors.Hand;
                picAvatar.Click += PicAvatar_Click;
            }

            hudClockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            hudClockTimer.Tick += HudClockTimer_Tick;

            // ✅ single 1-second timer for BOTH deploy countdown + cooldown countdown
            missionCountdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            missionCountdownTimer.Tick += MissionCountdownTimer_Tick;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            if (pbGifBackground != null)
            {
                pbGifBackground.Visible = false;
                pbGifBackground.Enabled = false;
            }

            DashboardFormStyler.SetupStaticUI(
                pnlCard,
                pnlProfile,
                pnlMission,
                pnlSideTopActions,
                pnlSideBottomActions,
                pnlStatus,
                pnlLogs,
                pnlQuestStrip,
                pnlTime,
                lblQuestStripTitle,
                lblTimeHeader,
                lblTimeValue,
                lblHudTitle,
                lblWelcome,
                lblSub,
                lblRank,
                lblXP,
                btnLogout,
                btnDeploy,
                btnMIA,
                btnQuest1,
                btnQuest2,
                btnQuest3,
                picAvatar
            );

            EnsureXpProgressControls();
            EnsureMissionCountdownControl();

            // ✅ NEW: style mission objective label (exists in Designer)
            EnsureMissionObjectiveLabel();

            LoadAvatarPlaceholder();
            LoadUserProfileSafe(); // ✅ fetch username + XP; sets prefix too

            // ✅ Pick a mission immediately
            RollNewMissionObjective();
            UpdateMissionObjectiveVisibility();

            ApplyUI();

            btnLogout.Visible = true;
            btnLogout.Enabled = true;

            if (lblLogsHeader != null)
                lblLogsHeader.Text = "CLASSIFIED ACCESS";

            if (pbAdminLogo != null)
            {
                pbAdminLogo.Visible = true;
                pbAdminLogo.Enabled = true;
                pbAdminLogo.Cursor = Cursors.Hand;

                try
                {
                    pbAdminLogo.Image = Properties.Resources.default_alien_move;
                    pbAdminLogo.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch { }

                var tip = new ToolTip();
                tip.SetToolTip(pbAdminLogo, "ALIEN ADMIN ACCESS");
            }

            SetupMissionPanel();

            SeedAchievements();
            SetupAchievementsPanel();

            SetupLeaderboardsPanel(); // ✅ now pulls top 3 from DB

            UpdateClockText();
            hudClockTimer.Start();

            UpdateStatusUI();
            UpdateMissionCountdownText();
            UpdateMissionObjectiveVisibility();
        }

        // =========================
        // ✅ NEW: Mission Objective Label Styling + Placement
        // =========================
        private void EnsureMissionObjectiveLabel()
        {
            // lblMissionObjective is created in Designer.cs
            if (lblMissionObjective == null) return;

            lblMissionObjective.AutoSize = false;
            lblMissionObjective.TextAlign = ContentAlignment.MiddleCenter;
            lblMissionObjective.ForeColor = Color.White;
            lblMissionObjective.BackColor = Color.Transparent;

            // You can tweak these fonts to match your HUD
            lblMissionObjective.Font = new Font("Bahnschrift SemiBold", 14F, FontStyle.Bold);

            lblMissionObjective.BringToFront();
        }

        private void RollNewMissionObjective()
        {
            if (lblMissionObjective == null) return;

            int idx = missionRng.Next(MissionPool.Length);
            lblMissionObjective.Text = MissionPool[idx];
        }

        // show mission objective only when NOT in cooldown
        private void UpdateMissionObjectiveVisibility()
        {
            if (lblMissionObjective == null) return;

            // ✅ hide during cooldown, show otherwise
            lblMissionObjective.Visible = (cooldownSecondsRemaining <= 0);
            lblMissionObjective.BringToFront();
        }

        // =========================
        // RANK HELPERS
        // =========================
        private int GetRankIndexFromXp(int xp)
        {
            int idx = xp / RankXpThreshold;
            if (idx < 0) idx = 0;
            if (idx >= RankNames.Length) idx = RankNames.Length - 1;
            return idx;
        }

        private string GetRankPrefixByIndex(int rankIdx)
        {
            switch (rankIdx)
            {
                case 0: return "Lt.";
                case 1: return "Capt.";
                case 2: return "Maj.";
                case 3: return "Col.";
                case 4: return "Gen.";
                default: return "Lt.";
            }
        }

        private string GetRankPrefixByXp(int xp)
        {
            return GetRankPrefixByIndex(GetRankIndexFromXp(xp));
        }

        private void EnsureXpProgressControls()
        {
            if (lblXpNextTitle == null)
            {
                lblXpNextTitle = new Label
                {
                    Name = "lblXpNextTitle",
                    Text = "XP TO CAPTAIN",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    BackColor = Color.Transparent
                };
                pnlProfile.Controls.Add(lblXpNextTitle);
            }

            if (pbXpNext == null)
            {
                pbXpNext = new ProgressBar
                {
                    Name = "pbXpNext",
                    Minimum = 0,
                    Maximum = RankXpThreshold,
                    Value = 0
                };
                pnlProfile.Controls.Add(pbXpNext);
            }

            if (lblXpNextValue == null)
            {
                lblXpNextValue = new Label
                {
                    Name = "lblXpNextValue",
                    Text = $"0 / {RankXpThreshold} XP",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    BackColor = Color.Transparent
                };
                pnlProfile.Controls.Add(lblXpNextValue);
            }

            lblXpNextTitle.BringToFront();
            pbXpNext.BringToFront();
            lblXpNextValue.BringToFront();
        }

        private void EnsureMissionCountdownControl()
        {
            if (lblMissionCountdown != null) return;

            lblMissionCountdown = new Label
            {
                Name = "lblMissionCountdown",
                ForeColor = Color.White,
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlMission.Controls.Add(lblMissionCountdown);
            lblMissionCountdown.BringToFront();
        }

        private void LoadAvatarPlaceholder()
        {
            if (picAvatar == null) return;

            try
            {
                picAvatar.Image = Image.FromFile("avatar_meme.png");
                picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                picAvatar.Image = null;
            }

            picAvatar.Invalidate();
        }

        // ✅ WIRED: opens EditProfileForm (PASS INT ID)
        private void PicAvatar_Click(object sender, EventArgs e)
        {
            using (var f = new EditProfileForm(currentUserId, DbConfig.ConnectionString))
            {
                var res = f.ShowDialog();

                if (f.AccountDeleted)
                {
                    Application.Exit();
                    return;
                }

                if (res == DialogResult.OK)
                    LoadUserProfileSafe(); // ✅ reload username + xp + prefix
            }
        }

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = DashboardFormStyler.ApplyRuntimeLayout(
                this,
                pnlCard,
                shadow,
                pnlProfile,
                pnlMission,
                pnlSideTopActions,
                pnlSideBottomActions,
                pnlStatus,
                pnlLogs,
                pnlQuestStrip,
                pnlTime,
                lblHudTitle,
                btnLogout
            );

            DashboardFormStyler.LayoutProfileChildren(
                pnlProfile,
                picAvatar,
                lblWelcome,
                lblRank,
                lblXpNextTitle,
                pbXpNext,
                lblXpNextValue
            );

            DashboardFormStyler.LayoutMissionCountdown(
                pnlMission,
                lblMissionHeader,
                lblMissionCountdown
            );

            DashboardFormStyler.LayoutStatusChildren(
                pnlStatus,
                lblStatusHeader,
                pbStatusArc,
                lblCritical
            );

            DashboardFormStyler.LayoutLogsChildren(
                pnlLogs,
                lblLogsHeader,
                pbAdminLogo
            );

            // ✅ make the mission objective label sit under header
            LayoutMissionObjective();

            LayoutClassifiedAlien();

            LayoutMissionPanelControls();
            LayoutAchievementsSlots();
            LayoutLeaderboardsSlots();

            UpdateMissionObjectiveVisibility();

            Invalidate();
        }

        // ✅ NEW: hard-position mission objective under TODAY'S MISSION
        private void LayoutMissionObjective()
        {
            if (pnlMission == null || lblMissionHeader == null || lblMissionObjective == null) return;

            int pad = 18;

            // Under header
            int y = lblMissionHeader.Bottom + 20;

            // Full width
            lblMissionObjective.Location = new Point(pad, y);
            lblMissionObjective.Size = new Size(pnlMission.Width - pad * 2, 38);

            lblMissionObjective.BringToFront();
        }

        // ✅ NEW: force pbAdminLogo to be BIG (fills the panel under the header)
        private void LayoutClassifiedAlien()
        {
            if (pnlLogs == null || pbAdminLogo == null) return;

            int pad = 0;

            int top = pad;
            if (lblLogsHeader != null)
                top = lblLogsHeader.Bottom + 0;

            int w = pnlLogs.Width - pad * 2;
            int h = pnlLogs.Height - top - pad;

            if (w < 10) w = 10;
            if (h < 10) h = 10;

            pbAdminLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbAdminLogo.Location = new Point(pad, top);
            pbAdminLogo.Size = new Size(w, h);

            pbAdminLogo.BringToFront();
            if (lblLogsHeader != null) lblLogsHeader.BringToFront();
        }

        private void DashboardForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = FormWindowState.Normal;
            }
        }

        private void HudClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClockText();
        }

        private void UpdateClockText()
        {
            lblTimeValue.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void UpdateXpProgressUI()
        {
            if (pbXpNext == null || lblXpNextValue == null || lblXpNextTitle == null) return;

            int currentRankIndex = GetRankIndexFromXp(currentXp);

            if (lblRank != null)
                lblRank.Text = RankNames[currentRankIndex];

            int nextRankIndex = currentRankIndex + 1;
            if (nextRankIndex >= RankNames.Length)
                nextRankIndex = RankNames.Length - 1;

            string nextRankName = RankNames[nextRankIndex];

            int progressInRank = currentXp % RankXpThreshold;
            if (progressInRank < 0) progressInRank = 0;
            if (progressInRank > RankXpThreshold) progressInRank = RankXpThreshold;

            pbXpNext.Maximum = RankXpThreshold;
            pbXpNext.Value = progressInRank;

            lblXpNextTitle.Text = $"XP TO {nextRankName}";
            lblXpNextValue.Text = $"{progressInRank:N0} / {RankXpThreshold:N0} XP";
        }

        // ✅ FIXED: currentUserId is INT ID, not username
        private void LoadUserProfileSafe()
        {
            string uname = null;

            try
            {
                string q1 = "SELECT UserName FROM user_info WHERE Id = @id LIMIT 1;";

                var dt1 = DbHelper.ExecuteQuery(q1, cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", currentUserId);
                });

                if (dt1.Rows.Count > 0)
                {
                    uname = dt1.Rows[0]["UserName"]?.ToString();
                }

                if (!string.IsNullOrWhiteSpace(uname))
                {
                    string q2 =
                        "SELECT IFNULL(total_xp, 0) AS total_xp " +
                        "FROM user_statistics " +
                        "WHERE UserName = @uname LIMIT 1;";

                    var dt2 = DbHelper.ExecuteQuery(q2, cmd =>
                    {
                        cmd.Parameters.AddWithValue("@uname", uname);
                    });

                    if (dt2.Rows.Count > 0 && int.TryParse(dt2.Rows[0]["total_xp"]?.ToString(), out int xpVal))
                        currentXp = xpVal;
                    else
                        currentXp = 0;

                    // ✅ prefix depends on rank
                    string prefix = GetRankPrefixByXp(currentXp);
                    lblWelcome.Text = $"{prefix} {uname}";
                }
                else
                {
                    currentXp = 0;
                    lblWelcome.Text = $"Lt. {currentUserId}";
                }
            }
            catch
            {
                currentXp = 0;
                lblWelcome.Text = $"Lt. {currentUserId}";
            }

            UpdateXpProgressUI();
        }

        private void UpdateStatusUI()
        {
            if (lblCritical == null) return;

            if (isDeployed)
            {
                lblCritical.Text = "DEPLOYED";
                DashboardFormStyler.SetCriticalStatusState(lblCritical, true);
                if (pbStatusArc != null) pbStatusArc.Value = 100;
            }
            else
            {
                lblCritical.Text = (cooldownSecondsRemaining > 0) ? "COOLDOWN" : "ON STANDBY";
                DashboardFormStyler.SetCriticalStatusState(lblCritical, false);
                if (pbStatusArc != null) pbStatusArc.Value = (cooldownSecondsRemaining > 0) ? 55 : 35;
            }
        }

        private void SetupMissionPanel()
        {
            if (lblMissionHeader != null)
                lblMissionHeader.Text = "TODAY'S MISSION";

            if (btnDeploy != null)
                btnDeploy.Text = "DEPLOY";

            if (btnMIA != null)
                btnMIA.Text = "LEAVE BATTLEFIELD";

            UpdateDeploymentUI();
            UpdateStatusUI();
            UpdateMissionCountdownText();
            UpdateMissionObjectiveVisibility();

            LayoutMissionPanelControls();

            // timer should run if either deployment or cooldown is active
            if (isDeployed || cooldownSecondsRemaining > 0)
                missionCountdownTimer.Start();
        }

        private void LayoutMissionPanelControls()
        {
            if (pnlMission == null || btnDeploy == null || btnMIA == null) return;

            int padding = 18;
            int gap = 12;
            int buttonWidth = (pnlMission.Width - padding * 2 - gap) / 2;
            int buttonHeight = Math.Max(60, pnlMission.Height / 5);

            int yBottom = pnlMission.Height - padding - buttonHeight;
            int totalButtonsWidth = buttonWidth * 2 + gap;
            int xStart = (pnlMission.Width - totalButtonsWidth) / 2;

            btnDeploy.Size = new Size(buttonWidth, buttonHeight);
            btnMIA.Size = new Size(buttonWidth, buttonHeight);

            btnDeploy.Location = new Point(xStart, yBottom);
            btnMIA.Location = new Point(xStart + buttonWidth + gap, yBottom);

            btnDeploy.Anchor = AnchorStyles.Bottom;
            btnMIA.Anchor = AnchorStyles.Bottom;
        }

        private void UpdateDeploymentUI()
        {
            if (btnMIA == null || btnDeploy == null) return;

            bool inCooldown = cooldownSecondsRemaining > 0;

            btnDeploy.Enabled = (!isDeployed && !inCooldown);
            btnMIA.Enabled = (isDeployed);

            DashboardFormStyler.SetLeaveBattlefieldVisualState(btnMIA, isDeployed ? btnDeploy : null);
        }

        // =========================
        // DEPLOYMENT XP UPDATE
        // =========================
        private string GetUsernameByIdSafe(int id)
        {
            try
            {
                const string q = "SELECT UserName FROM user_info WHERE Id=@id LIMIT 1;";
                object res = DbHelper.ExecuteScalar(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", id);
                });
                return res?.ToString();
            }
            catch { }
            return null;
        }

        private void AddXpToCurrentUser(int amount)
        {
            if (amount <= 0) return;

            try
            {
                string uname = GetUsernameByIdSafe(currentUserId);
                if (string.IsNullOrWhiteSpace(uname)) return;

                const string q = @"
UPDATE user_statistics
SET total_xp = IFNULL(total_xp,0) + @xp
WHERE UserName = @uname;";

                DbHelper.ExecuteNonQuery(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@xp", amount);
                    cmd.Parameters.AddWithValue("@uname", uname);
                });

                currentXp += amount;

                // ✅ refresh rank UI + prefix immediately
                UpdateXpProgressUI();
                string prefix = GetRankPrefixByXp(currentXp);
                lblWelcome.Text = $"{prefix} {uname}";
            }
            catch
            {
                // silent
            }
        }

        private void BtnDeploy_Click(object sender, EventArgs e)
        {
            if (cooldownSecondsRemaining > 0)
            {
                HudMessageBox.Show(
                    "SEARCHING FOR MISSIONS.\n\nCooldown active.",
                    "COOLDOWN",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Warning,
                    this
                );
                return;
            }

            if (isDeployed)
            {
                HudMessageBox.Show(
                    "You are already deployed.",
                    "DEPLOYED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Info,
                    this
                );
                return;
            }

            // ✅ Start deployment (10 minutes)
            isDeployed = true;
            deploySecondsRemaining = DeployTotalSeconds;
            deployedSecondsElapsed = 0;

            missionCountdownTimer.Start();

            UpdateDeploymentUI();
            UpdateStatusUI();
            UpdateMissionCountdownText();
            UpdateMissionObjectiveVisibility(); // stays visible (not cooldown)

            HudMessageBox.Show(
                "DEPLOYMENT CONFIRMED.\n\n+150 XP per minute.\nMax: 10 minutes.",
                "DEPLOY",
                HudMessageBoxButtons.OK,
                HudMessageBoxIcon.Info,
                this
            );
        }

        private void BtnLeaveBattlefield_Click(object sender, EventArgs e)
        {
            if (!isDeployed)
            {
                HudMessageBox.Show(
                    "You can't leave battlefield unless you're deployed.",
                    "ACCESS DENIED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Warning,
                    this
                );
                return;
            }

            // ✅ Immediate exit -> start 1 hour cooldown
            isDeployed = false;
            deploySecondsRemaining = 0;
            deployedSecondsElapsed = 0;

            cooldownSecondsRemaining = MissionCooldownTotalSeconds;
            missionCountdownTimer.Start();

            UpdateDeploymentUI();
            UpdateStatusUI();
            UpdateMissionCountdownText();
            UpdateMissionObjectiveVisibility(); // ✅ hide

            HudMessageBox.Show(
                "You have left the battlefield.\n\nCooldown started (1 hour).",
                "LEAVE BATTLEFIELD",
                HudMessageBoxButtons.OK,
                HudMessageBoxIcon.Info,
                this
            );
        }

        private void MissionCountdownTimer_Tick(object sender, EventArgs e)
        {
            // ✅ DEPLOYMENT ticking
            if (isDeployed)
            {
                if (deploySecondsRemaining > 0)
                {
                    deploySecondsRemaining--;
                    deployedSecondsElapsed++;

                    // +150 XP per minute
                    if (deployedSecondsElapsed > 0 && deployedSecondsElapsed % 60 == 0)
                    {
                        AddXpToCurrentUser(DeployXpPerMinute);
                        SetupLeaderboardsPanel();
                    }

                    if (deploySecondsRemaining <= 0)
                    {
                        // ✅ Deployment finished -> start cooldown 1 hour
                        isDeployed = false;
                        deploySecondsRemaining = 0;
                        deployedSecondsElapsed = 0;

                        cooldownSecondsRemaining = MissionCooldownTotalSeconds;

                        UpdateDeploymentUI();
                        UpdateStatusUI();
                        UpdateMissionCountdownText();
                        UpdateMissionObjectiveVisibility(); // ✅ hide

                        return;
                    }

                    UpdateMissionCountdownText();
                    UpdateStatusUI();
                    return;
                }
            }

            // ✅ COOLDOWN ticking
            if (cooldownSecondsRemaining > 0)
            {
                cooldownSecondsRemaining--;

                if (cooldownSecondsRemaining <= 0)
                {
                    cooldownSecondsRemaining = 0;

                    // ✅ cooldown ended -> show mission again + reroll
                    RollNewMissionObjective();

                    UpdateDeploymentUI();
                    UpdateStatusUI();
                    UpdateMissionCountdownText();
                    UpdateMissionObjectiveVisibility(); // ✅ show again

                    if (!isDeployed)
                        missionCountdownTimer.Stop();

                    return;
                }

                UpdateDeploymentUI();
                UpdateStatusUI();
                UpdateMissionCountdownText();
                UpdateMissionObjectiveVisibility(); // stay hidden
                return;
            }

            if (!isDeployed && cooldownSecondsRemaining <= 0)
                missionCountdownTimer.Stop();
        }

        private void UpdateMissionCountdownText()
        {
            if (lblMissionCountdown == null) return;

            if (isDeployed)
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, deploySecondsRemaining));
                lblMissionCountdown.Text =
                    $"DEPLOYED\n{t:mm\\:ss}\n+{DeployXpPerMinute} XP / MIN";
                return;
            }

            if (cooldownSecondsRemaining > 0)
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, cooldownSecondsRemaining));
                lblMissionCountdown.Text =
                    $"SEARCHING FOR MISSIONS\n{t:hh\\:mm\\:ss}";
                return;
            }

            lblMissionCountdown.Text = "READY FOR DEPLOYMENT";
        }

        // =========================
        // ACHIEVEMENTS
        // =========================
        private void SeedAchievements()
        {
            allAchievements = new List<Achievement>
            {
                new Achievement("FIRST DEPLOYMENT","Complete your first successful class attendance deployment.","Deploy once.",true),
                new Achievement("3-DAY STREAK","Attend classes for 3 consecutive days without missing.","Maintain a 3-day deployed streak.",false),
                new Achievement("PERFECT WEEK","No absences for 7 straight days. Absolute discipline.","Finish 7 days with zero MIA.",false),
                new Achievement("NIGHT OPS","Complete an attendance deployment after 6PM.","Deploy at night.",false),
                new Achievement("MISSION MASTER","Reach the top 3 in Leaderboards.","Place Top 3.",false),
                new Achievement("NO MIA MONTH","Survive 30 days with no missed deployments.","Go 30 days perfect.",false),
            };

            achievementsPageIndex = 0;
        }

        private int TotalAchievementPages
        {
            get
            {
                if (allAchievements == null || allAchievements.Count == 0) return 1;
                return (int)Math.Ceiling(allAchievements.Count / (double)AchievementsPerPage);
            }
        }

        private void SetupAchievementsPanel()
        {
            if (pnlSideTopActions == null) return;

            if (lblSideTopHeader != null)
                lblSideTopHeader.Text = "ACHIEVEMENTS";

            EnsureAchievementPaginationControls();

            foreach (var s in achievementSlots)
                pnlSideTopActions.Controls.Remove(s);

            achievementSlots.Clear();
            achievementIcons.Clear();
            achievementTitles.Clear();
            achievementLocks.Clear();

            for (int i = 0; i < AchievementsPerPage; i++)
            {
                Panel slot = new Panel { BackColor = Color.Transparent, Cursor = Cursors.Hand };

                PictureBox pic = new PictureBox
                {
                    BackColor = Color.Transparent,
                    SizeMode = PictureBoxSizeMode.Zoom
                };

                Label title = new Label
                {
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lockLbl = new Label
                {
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                DashboardFormStyler.StyleAchievementSlot(slot);
                DashboardFormStyler.StyleAchievementIcon(pic);
                DashboardFormStyler.StyleAchievementTitle(title);
                DashboardFormStyler.StyleAchievementLockLabel(lockLbl);

                slot.Controls.Add(pic);
                slot.Controls.Add(title);
                slot.Controls.Add(lockLbl);

                slot.MouseEnter += (s, e) => DashboardFormStyler.SetAchievementHover(slot, true);
                slot.MouseLeave += (s, e) => DashboardFormStyler.SetAchievementHover(slot, false);

                achievementSlots.Add(slot);
                achievementIcons.Add(pic);
                achievementTitles.Add(title);
                achievementLocks.Add(lockLbl);
                pnlSideTopActions.Controls.Add(slot);
            }

            RenderAchievementsPage();
            LayoutAchievementsSlots();
        }

        private void EnsureAchievementPaginationControls()
        {
            if (btnAchPrev == null)
            {
                btnAchPrev = new Button { Name = "btnAchPrev", Text = "PREV" };
                DashboardFormStyler.StyleAchievementNavButton(btnAchPrev);
                btnAchPrev.Click += (s, e) => ChangeAchievementPage(-1);
                pnlSideTopActions.Controls.Add(btnAchPrev);
            }

            if (btnAchNext == null)
            {
                btnAchNext = new Button { Name = "btnAchNext", Text = "NEXT" };
                DashboardFormStyler.StyleAchievementNavButton(btnAchNext);
                btnAchNext.Click += (s, e) => ChangeAchievementPage(1);
                pnlSideTopActions.Controls.Add(btnAchNext);
            }

            if (lblAchPage == null)
            {
                lblAchPage = new Label { Name = "lblAchPage" };
                DashboardFormStyler.StyleAchievementPageLabel(lblAchPage);
                pnlSideTopActions.Controls.Add(lblAchPage);
            }

            btnAchPrev.BringToFront();
            btnAchNext.BringToFront();
            lblAchPage.BringToFront();
        }

        private void ChangeAchievementPage(int delta)
        {
            int total = TotalAchievementPages;
            achievementsPageIndex += delta;

            if (achievementsPageIndex < 0) achievementsPageIndex = 0;
            if (achievementsPageIndex > total - 1) achievementsPageIndex = total - 1;

            RenderAchievementsPage();
            LayoutAchievementsSlots();
        }

        private void RenderAchievementsPage()
        {
            int start = achievementsPageIndex * AchievementsPerPage;

            for (int i = 0; i < AchievementsPerPage; i++)
            {
                int idx = start + i;

                bool hasData = idx < allAchievements.Count;
                Achievement ach = hasData ? allAchievements[idx] : null;

                PictureBox pic = achievementIcons[i];
                Label title = achievementTitles[i];
                Label lockLbl = achievementLocks[i];
                Panel slot = achievementSlots[i];

                slot.Visible = hasData;

                if (!hasData) continue;

                title.Text = ach.Title;
                DashboardFormStyler.ApplyAchievementState(pic, title, lockLbl, ach.Unlocked);

                slot.Tag = ach;
                pic.Tag = ach;
                title.Tag = ach;

                slot.Click -= AchievementSlot_Click;
                pic.Click -= AchievementSlot_Click;
                title.Click -= AchievementSlot_Click;

                slot.Click += AchievementSlot_Click;
                pic.Click += AchievementSlot_Click;
                title.Click += AchievementSlot_Click;
            }

            int totalPages = TotalAchievementPages;
            lblAchPage.Text = $"PAGE {achievementsPageIndex + 1}/{totalPages}";
            btnAchPrev.Enabled = achievementsPageIndex > 0;
            btnAchNext.Enabled = achievementsPageIndex < totalPages - 1;
        }

        private void AchievementSlot_Click(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c?.Tag is Achievement ach)
            {
                ShowAchievementPopup(ach);
            }
        }

        private void ShowAchievementPopup(Achievement ach)
        {
            using (Form pop = new Form())
            {
                pop.StartPosition = FormStartPosition.CenterParent;
                pop.FormBorderStyle = FormBorderStyle.FixedDialog;
                pop.MaximizeBox = false;
                pop.MinimizeBox = false;
                pop.Width = 420;
                pop.Height = 240;

                Label lblTitle = new Label();
                Label lblDesc = new Label();
                Button btnOk = new Button();

                DashboardFormStyler.StyleAchievementPopup(pop, lblTitle, lblDesc, btnOk);

                lblTitle.Text = ach.Title;
                lblDesc.Text = ach.Unlocked
                    ? ach.Description
                    : ("LOCKED ACHIEVEMENT\n\n" + ach.LockedHint);

                btnOk.Click += (s, e) => pop.Close();

                pop.Controls.Add(lblTitle);
                pop.Controls.Add(lblDesc);
                pop.Controls.Add(btnOk);

                pop.ShowDialog(this);
            }
        }

        private void LayoutAchievementsSlots()
        {
            if (pnlSideTopActions == null || achievementSlots.Count == 0) return;

            int padding = 14;
            int gap = 8;
            int navH = 34;

            int headerBottom = (lblSideTopHeader != null)
                ? lblSideTopHeader.Bottom + 8
                : padding;

            int usableH = pnlSideTopActions.Height - headerBottom - padding - navH;
            int usableW = pnlSideTopActions.Width - padding * 2;

            int slotW = (usableW - gap * 2) / 3;
            int slotH = usableH;

            int x = padding;
            for (int i = 0; i < achievementSlots.Count; i++)
            {
                Panel slot = achievementSlots[i];
                slot.Location = new Point(x, headerBottom);
                slot.Size = new Size(slotW, slotH);

                PictureBox pic = achievementIcons[i];
                Label title = achievementTitles[i];
                Label lockLbl = achievementLocks[i];

                int iconSize = Math.Min(slotW - 10, (int)(slotH * 0.55));
                if (iconSize < 42) iconSize = 42;

                pic.Size = new Size(iconSize, iconSize);
                pic.Location = new Point((slotW - iconSize) / 2, 6);

                int titleH = 32;
                title.Size = new Size(slotW - 8, titleH);
                title.Location = new Point(4, pic.Bottom + 4);

                lockLbl.Size = pic.Size;
                lockLbl.Location = pic.Location;

                x += slotW + gap;
            }

            int navY = pnlSideTopActions.Height - padding - navH;

            if (btnAchPrev != null)
            {
                btnAchPrev.Size = new Size(70, navH);
                btnAchPrev.Location = new Point(padding, navY);
            }

            if (btnAchNext != null)
            {
                btnAchNext.Size = new Size(70, navH);
                btnAchNext.Location = new Point(
                    pnlSideTopActions.Width - padding - btnAchNext.Width,
                    navY
                );
            }

            if (lblAchPage != null)
            {
                lblAchPage.Size = new Size(120, navH);
                lblAchPage.Location = new Point(
                    (pnlSideTopActions.Width - lblAchPage.Width) / 2,
                    navY + 2
                );
            }
        }

        // =========================
        // LEADERBOARDS
        // =========================
        private void SetupLeaderboardsPanel()
        {
            if (pnlSideBottomActions == null) return;

            pnlSideBottomActions.AutoScroll = false;

            if (lblSideBottomHeader != null)
                lblSideBottomHeader.Text = "LEADERBOARDS";

            if (btnViewLeaderboards == null)
            {
                btnViewLeaderboards = new Button { Name = "btnViewLeaderboards" };
                DashboardFormStyler.StyleLeaderboardsViewButton(btnViewLeaderboards);
                btnViewLeaderboards.Click += BtnViewLeaderboards_Click;
                pnlSideBottomActions.Controls.Add(btnViewLeaderboards);
            }

            foreach (var s in leaderboardSlots)
                pnlSideBottomActions.Controls.Remove(s);

            leaderboardSlots.Clear();
            leaderboardLabels.Clear();

            var top3 = LoadTop3LeaderboardPlayersSafe();

            for (int i = 0; i < 3; i++)
            {
                Panel slot = new Panel { BackColor = Color.Transparent };

                string display = "Lt. Recruit";
                if (i < top3.Count)
                {
                    string uname = top3[i].UserName;
                    int xp = top3[i].TotalXp;
                    string prefix = GetRankPrefixByXp(xp);
                    display = $"{prefix} {uname}";
                }

                Label lbl = new Label
                {
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = display
                };

                DashboardFormStyler.StyleLeaderboardNameLabel(lbl);
                lbl.Paint += DashboardFormStyler.DrawLeaderboardNameBorder;

                slot.Controls.Add(lbl);

                leaderboardSlots.Add(slot);
                leaderboardLabels.Add(lbl);
                pnlSideBottomActions.Controls.Add(slot);
            }

            LayoutLeaderboardsSlots();
        }

        private class LeaderboardPlayer
        {
            public string UserName;
            public int TotalXp;
            public LeaderboardPlayer(string un, int xp)
            {
                UserName = un;
                TotalXp = xp;
            }
        }

        private List<LeaderboardPlayer> LoadTop3LeaderboardPlayersSafe()
        {
            var list = new List<LeaderboardPlayer>();

            try
            {
                const string q = @"
SELECT 
    ui.UserName AS Player,
    IFNULL(us.total_xp,0) AS TotalXp
FROM user_statistics us
JOIN user_info ui ON ui.UserName = us.UserName
LEFT JOIN user_status st ON st.username = ui.UserName
WHERE (st.status IS NULL OR st.status = 'ACTIVE')
ORDER BY TotalXp DESC, Player ASC
LIMIT 3;";

                var dt = DbHelper.ExecuteQuery(q);

                foreach (DataRow r in dt.Rows)
                {
                    string un = r["Player"]?.ToString();
                    int xp = 0;
                    int.TryParse(r["TotalXp"]?.ToString(), out xp);

                    if (!string.IsNullOrWhiteSpace(un))
                        list.Add(new LeaderboardPlayer(un, xp));
                }
            }
            catch
            {
                // silent
            }

            while (list.Count < 3)
                list.Add(new LeaderboardPlayer("Recruit", 0));

            return list;
        }

        private void BtnViewLeaderboards_Click(object sender, EventArgs e)
        {
            using (var frm = new LeaderboardsForm(currentUserId))
            {
                frm.ShowDialog(this);
            }
        }

        private void LayoutLeaderboardsSlots()
        {
            if (pnlSideBottomActions == null || leaderboardSlots.Count == 0) return;

            int padding = 14;
            int gap = 8;

            int btnW = 64;
            int btnH = 28;

            int headerTop = (lblSideBottomHeader != null) ? lblSideBottomHeader.Top : padding;

            if (btnViewLeaderboards != null)
            {
                btnViewLeaderboards.Size = new Size(btnW, btnH);
                btnViewLeaderboards.Location = new Point(
                    pnlSideBottomActions.Width - padding - btnW,
                    headerTop - 3
                );
            }

            int headerBottom = (lblSideBottomHeader != null)
                ? lblSideBottomHeader.Bottom + 8
                : padding;

            int usableH = pnlSideBottomActions.Height - headerBottom - padding;
            if (usableH < 120) usableH = 120;

            int slotH = (usableH - gap * 2) / 3;
            if (slotH < 48) slotH = 48;

            int slotW = pnlSideBottomActions.Width - padding * 2;

            int y = headerBottom;
            for (int i = 0; i < leaderboardSlots.Count; i++)
            {
                Panel slot = leaderboardSlots[i];
                slot.Location = new Point(padding, y);
                slot.Size = new Size(slotW, slotH);

                Label lbl = leaderboardLabels[i];
                int labelPad = 6;
                lbl.Location = new Point(labelPad, labelPad);
                lbl.Size = new Size(slotW - labelPad * 2, slotH - labelPad * 2);

                y += slotH + gap;
            }
        }

        // =========================
        // ADMIN
        // =========================
        private void PbAdminLogo_Click(object sender, EventArgs e)
        {
            ShowAdminPasswordPrompt();
        }

        private void ShowAdminPasswordPrompt()
        {
            using (var prompt = new HudPasswordPrompt("ADMIN ACCESS", "ENTER ADMIN PASSWORD"))
            {
                var res = prompt.ShowDialog(this);

                if (res != DialogResult.OK)
                    return;

                if (prompt.PasswordText == ADMIN_PASSWORD)
                {
                    HudMessageBox.Show(
                        "ADMIN MODE UNLOCKED.",
                        "ACCESS GRANTED",
                        HudMessageBoxButtons.OK,
                        HudMessageBoxIcon.Success,
                        this
                    );

                    using (var frm = new AdminAccessForm())
                    {
                        frm.ShowDialog(this);
                    }
                }
                else
                {
                    HudMessageBox.Show(
                        "INVALID PASSWORD.",
                        "ACCESS DENIED",
                        HudMessageBoxButtons.OK,
                        HudMessageBoxIcon.Warning,
                        this
                    );
                }
            }
        }

        // =========================
        // SIDEQUESTS (deployment continues)
        // =========================
        private void BtnQuest1_Click(object sender, EventArgs e)
        {
            HudMessageBox.Show(
                "Rock Papers And Meteors",
                "SIDE QUEST",
                HudMessageBoxButtons.OK,
                HudMessageBoxIcon.Info,
                this
            );

            using (var r = new RpsGameForm(currentUserId))
            {
                r.ShowDialog(this);
            }

            LoadUserProfileSafe();
            SetupLeaderboardsPanel();
            ApplyUI();
        }

        private void BtnQuest2_Click(object sender, EventArgs e)
        {
            HudMessageBox.Show(
                "TIX TAX TOE.",
                "SIDE QUEST",
                HudMessageBoxButtons.OK,
                HudMessageBoxIcon.Info,
                this
            );

            this.Hide();

            using (var game = new TicTacToe(currentUserId))
            {
                game.ShowDialog();
            }

            this.Show();

            LoadUserProfileSafe();
            SetupLeaderboardsPanel();
        }

        private void BtnQuest3_Click(object sender, EventArgs e)
        {
            HudMessageBox.Show(
                "SNAKE PROTOCOL.",
                "SIDE QUEST",
                HudMessageBoxButtons.OK,
                HudMessageBoxIcon.Info,
                this
            );

            using (Form1 game = new Form1(currentUserId))
            {
                this.Hide();
                game.ShowDialog(this);
                this.Show();

                LoadUserProfileSafe();
                SetupLeaderboardsPanel();
            }
        }

        // =========================
        // LOGOUT
        // =========================
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            DashboardFormStyler.PaintGradientBackground(this, e);
        }
    }
}
