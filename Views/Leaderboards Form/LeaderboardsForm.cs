// LeaderboardsForm.cs  (C# 7.3 compatible)
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing; // ✅ added (for Point/Size)
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using SpaceInvaders.Data; // DbHelper/DbConnectionFactory/DbConfig

namespace SpaceInvaders
{
    public partial class LeaderboardsForm : Form
    {
        private Panel shadow;
        private readonly int currentUserId;

        private enum RankType { XP, SQ1, SQ2, SQ3 }
        private RankType activeType = RankType.XP;

        private DataTable currentTable;

        // Smooth transition state (explicit WinForms Timer to avoid ambiguity)
        private System.Windows.Forms.Timer transitionTimer;
        private RankType pendingType;
        private string pendingScope;

        // ✅ NEW: Back to Dashboard button (bottom-right)
        private Button btnBackToDashboard;

        public LeaderboardsForm(int userId)
        {
            InitializeComponent();

            currentUserId = userId;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            KeyPreview = true;

            Load += LeaderboardsForm_Load;
            Resize += LeaderboardsForm_Resize;
            KeyDown += LeaderboardsForm_KeyDown;

            btnBack.Click += (s, e) => Close();
            btnRefresh.Click += (s, e) => ReloadActiveLeaderboardSmooth();

            // XP = show all (everyone)
            btnTabXP.Click += (s, e) => SwitchTypeSmooth(RankType.XP);
            btnTabSQ1.Click += (s, e) => SwitchTypeSmooth(RankType.SQ1);
            btnTabSQ2.Click += (s, e) => SwitchTypeSmooth(RankType.SQ2);
            btnTabSQ3.Click += (s, e) => SwitchTypeSmooth(RankType.SQ3);

            cmbScope.SelectedIndexChanged += (s, e) => ReloadActiveLeaderboardSmooth();
            txtSearch.TextChanged += (s, e) => ApplySearchFilter();
        }

        private void LeaderboardsForm_Load(object sender, EventArgs e)
        {
            LeaderboardsFormStyler.SetupStaticUI(
                pnlCard, pnlHeader, pnlTabs, pnlGrid, pnlTop3, pnlFooter,
                lblTitle, lblSubtitle, lblTop3Header,
                btnBack, btnRefresh,
                btnTabXP, btnTabSQ1, btnTabSQ2, btnTabSQ3,
                dgvLeaderboard,
                lblTop1Rank, lblTop1Name, lblTop1Score,
                lblTop2Rank, lblTop2Name, lblTop2Score,
                lblTop3Rank, lblTop3Name, lblTop3Score,
                lblScope, cmbScope, lblSearch, txtSearch, lblCount, lblLastSync
            );

            int tabH = 70; // tweak this number

            btnTabXP.AutoSize = false;
            btnTabSQ1.AutoSize = false;
            btnTabSQ2.AutoSize = false;
            btnTabSQ3.AutoSize = false;

            btnTabXP.Height = tabH;
            btnTabSQ1.Height = tabH;
            btnTabSQ2.Height = tabH;
            btnTabSQ3.Height = tabH;
            pnlTabs.Height = tabH + 16; // tweak padding if needed

            // ✅ Quest button text (Quest 1 text now wraps so it fully shows)
            btnTabSQ1.Text = "ROCKS, PAPERS,\r\nAND METEORS";
            btnTabSQ2.Text = "TIX-TAX-TXOE";
            btnTabSQ3.Text = "SNAKE PROTOCOL";

            // ✅ NEW: Back to Dashboard button (bottom-right in footer)
            EnsureBackToDashboardButton();

            // Make the grid non-resizable and keep columns at fixed logical sizes
            LockLeaderboardGridSizing();

            // Reduce flicker + make switching smoother
            EnableDoubleBuffering(dgvLeaderboard);

            cmbScope.Items.Clear();
            cmbScope.Items.AddRange(new object[] { "All-Time", "This Month", "This Week" });
            cmbScope.SelectedIndex = 0;

            ApplyUI();
            ReloadActiveLeaderboardSmooth();
        }

        private void EnsureBackToDashboardButton()
        {
            if (pnlFooter == null) return;

            if (btnBackToDashboard == null)
            {
                btnBackToDashboard = new Button
                {
                    Name = "btnBackToDashboard",
                    Text = "BACK TO DASHBOARD",
                    AutoSize = false
                };

                // ✅ HUD / light neon styling (matches your vibe)
                btnBackToDashboard.FlatStyle = FlatStyle.Flat;
                btnBackToDashboard.FlatAppearance.BorderSize = 2;

                // Light neon + dark panel base
                btnBackToDashboard.BackColor = Color.FromArgb(12, 28, 34);       // dark teal-ish
                btnBackToDashboard.ForeColor = Color.FromArgb(0x25, 0xF3, 0xE8); // #25F3E8 neon cyan
                btnBackToDashboard.FlatAppearance.BorderColor = Color.FromArgb(0x25, 0xF3, 0xE8);

                btnBackToDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btnBackToDashboard.Cursor = Cursors.Hand;

                // Optional hover glow effect (still minimal)
                btnBackToDashboard.MouseEnter += (s, e) =>
                {
                    btnBackToDashboard.BackColor = Color.FromArgb(16, 40, 48);
                };
                btnBackToDashboard.MouseLeave += (s, e) =>
                {
                    btnBackToDashboard.BackColor = Color.FromArgb(12, 28, 34);
                };

                btnBackToDashboard.Size = new Size(230, 44);
                btnBackToDashboard.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;

                btnBackToDashboard.Click += BtnBackToDashboard_Click;

                pnlFooter.Controls.Add(btnBackToDashboard);

                pnlFooter.Resize -= PnlFooter_Resize;
                pnlFooter.Resize += PnlFooter_Resize;
            }

            PositionBackToDashboardButton();
            btnBackToDashboard.BringToFront();
        }




        private void PnlFooter_Resize(object sender, EventArgs e)
        {
            PositionBackToDashboardButton();
        }

        private void PositionBackToDashboardButton()
        {
            if (pnlFooter == null || btnBackToDashboard == null) return;

            int padRight = 18;
            int padBottom = 10;

            // ✅ better placement: right-aligned + vertically centered in footer
            int x = pnlFooter.ClientSize.Width - padRight - btnBackToDashboard.Width;
            int y = (pnlFooter.ClientSize.Height - btnBackToDashboard.Height) / 2;

            // fallback if footer becomes too small
            if (y < padBottom) y = pnlFooter.ClientSize.Height - padBottom - btnBackToDashboard.Height;
            if (x < padRight) x = padRight;
            if (y < padBottom) y = padBottom;

            btnBackToDashboard.Location = new Point(x, y);
        }

        private void BtnBackToDashboard_Click(object sender, EventArgs e)
        {
            // Opens Dashboard using the same userId, then closes this form
            var dash = new DashboardForm(currentUserId);
            dash.Show();
            Close();
        }

        private void LeaderboardsForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = LeaderboardsFormStyler.ApplyRuntimeLayout(
                this, pnlCard, shadow, pnlHeader, pnlTabs, pnlMain, pnlFooter, pnlTop3
            );

            // lock the left/right split so the grid stops at the Top3 vertical line
            pnlTop3.Dock = DockStyle.Right;
            pnlGrid.Dock = DockStyle.Fill;
            dgvLeaderboard.Dock = DockStyle.Fill;

            // ✅ keep footer button positioned correctly after runtime layout changes
            PositionBackToDashboardButton();
        }

        private void SwitchTypeSmooth(RankType type)
        {
            activeType = type;
            LeaderboardsFormStyler.SetActiveTab(btnTabXP, btnTabSQ1, btnTabSQ2, btnTabSQ3, activeType);
            ReloadActiveLeaderboardSmooth();
        }

        private void ReloadActiveLeaderboardSmooth()
        {
            string scope = cmbScope.SelectedItem != null ? cmbScope.SelectedItem.ToString() : "All-Time";
            StartGridTransition(activeType, scope);
        }

        private void StartGridTransition(RankType type, string scope)
        {
            pendingType = type;
            pendingScope = scope;

            if (transitionTimer != null)
            {
                transitionTimer.Stop();
                transitionTimer.Tick -= TransitionTimer_Tick;
                transitionTimer.Dispose();
                transitionTimer = null;
            }

            dgvLeaderboard.Enabled = false;
            dgvLeaderboard.Visible = false;

            transitionTimer = new System.Windows.Forms.Timer();
            transitionTimer.Interval = 90;
            transitionTimer.Tick += TransitionTimer_Tick;
            transitionTimer.Start();
        }

        private void TransitionTimer_Tick(object sender, EventArgs e)
        {
            transitionTimer.Stop();
            transitionTimer.Tick -= TransitionTimer_Tick;
            transitionTimer.Dispose();
            transitionTimer = null;

            currentTable = LoadLeaderboardDataSafe(pendingType, pendingScope);
            dgvLeaderboard.DataSource = currentTable;

            ConfigureLeaderboardGridColumns();

            ApplySearchFilter();
            UpdateTop3Panel();
            UpdateCountsAndSync();

            dgvLeaderboard.Visible = true;
            dgvLeaderboard.Enabled = true;
        }

        private void ApplySearchFilter()
        {
            if (currentTable == null) return;

            string q = (txtSearch.Text ?? "").Trim().Replace("'", "''");
            DataView view = currentTable.DefaultView;

            if (string.IsNullOrWhiteSpace(q))
                view.RowFilter = "";
            else
                view.RowFilter = "Name LIKE '%" + q + "%'";

            dgvLeaderboard.DataSource = view.ToTable();
            ConfigureLeaderboardGridColumns();

            lblCount.Text = "TOTAL CADETS: " + view.Count;
            UpdateTop3Panel();
        }

        private void UpdateCountsAndSync()
        {
            int count = 0;
            DataTable dt = dgvLeaderboard.DataSource as DataTable;
            if (dt != null)
                count = dt.Rows.Count;

            lblCount.Text = "TOTAL CADETS: " + count;
            lblLastSync.Text = "Last Sync: " + DateTime.Now.ToString("hh:mm tt");
        }

        private void UpdateTop3Panel()
        {
            var rows = new List<DataRow>();

            DataTable dt = dgvLeaderboard.DataSource as DataTable;
            if (dt != null)
                rows = dt.AsEnumerable().Take(3).ToList();

            SetTopSlot(rows, 0, lblTop1Rank, lblTop1Name, lblTop1Score);
            SetTopSlot(rows, 1, lblTop2Rank, lblTop2Name, lblTop2Score);
            SetTopSlot(rows, 2, lblTop3Rank, lblTop3Name, lblTop3Score);

            switch (activeType)
            {
                case RankType.XP:
                    lblTop3Header.Text = "TOP 3 XP CADETS";
                    break;
                case RankType.SQ1:
                    lblTop3Header.Text = "TOP 3 RPS CADETS";
                    break;
                case RankType.SQ2:
                    lblTop3Header.Text = "TOP 3 TICTACTOE CADETS";
                    break;
                case RankType.SQ3:
                    lblTop3Header.Text = "TOP 3 SNAKE CADETS";
                    break;
                default:
                    lblTop3Header.Text = "TOP 3 PODIUM";
                    break;
            }
        }

        private void SetTopSlot(List<DataRow> rows, int idx, Label rank, Label name, Label score)
        {
            if (idx >= rows.Count)
            {
                rank.Text = "#" + (idx + 1);
                name.Text = "---";
                score.Text = "---";
                return;
            }

            DataRow r = rows[idx];
            rank.Text = "#" + (idx + 1);
            name.Text = r.Table.Columns.Contains("Name") && r["Name"] != null ? r["Name"].ToString() : "---";
            score.Text = r.Table.Columns.Contains("Score") && r["Score"] != null ? r["Score"].ToString() : "---";
        }

        private DataTable LoadLeaderboardDataSafe(RankType type, string scope)
        {
            try
            {
                string scoreExpr;
                string scoreFilterForQuestButtons = "";

                switch (type)
                {
                    case RankType.XP:
                        scoreExpr = "us.total_xp";
                        scoreFilterForQuestButtons = "";
                        break;

                    case RankType.SQ1:
                        scoreExpr = "us.rps_score";
                        scoreFilterForQuestButtons = " AND us.rps_score IS NOT NULL AND us.rps_score > 0 ";
                        break;

                    case RankType.SQ2:
                        scoreExpr = "us.tictactoe_score";
                        scoreFilterForQuestButtons = " AND us.tictactoe_score IS NOT NULL AND us.tictactoe_score > 0 ";
                        break;

                    case RankType.SQ3:
                        scoreExpr = "us.snake_score";
                        scoreFilterForQuestButtons = " AND us.snake_score IS NOT NULL AND us.snake_score > 0 ";
                        break;

                    default:
                        scoreExpr = "us.total_xp";
                        scoreFilterForQuestButtons = "";
                        break;
                }

                string whereScope = "";
                if (scope == "This Month")
                    whereScope = "";
                else if (scope == "This Week")
                    whereScope = "";

                string where = "WHERE 1=1 " + scoreFilterForQuestButtons;

                string q =
                    "SELECT " +
                    "  ui.UserName AS Name, " +
                    "  " + scoreExpr + " AS Score, " +
                    "  us.total_xp AS TotalXp " +
                    "FROM user_info ui " +
                    "JOIN user_statistics us ON us.UserName = ui.UserName " +
                    where + " " +
                    whereScope + " " +
                    "ORDER BY Score DESC";

                DataTable dt = DbHelper.ExecuteQuery(q);
                return NormalizeLeaderboardTable(dt);
            }
            catch
            {
                return NormalizeLeaderboardTable(null);
            }
        }

        private DataTable NormalizeLeaderboardTable(DataTable dt)
        {
            DataTable outDt = new DataTable();
            outDt.Columns.Add("Rank", typeof(int));
            outDt.Columns.Add("Name", typeof(string));
            outDt.Columns.Add("Title", typeof(string));
            outDt.Columns.Add("Score", typeof(int));

            if (dt == null || !dt.Columns.Contains("Name") || !dt.Columns.Contains("Score"))
                return outDt;

            int rank = 1;
            foreach (DataRow r in dt.Rows)
            {
                string name = r["Name"] != null ? r["Name"].ToString() : "";

                int xp = 0;
                if (dt.Columns.Contains("TotalXp") && r["TotalXp"] != DBNull.Value)
                {
                    int.TryParse(r["TotalXp"].ToString(), out xp);
                }
                string title = GetRankTitleFromXp(xp);

                int score = 0;
                if (r["Score"] != null && r["Score"] != DBNull.Value)
                {
                    int parsed;
                    if (int.TryParse(r["Score"].ToString(), out parsed))
                        score = parsed;
                }

                outDt.Rows.Add(rank, name, title, score);
                rank++;
            }

            return outDt;
        }

        private void LockLeaderboardGridSizing()
        {
            dgvLeaderboard.AllowUserToResizeColumns = false;
            dgvLeaderboard.AllowUserToResizeRows = false;
            dgvLeaderboard.AllowUserToOrderColumns = false;

            dgvLeaderboard.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvLeaderboard.MultiSelect = false;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.ScrollBars = ScrollBars.Vertical;

            dgvLeaderboard.DataBindingComplete -= DgvLeaderboard_DataBindingComplete;
            dgvLeaderboard.DataBindingComplete += DgvLeaderboard_DataBindingComplete;
        }

        private void DgvLeaderboard_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ConfigureLeaderboardGridColumns();
        }

        private void ConfigureLeaderboardGridColumns()
        {
            if (dgvLeaderboard == null) return;
            if (dgvLeaderboard.Columns == null || dgvLeaderboard.Columns.Count == 0) return;

            TrySetDisplayIndex("Rank", 0);
            TrySetDisplayIndex("Name", 1);
            TrySetDisplayIndex("Title", 2);
            TrySetDisplayIndex("Score", 3);

            SetFixedColumn("Rank", 80, DataGridViewContentAlignment.MiddleCenter);
            SetFixedColumn("Name", 420, DataGridViewContentAlignment.MiddleLeft);
            SetFixedColumn("Title", 325, DataGridViewContentAlignment.MiddleCenter);

            if (dgvLeaderboard.Columns.Contains("Score"))
            {
                SetFixedColumn("Score", 325, DataGridViewContentAlignment.MiddleCenter);

                if (activeType == RankType.XP)
                    dgvLeaderboard.Columns["Score"].HeaderText = "Total XP";
                else if (activeType == RankType.SQ1 || activeType == RankType.SQ2 || activeType == RankType.SQ3)
                    dgvLeaderboard.Columns["Score"].HeaderText = "Total Aliens Destroyed";
                else
                    dgvLeaderboard.Columns["Score"].HeaderText = "Score";
            }

            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        }

        private void TrySetDisplayIndex(string colName, int displayIndex)
        {
            if (!dgvLeaderboard.Columns.Contains(colName)) return;
            dgvLeaderboard.Columns[colName].DisplayIndex = displayIndex;
        }

        private void SetFixedColumn(string colName, int width, DataGridViewContentAlignment align)
        {
            if (!dgvLeaderboard.Columns.Contains(colName)) return;

            var c = dgvLeaderboard.Columns[colName];
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            c.Width = width;
            c.MinimumWidth = width;
            c.Resizable = DataGridViewTriState.False;

            c.DefaultCellStyle.Alignment = align;
            c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void EnableDoubleBuffering(DataGridView grid)
        {
            if (grid == null) return;
            try
            {
                typeof(DataGridView).InvokeMember(
                    "DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                    null,
                    grid,
                    new object[] { true }
                );
            }
            catch
            {
                // ignore
            }
        }

        private const int RankXpThreshold = 5000;

        private readonly string[] RankNames =
        {
            "LIEUTENANT",
            "CAPTAIN",
            "MAJOR",
            "COLONEL",
            "GENERAL"
        };

        private string GetRankTitleFromXp(int xp)
        {
            int idx = xp / RankXpThreshold;
            if (idx < 0) idx = 0;
            if (idx >= RankNames.Length) idx = RankNames.Length - 1;
            return RankNames[idx];
        }

        private void LeaderboardsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            LeaderboardsFormStyler.PaintGradientBackground(this, e);
        }
    }
}
