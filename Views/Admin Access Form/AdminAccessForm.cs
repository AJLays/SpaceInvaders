using SpaceInvaders.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SpaceInvaders
{
    public partial class AdminAccessForm : Form
    {
        private Panel shadow;
        private string selectedTable = null;

        private List<string> allTables = new List<string>();

        private DataTable currentTableData = null;
        private ContextMenuStrip gridMenu;
        private ToolStripMenuItem miBan;
        private ToolStripMenuItem miUnban;

        public AdminAccessForm()
        {
            InitializeComponent();

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            KeyPreview = true;

            Load += AdminAccessForm_Load;
            Resize += AdminAccessForm_Resize;
            KeyDown += AdminAccessForm_KeyDown;

            btnBack.Click += (s, e) => Close();
            btnReloadTables.Click += (s, e) => LoadTables();
            btnRefresh.Click += (s, e) => RefreshCurrentTable();
            txtSearch.TextChanged += (s, e) => ApplyTableFilter();
            lstTables.SelectedIndexChanged += LstTables_SelectedIndexChanged;

            SetupBanMenu();
            gridDb.CellMouseDown += GridDb_CellMouseDown;

            btnBanUser.Click += (s, e) => TryBanSelectedRow(true);
            btnUnbanUser.Click += (s, e) => TryUnbanSelectedRow(true);
        }

        private void AdminAccessForm_Load(object sender, EventArgs e)
        {
            // ✅ Dummy subtitle label (since you deleted lblSubtitle from Designer,
            // but SetupStaticUI likely still expects it)
            Label dummySubtitle = new Label();
            dummySubtitle.Visible = false;
            dummySubtitle.Text = "";
            dummySubtitle.Size = new System.Drawing.Size(0, 0);

            // ✅ Use the ORIGINAL parameter order expected by your Styler
            AdminAccessFormStyler.SetupStaticUI(
                pnlCard, pnlHeader, pnlLeft, pnlRight, pnlTopBar, pnlFooter,
                lblTitle, dummySubtitle,
                lblTablesHeader, lblActiveTable, lblRowCount, lblStatus,
                txtSearch, lstTables,
                btnBack, btnRefresh, btnReloadTables,
                gridDb
            );

            // ✅ center text for these buttons
            btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btnReloadTables.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            ApplyUI();
            LoadTables();
        }

        private void AdminAccessForm_Resize(object sender, EventArgs e) => ApplyUI();

        private void ApplyUI() => shadow = AdminAccessFormStyler.ApplyRuntimeLayout(this, pnlCard, shadow);

        private void AdminAccessForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.B) TryBanSelectedRow(confirm: true);
            if (e.KeyCode == Keys.U) TryUnbanSelectedRow(confirm: true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            AdminAccessFormStyler.PaintGradientBackground(this, e);
        }

        private void LoadTables()
        {
            lblStatus.Text = "SCANNING DATABASE...";
            lblRowCount.Text = "ROWS: 0";
            lblActiveTable.Text = "SELECT A TABLE";
            selectedTable = null;
            gridDb.DataSource = null;
            currentTableData = null;

            allTables.Clear();
            lstTables.Items.Clear();

            try
            {
                string q =
                    "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES " +
                    "WHERE TABLE_SCHEMA = DATABASE() ORDER BY TABLE_NAME;";

                DataTable dt = DbHelper.ExecuteQuery(q);

                foreach (DataRow r in dt.Rows)
                {
                    string name = r["TABLE_NAME"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name))
                        allTables.Add(name);
                }

                ApplyTableFilter();
                lblStatus.Text = $"TABLES LOADED: {allTables.Count}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "FAILED TO LOAD TABLES: " + ex.Message;
            }
        }

        private void ApplyTableFilter()
        {
            string filter = (txtSearch.Text ?? "").Trim().ToLowerInvariant();

            var filtered = string.IsNullOrWhiteSpace(filter)
                ? allTables
                : allTables.Where(t => t.ToLowerInvariant().Contains(filter)).ToList();

            lstTables.BeginUpdate();
            lstTables.Items.Clear();
            foreach (var t in filtered)
                lstTables.Items.Add(t);
            lstTables.EndUpdate();
        }

        private void LstTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTables.SelectedItem == null) return;

            string table = lstTables.SelectedItem.ToString();
            selectedTable = table;
            LoadTableData(table);
        }

        private void RefreshCurrentTable()
        {
            if (string.IsNullOrWhiteSpace(selectedTable)) return;
            LoadTableData(selectedTable);
        }

        private void LoadTableData(string tableName)
        {
            lblStatus.Text = $"LOADING: {tableName}";
            lblRowCount.Text = "ROWS: 0";
            lblActiveTable.Text = $"TABLE: {tableName}";

            try
            {
                string q = $"SELECT * FROM `{tableName}`;";
                DataTable dt = DbHelper.ExecuteQuery(q);

                currentTableData = dt;
                gridDb.DataSource = dt;

                lblRowCount.Text = $"ROWS: {dt.Rows.Count}";
                lblStatus.Text = $"READY. LOADED {tableName}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "FAILED TO LOAD TABLE: " + ex.Message;
            }
        }

        private void SetupBanMenu()
        {
            gridMenu = new ContextMenuStrip();

            miBan = new ToolStripMenuItem("BAN (B)");
            miUnban = new ToolStripMenuItem("UNBAN (U)");

            miBan.Click += (s, e) => TryBanSelectedRow(true);
            miUnban.Click += (s, e) => TryUnbanSelectedRow(true);

            gridMenu.Items.Add(miBan);
            gridMenu.Items.Add(miUnban);
        }

        private void GridDb_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;

            gridDb.ClearSelection();
            gridDb.Rows[e.RowIndex].Selected = true;
            gridDb.CurrentCell = gridDb.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];

            bool can = TryGetUsernameFromSelectedRow(out _);
            miBan.Enabled = can;
            miUnban.Enabled = can;

            gridMenu.Show(Cursor.Position);
        }

        private bool TryGetUsernameFromSelectedRow(out string username)
        {
            username = null;

            DataGridViewRow row = null;

            if (gridDb.SelectedRows != null && gridDb.SelectedRows.Count > 0)
                row = gridDb.SelectedRows[0];
            else if (gridDb.CurrentRow != null)
                row = gridDb.CurrentRow;

            if (row == null) return false;

            string[] candidates = new[] { "username", "UserName", "user_name" };

            foreach (string want in candidates)
            {
                int idx = -1;

                for (int i = 0; i < gridDb.Columns.Count; i++)
                {
                    var col = gridDb.Columns[i];
                    if (col == null) continue;

                    if (string.Equals(col.Name, want, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.HeaderText, want, StringComparison.OrdinalIgnoreCase))
                    {
                        idx = i;
                        break;
                    }
                }

                if (idx >= 0 && idx < row.Cells.Count)
                {
                    var v = row.Cells[idx].Value;
                    if (v != null && v != DBNull.Value)
                    {
                        username = v.ToString().Trim();
                        return !string.IsNullOrWhiteSpace(username);
                    }
                }
            }

            return false;
        }

        private void SetUserStatus(string username, string status)
        {
            string qUpdate = "UPDATE user_status SET status=@s WHERE username=@u;";
            int affected = DbHelper.ExecuteNonQuery(qUpdate, c =>
            {
                c.Parameters.AddWithValue("@u", username);
                c.Parameters.AddWithValue("@s", status);
            });

            if (affected == 0)
            {
                string qInsert = "INSERT INTO user_status (username, status) VALUES (@u, @s);";
                DbHelper.ExecuteNonQuery(qInsert, c =>
                {
                    c.Parameters.AddWithValue("@u", username);
                    c.Parameters.AddWithValue("@s", status);
                });
            }
        }

        private void TryBanSelectedRow(bool confirm)
        {
            if (!TryGetUsernameFromSelectedRow(out string username)) return;

            if (confirm)
            {
                var ans = HudMessageBox.Show(
                    $"Ban user:\n{username} ?",
                    "BAN USER",
                    HudMessageBoxButtons.YesNo,
                    HudMessageBoxIcon.Warning,
                    this,
                    "BAN",
                    "CANCEL"
                );
                if (ans != DialogResult.Yes) return;
            }

            SetUserStatus(username, "BANNED");
            RefreshCurrentTable();
        }

        private void TryUnbanSelectedRow(bool confirm)
        {
            if (!TryGetUsernameFromSelectedRow(out string username)) return;

            if (confirm)
            {
                var ans = HudMessageBox.Show(
                    $"Unban user:\n{username} ?",
                    "UNBAN USER",
                    HudMessageBoxButtons.YesNo,
                    HudMessageBoxIcon.Info,
                    this,
                    "UNBAN",
                    "CANCEL"
                );
                if (ans != DialogResult.Yes) return;
            }

            SetUserStatus(username, "ACTIVE");
            RefreshCurrentTable();
        }
    }
}
