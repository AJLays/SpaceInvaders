using SpaceInvaders.Data;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceInvaders.Views.Alien_RPS_Form.Leaderboards_Form
{
    public partial class RPSLeaderboardsForm : Form
    {
        public RPSLeaderboardsForm()
        {
            InitializeComponent();
            InitializeLeaderboardsGrid();

            dgvLeaderboards.SelectionChanged += (s, e) =>
            {
                dgvLeaderboards.ClearSelection();
            };

            Load += RPSLeaderboardsForm_Load;
        }

        private void RPSLeaderboardsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void DgvLeaderboards_Paint(object sender, PaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            using (Pen pen = new Pen(Color.FromArgb(67, 222, 202), 1))
            {
                Rectangle rect = new Rectangle(0, 0, dgv.ClientSize.Width - 1, dgv.ClientSize.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void InitializeLeaderboardsGrid()
        {
            dgvLeaderboards.Columns.Clear();

            dgvLeaderboards.Columns.Add("Player", "Player");
            dgvLeaderboards.Columns.Add("TotalWins", "Total Wins");
            dgvLeaderboards.Columns.Add("TotalXp", "Total Xp");

            dgvLeaderboards.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dgvLeaderboards.Columns)
                col.ReadOnly = true;

            dgvLeaderboards.AllowUserToAddRows = false;
            dgvLeaderboards.AllowUserToDeleteRows = false;
            dgvLeaderboards.AllowUserToOrderColumns = true;
            dgvLeaderboards.AllowUserToResizeColumns = false;
            dgvLeaderboards.AllowUserToResizeRows = false;
            dgvLeaderboards.RowHeadersVisible = false;

            foreach (DataGridViewColumn col in dgvLeaderboards.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            dgvLeaderboards.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
            dgvLeaderboards.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
            dgvLeaderboards.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgvLeaderboards.Paint -= DgvLeaderboards_Paint;
            dgvLeaderboards.Paint += DgvLeaderboards_Paint;
        }

        private void LoadData()
        {
            dgvLeaderboards.Rows.Clear();

            try
            {
                const string q = @"
SELECT UserName, rps_score, total_xp
FROM user_statistics
ORDER BY rps_score DESC, total_xp DESC, UserName ASC;";

                DataTable dt = DbHelper.ExecuteQuery(q);

                foreach (DataRow r in dt.Rows)
                {
                    string uname = r["UserName"]?.ToString() ?? "";
                    int wins = 0;
                    int xp = 0;

                    int.TryParse(r["rps_score"]?.ToString(), out wins);
                    int.TryParse(r["total_xp"]?.ToString(), out xp);

                    dgvLeaderboards.Rows.Add(uname, wins, xp);
                }

                dgvLeaderboards.ClearSelection();
            }
            catch (Exception ex)
            {
                HudMessageBox.Show(
                    "Failed to load RPS leaderboards.\n\n" + ex.Message,
                    "DB ERROR",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Error,
                    this
                );
            }
        }

        private void btnGoBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}
