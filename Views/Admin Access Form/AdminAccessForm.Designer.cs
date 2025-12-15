// AdminAccessForm.Designer.cs
namespace SpaceInvaders
{
    partial class AdminAccessForm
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
            pnlCard = new Panel();
            pnlFooter = new Panel();
            lblStatus = new Label();
            pnlMain = new Panel();
            pnlRight = new Panel();
            gridDb = new DataGridView();
            pnlTopBar = new Panel();
            lblRowCount = new Label();
            btnReloadTables = new Button();
            btnRefresh = new Button();
            btnBanUser = new Button();
            btnUnbanUser = new Button();
            lblActiveTable = new Label();
            pnlLeft = new Panel();
            lstTables = new ListBox();
            txtSearch = new TextBox();
            lblTablesHeader = new Label();
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            pnlCard.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDb).BeginInit();
            pnlTopBar.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.Transparent;
            pnlCard.Controls.Add(pnlFooter);
            pnlCard.Controls.Add(pnlMain);
            pnlCard.Controls.Add(pnlHeader);
            pnlCard.Location = new Point(30, 30);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1200, 700);
            pnlCard.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.Transparent;
            pnlFooter.Controls.Add(lblStatus);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 652);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14);
            pnlFooter.Size = new Size(1200, 48);
            pnlFooter.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Location = new Point(14, 14);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1172, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "READY.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Dock = DockStyle.Fill;

            // ✅ FIX: remove “empty strip” under header by docking main directly under new header height
            pnlMain.Location = new Point(0, 80);

            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(14);

            // ✅ FIX: match pnlCard height math (700 - footer 48 - header 60 = 592)
            pnlMain.Size = new Size(1200, 592);

            pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.Transparent;
            pnlRight.Controls.Add(gridDb);
            pnlRight.Controls.Add(pnlTopBar);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(334, 14);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14);
            pnlRight.Size = new Size(852, 564);
            pnlRight.TabIndex = 0;
            // 
            // gridDb
            // 
            gridDb.AllowUserToAddRows = false;
            gridDb.AllowUserToDeleteRows = false;
            gridDb.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDb.ColumnHeadersHeight = 29;
            gridDb.Dock = DockStyle.Fill;
            gridDb.Location = new Point(14, 60);
            gridDb.MultiSelect = false;
            gridDb.Name = "gridDb";
            gridDb.ReadOnly = true;
            gridDb.RowHeadersVisible = false;
            gridDb.RowHeadersWidth = 51;
            gridDb.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDb.Size = new Size(824, 490);
            gridDb.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.Transparent;
            pnlTopBar.Controls.Add(lblRowCount);
            pnlTopBar.Controls.Add(btnReloadTables);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Controls.Add(btnUnbanUser);
            pnlTopBar.Controls.Add(btnBanUser);
            pnlTopBar.Controls.Add(lblActiveTable);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(14, 14);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(824, 46);
            pnlTopBar.TabIndex = 1;
            // 
            // lblRowCount
            // 
            lblRowCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRowCount.Location = new Point(564, 8);
            lblRowCount.Name = "lblRowCount";
            lblRowCount.Size = new Size(250, 30);
            lblRowCount.TabIndex = 0;
            lblRowCount.Text = "ROWS: 0";
            lblRowCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnReloadTables
            // 
            btnReloadTables.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReloadTables.Location = new Point(438, 7);
            btnReloadTables.Name = "btnReloadTables";
            btnReloadTables.Size = new Size(120, 32);
            btnReloadTables.TabIndex = 1;
            btnReloadTables.Text = "RELOAD";

            // ✅ FIX: hard-center text rendering
            btnReloadTables.AutoSize = false;
            btnReloadTables.TextAlign = ContentAlignment.MiddleCenter;
            btnReloadTables.ImageAlign = ContentAlignment.MiddleCenter;
            btnReloadTables.TextImageRelation = TextImageRelation.Overlay;
            btnReloadTables.Padding = new Padding(0);
            btnReloadTables.UseCompatibleTextRendering = true;

            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(312, 7);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 32);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "REFRESH";

            // ✅ FIX: hard-center text rendering
            btnRefresh.AutoSize = false;
            btnRefresh.TextAlign = ContentAlignment.MiddleCenter;
            btnRefresh.ImageAlign = ContentAlignment.MiddleCenter;
            btnRefresh.TextImageRelation = TextImageRelation.Overlay;
            btnRefresh.Padding = new Padding(0);
            btnRefresh.UseCompatibleTextRendering = true;

            // 
            // btnBanUser
            // 
            btnBanUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBanUser.Location = new Point(186, 7);
            btnBanUser.Name = "btnBanUser";
            btnBanUser.Size = new Size(120, 32);
            btnBanUser.TabIndex = 3;
            btnBanUser.Text = "BAN USER";
            btnBanUser.UseVisualStyleBackColor = false;

            // Attractive colors (Ban = red)
            btnBanUser.BackColor = Color.FromArgb(28, 10, 10);
            btnBanUser.ForeColor = Color.FromArgb(255, 90, 90);
            btnBanUser.FlatStyle = FlatStyle.Flat;
            btnBanUser.FlatAppearance.BorderSize = 1;
            btnBanUser.FlatAppearance.BorderColor = Color.FromArgb(255, 90, 90);
            btnBanUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 12, 12);
            btnBanUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 14, 14);

            // 
            // btnUnbanUser
            // 
            btnUnbanUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUnbanUser.Location = new Point(60, 7);
            btnUnbanUser.Name = "btnUnbanUser";
            btnUnbanUser.Size = new Size(120, 32);
            btnUnbanUser.TabIndex = 4;
            btnUnbanUser.Text = "UNBAN USER";
            btnUnbanUser.UseVisualStyleBackColor = false;

            // Attractive colors (Unban = cyan/teal)
            btnUnbanUser.BackColor = Color.FromArgb(8, 22, 22);
            btnUnbanUser.ForeColor = Color.FromArgb(37, 243, 232); // neon cyan
            btnUnbanUser.FlatStyle = FlatStyle.Flat;
            btnUnbanUser.FlatAppearance.BorderSize = 1;
            btnUnbanUser.FlatAppearance.BorderColor = Color.FromArgb(37, 243, 232);
            btnUnbanUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(10, 34, 34);
            btnUnbanUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(12, 46, 46);
            // 
            // lblActiveTable
            // 
            lblActiveTable.Location = new Point(6, 8);
            lblActiveTable.Name = "lblActiveTable";
            lblActiveTable.Size = new Size(520, 30);
            lblActiveTable.TabIndex = 5;
            lblActiveTable.Text = "SELECT A TABLE";
            lblActiveTable.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.Transparent;
            pnlLeft.Controls.Add(lstTables);
            pnlLeft.Controls.Add(txtSearch);
            pnlLeft.Controls.Add(lblTablesHeader);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(14, 14);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(14);
            pnlLeft.Size = new Size(320, 564);
            pnlLeft.TabIndex = 1;
            // 
            // lstTables
            // 
            lstTables.Dock = DockStyle.Fill;
            lstTables.IntegralHeight = false;
            lstTables.Location = new Point(14, 81);
            lstTables.Name = "lstTables";
            lstTables.Size = new Size(292, 469);
            lstTables.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Location = new Point(14, 54);
            txtSearch.Margin = new Padding(0);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(292, 27);
            txtSearch.TabIndex = 1;
            // 
            // lblTablesHeader
            // 
            lblTablesHeader.Dock = DockStyle.Top;
            lblTablesHeader.Location = new Point(14, 14);
            lblTablesHeader.Name = "lblTablesHeader";
            lblTablesHeader.Size = new Size(292, 40);
            lblTablesHeader.TabIndex = 2;
            lblTablesHeader.Text = "TABLES";
            lblTablesHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";

            // ✅ FIX: smaller header since subtitle is deleted
            pnlHeader.Size = new Size(1200, 80);

            pnlHeader.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.Location = new Point(1060, 14);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 34);
            btnBack.TabIndex = 0;
            btnBack.Text = "RETURN";
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(18, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(720, 48);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "ADMIN ACCESS";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.AutoSize = false;
            lblTitle.Location = new System.Drawing.Point(lblTitle.Left, 6);
            lblTitle.Height = 70;
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitle.UseCompatibleTextRendering = true;
            lblTitle.BringToFront();
            // 
            // AdminAccessForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlCard);
            DoubleBuffered = true;
            Name = "AdminAccessForm";
            Text = "Admin Access";
            pnlCard.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDb).EndInit();
            pnlTopBar.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTablesHeader;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ListBox lstTables;

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblActiveTable;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnReloadTables;
        private System.Windows.Forms.Label lblRowCount;

        private System.Windows.Forms.Button btnBanUser;
        private System.Windows.Forms.Button btnUnbanUser;

        private System.Windows.Forms.DataGridView gridDb;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblStatus;

        // ✅ DELETED:
        // private System.Windows.Forms.Label lblSubtitle;
    }
}
