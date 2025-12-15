using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using SpaceInvaders.Data;

namespace SpaceInvaders.Views.GAMES.Snake_Protocol_Form
{
    public partial class Form1 : Form
    {
        private List<Circle> Snake = new List<Circle>();
        private Circle food = new Circle();
        private Bitmap alienImage;

        private Bitmap foodImage;
        private Bitmap bossTargetImage;

        int maxWidth;
        int maxHeight;

        int score;
        int highScore;

        Random rand = new Random();

        bool goLeft, goRight, goDown, goUp;

        bool bossActive = false;
        int bossHP;
        int bossMaxHP = 5;
        Circle alienBoss = new Circle();

        int bossTeleportCooldownMs = 6000;
        DateTime lastBossTeleportTime;

        private int hudOffset = 0;
        private int hudPulse = 0;
        private bool pulseUp = true;

        private List<Bitmap> bossSprites = new List<Bitmap>();
        private int bossLevel = 0;

        private int baseBossHP = 5;
        private int baseTeleportCooldownMs = 6000;

        private int baseIntervalMs;
        private int currentIntervalMs;

        private Circle lastTailPosition = new Circle();
        private int currentBossSpriteIndex = -1;

        private int bossFightTimeoutMs = 6000;
        private DateTime lastBossHitTime;

        private int UserId;

        // =======================
        // ✅ HUD THEME
        // =======================
        private readonly Color hudBorderColor = Color.FromArgb(67, 222, 202);
        private readonly Color hudInnerDark = Color.FromArgb(8, 18, 30);
        private readonly Color hudOuterDark = Color.FromArgb(6, 12, 20);

        // =======================
        // ✅ BACKGROUND DESIGNS
        // =======================
        private readonly List<PointF> bgStars = new List<PointF>();
        private readonly List<float> bgStarSizes = new List<float>();
        private int bgStarCount = 140;

        public Form1(int userId)
        {
            InitializeComponent();

            pnlHud.BackColor = Color.Transparent;
            pnlHud.Parent = this;
            pnlHud.BringToFront();

            EnableDoubleBuffer(panel1);
            EnableDoubleBuffer(picCanvas);
            EnableDoubleBuffer(pnlBorderGlow);

            if (gameTimer != null) gameTimer.Stop();

            WireGameEvents();

            UserId = userId;

            ApplyFullscreen();
            SetupHudBackgroundPanel();
            SetupTitleLabels();

            SetupBorderGlowPanel();

            Shown += (s, e) =>
            {
                CenterHudContainer();

                this.ActiveControl = picCanvas;
                picCanvas.Focus();

                maxWidth = picCanvas.Width / Settings.Width - 1;
                maxHeight = picCanvas.Height / Settings.Height - 1;

                GenerateBackgroundStars();
                if (panel1 != null) panel1.Invalidate();

                SetupBorderGlowPanel();
            };

            Resize += (s, e) =>
            {
                CenterHudContainer();

                maxWidth = picCanvas.Width / Settings.Width - 1;
                maxHeight = picCanvas.Height / Settings.Height - 1;

                if (panel1 != null) panel1.Invalidate();
                SetupBorderGlowPanel();
            };

            if (txtHighScore != null)
            {
                txtHighScore.AutoSize = false;
                txtHighScore.Height = 80;
                txtHighScore.TextAlign = ContentAlignment.MiddleCenter;
                txtHighScore.BringToFront();
            }

            SetupLeaderboardGridView();
            LoadDummyLeaderboardData();

            new Settings();

            baseIntervalMs = gameTimer.Interval > 0 ? gameTimer.Interval : 100;
            baseIntervalMs = Math.Max(90, baseIntervalMs);
            currentIntervalMs = baseIntervalMs;
            gameTimer.Interval = currentIntervalMs;

            LoadBossSprites();

            alienImage = bossSprites.Count > 0 ? bossSprites[0] : null;
            currentBossSpriteIndex = bossSprites.Count > 0 ? 0 : -1;

            try
            {
                var obj = Properties.Resources.ResourceManager.GetObject("default_alien_move");
                foodImage = obj as Bitmap;
            }
            catch { foodImage = null; }

            try
            {
                var obj2 = Properties.Resources.ResourceManager.GetObject("default_alien_move");
                bossTargetImage = obj2 as Bitmap;
            }
            catch { bossTargetImage = null; }

            if (pictureBox2 != null)
            {
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox2.Image = alienImage;
            }

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            if (picCanvas != null)
                picCanvas.TabStop = true;

            if (picCanvas != null)
            {
                picCanvas.Paint -= UpdatePictureBoxGraphics;
                picCanvas.Paint += UpdatePictureBoxGraphics;
            }

            this.ActiveControl = picCanvas;
            picCanvas.Focus();

            GenerateBackgroundStars();
        }

        private void SetupBorderGlowPanel()
        {
            if (pnlBorderGlow == null || picCanvas == null) return;

            int glowPad = 10;

            pnlBorderGlow.BackColor = Color.Transparent;

            pnlBorderGlow.Location = new Point(
                picCanvas.Left - glowPad,
                picCanvas.Top - glowPad
            );

            pnlBorderGlow.Size = new Size(
                picCanvas.Width + glowPad * 2,
                picCanvas.Height + glowPad * 2
            );

            pnlBorderGlow.SendToBack();
            picCanvas.BringToFront();

            pnlBorderGlow.Paint -= BorderGlow;
            pnlBorderGlow.Paint += BorderGlow;

            pnlBorderGlow.Invalidate();
        }

        private void WireGameEvents()
        {
            if (gameTimer != null)
            {
                gameTimer.Tick -= GameTimerEvent;
                gameTimer.Tick += GameTimerEvent;
            }

            this.KeyDown -= KeyIsDown;
            this.KeyDown += KeyIsDown;

            this.KeyUp -= KeyIsUp;
            this.KeyUp += KeyIsUp;

            if (startButton != null)
            {
                startButton.Click -= StartGame;
                startButton.Click += StartGame;
            }

            if (btnBack != null)
            {
                btnBack.Click -= btnBack_Click;
                btnBack.Click += btnBack_Click;
            }

            if (picCanvas != null)
            {
                picCanvas.Click -= picCanvas_Click;
                picCanvas.Click += picCanvas_Click;
            }
        }

        private void ApplyFullscreen()
        {
            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            var screen = Screen.FromControl(this);
            this.Bounds = screen.Bounds;
        }

        private void CenterHudContainer()
        {
            if (pnlHud == null) return;

            int x = (ClientSize.Width - pnlHud.Width) / 2;
            int y = (ClientSize.Height - pnlHud.Height) / 2;

            pnlHud.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        private void SetupHudBackgroundPanel()
        {
            if (panel1 == null) return;

            panel1.Dock = DockStyle.Fill;
            panel1.BackColor = hudOuterDark;

            panel1.Paint -= Panel1_PaintHud;
            panel1.Paint += Panel1_PaintHud;

            panel1.Resize -= Panel1_ResizeHud;
            panel1.Resize += Panel1_ResizeHud;

            RoundPanel(panel1, 22);

            GenerateBackgroundStars();
            panel1.Invalidate();
            panel1.SendToBack();
        }

        private void Panel1_ResizeHud(object sender, EventArgs e)
        {
            if (panel1 == null) return;
            RoundPanel(panel1, 22);

            GenerateBackgroundStars();
            panel1.Invalidate();
        }

        private void GenerateBackgroundStars()
        {
            bgStars.Clear();
            bgStarSizes.Clear();

            Random r = new Random(12345);

            for (int i = 0; i < bgStarCount; i++)
            {
                float nx = (float)r.NextDouble();
                float ny = (float)r.NextDouble();

                if (Math.Abs(nx - 0.5f) < 0.08f && Math.Abs(ny - 0.5f) < 0.08f)
                {
                    nx = Math.Min(1f, nx + 0.12f);
                    ny = Math.Min(1f, ny + 0.12f);
                }

                bgStars.Add(new PointF(nx, ny));

                float s = 1.0f + (float)r.NextDouble() * 2.2f;
                bgStarSizes.Add(s);
            }
        }

        private void Panel1_PaintHud(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = 28;
            Rectangle rect = new Rectangle(pad, pad, p.Width - pad * 2, p.Height - pad * 2);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (GraphicsPath path = GetRoundRectPath(rect, 22))
            {
                using (LinearGradientBrush br = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(10, 25, 38),
                    Color.FromArgb(5, 10, 18),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillPath(br, path);
                }

                Region oldClip = e.Graphics.Clip;
                e.Graphics.SetClip(path);

                if (bgStars.Count == 0) GenerateBackgroundStars();

                int tw = 18 + (hudPulse / 6);
                if (tw > 40) tw = 40;

                using (Brush starBrush = new SolidBrush(Color.FromArgb(tw, hudBorderColor)))
                using (Brush dimStarBrush = new SolidBrush(Color.FromArgb(10, 220, 255, 255)))
                {
                    for (int i = 0; i < bgStars.Count; i++)
                    {
                        float x = rect.Left + bgStars[i].X * rect.Width;
                        float y = rect.Top + bgStars[i].Y * rect.Height;

                        float driftX = (hudOffset % 40) * 0.12f;
                        float driftY = (hudOffset % 40) * 0.06f;

                        float size = bgStarSizes[i];
                        Brush b = (i % 4 == 0) ? starBrush : dimStarBrush;

                        e.Graphics.FillEllipse(b, x + driftX, y + driftY, size, size);
                    }
                }

                using (Pen scanPen = new Pen(Color.FromArgb(18, 0, 255, 220), 1))
                {
                    int step = 6;
                    int yStart = rect.Top + (hudOffset % step);
                    for (int y = yStart; y < rect.Bottom; y += step)
                        e.Graphics.DrawLine(scanPen, rect.Left, y, rect.Right, y);
                }

                int sweepW = Math.Max(60, rect.Width / 6);
                int sweepX = rect.Left + (hudOffset * 8 % (rect.Width + sweepW)) - sweepW;

                Rectangle sweepRect = new Rectangle(sweepX, rect.Top, sweepW, rect.Height);
                using (LinearGradientBrush sweep = new LinearGradientBrush(
                    sweepRect,
                    Color.FromArgb(0, 0, 255, 220),
                    Color.FromArgb(0, 0, 255, 220),
                    LinearGradientMode.Horizontal))
                {
                    ColorBlend cb = new ColorBlend();
                    cb.Positions = new float[] { 0f, 0.5f, 1f };
                    cb.Colors = new Color[]
                    {
                        Color.FromArgb(0, 0, 255, 220),
                        Color.FromArgb(28, 0, 255, 220),
                        Color.FromArgb(0, 0, 255, 220),
                    };
                    sweep.InterpolationColors = cb;
                    e.Graphics.FillRectangle(sweep, sweepRect);
                }

                using (Pen cornerPen = new Pen(Color.FromArgb(90, hudBorderColor), 2))
                {
                    int c = 18;

                    e.Graphics.DrawLine(cornerPen, rect.Left + 10, rect.Top + 10, rect.Left + 10 + c, rect.Top + 10);
                    e.Graphics.DrawLine(cornerPen, rect.Left + 10, rect.Top + 10, rect.Left + 10, rect.Top + 10 + c);

                    e.Graphics.DrawLine(cornerPen, rect.Right - 10, rect.Top + 10, rect.Right - 10 - c, rect.Top + 10);
                    e.Graphics.DrawLine(cornerPen, rect.Right - 10, rect.Top + 10, rect.Right - 10, rect.Top + 10 + c);

                    e.Graphics.DrawLine(cornerPen, rect.Left + 10, rect.Bottom - 10, rect.Left + 10 + c, rect.Bottom - 10);
                    e.Graphics.DrawLine(cornerPen, rect.Left + 10, rect.Bottom - 10, rect.Left + 10, rect.Bottom - 10 - c);

                    e.Graphics.DrawLine(cornerPen, rect.Right - 10, rect.Bottom - 10, rect.Right - 10 - c, rect.Bottom - 10);
                    e.Graphics.DrawLine(cornerPen, rect.Right - 10, rect.Bottom - 10, rect.Right - 10, rect.Bottom - 10 - c);
                }

                e.Graphics.Clip = oldClip;

                using (PathGradientBrush vignette = new PathGradientBrush(path))
                {
                    vignette.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    vignette.SurroundColors = new[] { Color.FromArgb(180, 0, 0, 0) };
                    e.Graphics.FillPath(vignette, path);
                }

                using (Pen glow = new Pen(Color.FromArgb(120, hudBorderColor), 8))
                {
                    glow.Alignment = PenAlignment.Center;
                    e.Graphics.DrawPath(glow, path);
                }
                using (Pen border = new Pen(hudBorderColor, 3))
                {
                    border.Alignment = PenAlignment.Center;
                    e.Graphics.DrawPath(border, path);
                }
            }
        }

        private void SetupTitleLabels()
        {
            if (lblTitle != null)
            {
                lblTitle.Text = "SNAKE PROTOCOL";
                lblTitle.ForeColor = hudBorderColor;
                lblTitle.BackColor = Color.Transparent;
                lblTitle.Font = new Font("Segoe UI Black", 28F, FontStyle.Bold);
            }

            if (lblLeaderboards != null)
            {
                lblLeaderboards.Text = "LEADERBOARDS";
                lblLeaderboards.ForeColor = hudBorderColor;
                lblLeaderboards.BackColor = Color.Transparent;
                lblLeaderboards.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            }
        }

        private void RoundPanel(Panel p, int radius)
        {
            if (p.Width <= 0 || p.Height <= 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = radius * 2;

                path.StartFigure();
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(p.Width - d, 0, d, d, 270, 90);
                path.AddArc(p.Width - d, p.Height - d, d, d, 0, 90);
                path.AddArc(0, p.Height - d, d, d, 90, 90);
                path.CloseFigure();

                p.Region = new Region(path);
            }
        }

        private GraphicsPath GetRoundRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        private void UpdateScoreUI()
        {
            if (lblScore != null) lblScore.Text = "Score: " + score;
            if (txtScore != null) txtScore.Text = "Score: " + score;
        }

        // =======================
        // ✅ LEADERBOARDS UI
        // =======================
        private void SetupLeaderboardGridView()
        {
            if (dataGridView1 == null) return;

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Player", "Player");
            dataGridView1.Columns.Add("TotalWins", "Snake Score"); // ✅ header text updated

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dataGridView1.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
            dataGridView1.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;

            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.RowTemplate.Height = 30;

            dataGridView1.BackgroundColor = Color.FromArgb(10, 25, 38);
            dataGridView1.GridColor = hudBorderColor;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(10, 25, 38),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = hudBorderColor,
                WrapMode = DataGridViewTriState.False
            };

            dataGridView1.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(8, 18, 30),
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(140, 220, 220),
                SelectionBackColor = Color.FromArgb(8, 18, 30),
                SelectionForeColor = Color.FromArgb(140, 220, 220),
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(6, 0, 6, 0)
            };

            dataGridView1.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(10, 22, 34),
                ForeColor = Color.FromArgb(140, 220, 220),
                SelectionBackColor = Color.FromArgb(10, 22, 34),
                SelectionForeColor = Color.FromArgb(140, 220, 220),
                Padding = new Padding(6, 0, 6, 0)
            };

            if (dataGridView1.Columns["Player"] != null)
                dataGridView1.Columns["Player"].FillWeight = 62;

            if (dataGridView1.Columns["TotalWins"] != null)
            {
                dataGridView1.Columns["TotalWins"].FillWeight = 38;
                dataGridView1.Columns["TotalWins"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridView1.SelectionChanged += (s, e) => dataGridView1.ClearSelection();
            dataGridView1.Paint += LeaderboardsGrid_PaintBorder;
        }

        private void LeaderboardsGrid_PaintBorder(object sender, PaintEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            using (Pen pen = new Pen(hudBorderColor, 2))
            {
                Rectangle rect = new Rectangle(0, 0, dgv.ClientSize.Width - 1, dgv.ClientSize.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // ✅ now loads REAL leaderboard from DB (no LIMIT)
        private void LoadDummyLeaderboardData()
        {
            if (dataGridView1 == null) return;

            try
            {
                dataGridView1.Rows.Clear();

                string q = @"
SELECT UserName, snake_score
FROM user_statistics
ORDER BY snake_score DESC;
";

                var dt = DbHelper.ExecuteQuery(q);

                foreach (System.Data.DataRow r in dt.Rows)
                {
                    string name = r["UserName"]?.ToString();
                    string s = r["snake_score"]?.ToString();
                    dataGridView1.Rows.Add(name, s);
                }

                dataGridView1.ClearSelection();
            }
            catch
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Rows.Add("DB ERROR", 0);
            }
        }

        private void LoadBossSprites()
        {
            ResourceManager rm = Properties.Resources.ResourceManager;

            string[] spriteNames =
            {
                "alien_01","alien_02","alien_03","alien_04","alien_05","alien_06"
            };

            bossSprites.Clear();

            foreach (var name in spriteNames)
            {
                try
                {
                    var obj = rm.GetObject(name);
                    if (obj is Bitmap bmp)
                        bossSprites.Add(bmp);
                }
                catch { }
            }

            if (bossSprites.Count == 0)
            {
                try
                {
                    var fallback = rm.GetObject("Alien");
                    if (fallback is Bitmap bmp)
                        bossSprites.Add(bmp);
                }
                catch { }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left && Settings.directions != "right") { Settings.directions = "left"; return true; }
            if (keyData == Keys.Right && Settings.directions != "left") { Settings.directions = "right"; return true; }
            if (keyData == Keys.Up && Settings.directions != "down") { Settings.directions = "up"; return true; }
            if (keyData == Keys.Down && Settings.directions != "up") { Settings.directions = "down"; return true; }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && Settings.directions != "right") goLeft = true;
            if (e.KeyCode == Keys.Right && Settings.directions != "left") goRight = true;
            if (e.KeyCode == Keys.Up && Settings.directions != "down") goUp = true;
            if (e.KeyCode == Keys.Down && Settings.directions != "up") goDown = true;
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) goLeft = false;
            if (e.KeyCode == Keys.Right) goRight = false;
            if (e.KeyCode == Keys.Up) goUp = false;
            if (e.KeyCode == Keys.Down) goDown = false;
        }

        private void StartGame(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            if (Snake == null || Snake.Count == 0)
                return;

            if (goLeft) Settings.directions = "left";
            if (goRight) Settings.directions = "right";
            if (goDown) Settings.directions = "down";
            if (goUp) Settings.directions = "up";

            lastTailPosition.X = Snake[Snake.Count - 1].X;
            lastTailPosition.Y = Snake[Snake.Count - 1].Y;

            for (int i = Snake.Count - 1; i > 0; i--)
            {
                Snake[i].X = Snake[i - 1].X;
                Snake[i].Y = Snake[i - 1].Y;
            }

            switch (Settings.directions)
            {
                case "left": Snake[0].X--; break;
                case "right": Snake[0].X++; break;
                case "down": Snake[0].Y++; break;
                case "up": Snake[0].Y--; break;
            }

            if (Snake[0].X < 0) Snake[0].X = maxWidth;
            if (Snake[0].X > maxWidth) Snake[0].X = 0;
            if (Snake[0].Y < 0) Snake[0].Y = maxHeight;
            if (Snake[0].Y > maxHeight) Snake[0].Y = 0;

            if (!bossActive && Snake[0].X == food.X && Snake[0].Y == food.Y) EatFood();
            if (bossActive && Snake[0].X == alienBoss.X && Snake[0].Y == alienBoss.Y) HitBoss();

            for (int j = 1; j < Snake.Count; j++)
            {
                if (Snake[0].X == Snake[j].X && Snake[0].Y == Snake[j].Y)
                {
                    GameOver();
                    return;
                }
            }

            if (bossActive)
            {
                double sinceHitMs = (DateTime.Now - lastBossHitTime).TotalMilliseconds;
                if (sinceHitMs >= bossFightTimeoutMs) { GameOver(); return; }

                double elapsedMs = (DateTime.Now - lastBossTeleportTime).TotalMilliseconds;
                if (elapsedMs >= bossTeleportCooldownMs)
                {
                    TeleportBoss();
                    lastBossTeleportTime = DateTime.Now;
                }
            }

            AnimateHud();

            if (pnlBorderGlow != null) pnlBorderGlow.Invalidate();
            picCanvas.Invalidate();
        }

        private void AnimateHud()
        {
            hudOffset = (hudOffset + 1) % 40;

            if (pulseUp) hudPulse += 2; else hudPulse -= 2;
            if (hudPulse >= 60) pulseUp = false;
            if (hudPulse <= 0) pulseUp = true;
        }

        private void BorderGlow(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color startBorderCyan = Color.FromArgb(0, 255, 220);
            int boost = hudPulse;

            int r = Math.Min(255, (int)startBorderCyan.R + boost / 6);
            int g = Math.Min(255, (int)startBorderCyan.G);
            int b = Math.Min(255, (int)startBorderCyan.B + boost / 3);

            Color innerLine = Color.FromArgb(255, r, g, b);
            Color outerGlow = Color.FromArgb(140, r, g, b);

            int outerWidth = 6;
            int innerWidth = 2;

            Rectangle rect = new Rectangle(1, 1, p.ClientSize.Width - 2, p.ClientSize.Height - 2);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (Pen glowPen = new Pen(outerGlow, outerWidth))
            {
                glowPen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawRectangle(glowPen, rect);
            }

            using (Pen borderPen = new Pen(innerLine, innerWidth))
            {
                borderPen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawRectangle(borderPen, rect);
            }
        }

        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            canvas.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Color startBorderCyan = Color.FromArgb(0, 255, 220);
            int boost = hudPulse;

            int r = Math.Min(255, (int)startBorderCyan.R + boost / 6);
            int g = Math.Min(255, (int)startBorderCyan.G);
            int b = Math.Min(255, (int)startBorderCyan.B + boost / 3);

            Color gridColor = Color.FromArgb(55 + boost / 2, r, g, b);

            Rectangle gridRect = new Rectangle(2, 2, picCanvas.ClientSize.Width - 4, picCanvas.ClientSize.Height - 4);
            if (gridRect.Width > 0 && gridRect.Height > 0)
            {
                int cells = 20;
                float stepX = gridRect.Width / (float)cells;
                float stepY = gridRect.Height / (float)cells;

                float offX = (hudOffset % (int)Math.Max(1, stepX));
                float offY = (hudOffset % (int)Math.Max(1, stepY));

                using (Pen gridPen = new Pen(gridColor, 1))
                {
                    for (int i = 0; i <= cells; i++)
                    {
                        float x = gridRect.Left + i * stepX + offX;
                        while (x > gridRect.Right) x -= stepX;
                        canvas.DrawLine(gridPen, x, gridRect.Top, x, gridRect.Bottom);
                    }

                    for (int i = 0; i <= cells; i++)
                    {
                        float y = gridRect.Top + i * stepY + offY;
                        while (y > gridRect.Bottom) y -= stepY;
                        canvas.DrawLine(gridPen, gridRect.Left, y, gridRect.Right, y);
                    }
                }
            }

            for (int i = 0; i < Snake.Count; i++)
            {
                Brush snakeColour = (i == 0) ? Brushes.Black : Brushes.DarkGreen;

                canvas.FillEllipse(snakeColour,
                    Snake[i].X * Settings.Width,
                    Snake[i].Y * Settings.Height,
                    Settings.Width,
                    Settings.Height);
            }

            if (!bossActive)
            {
                if (score < 5)
                {
                    int dotSize = Settings.Width;
                    int dotPadding = 2;

                    Color neonBlue = Color.FromArgb(0, 255, 220);
                    using (Brush neonBrush = new SolidBrush(neonBlue))
                    {
                        canvas.FillEllipse(neonBrush,
                            food.X * Settings.Width + dotPadding,
                            food.Y * Settings.Height + dotPadding,
                            dotSize - (dotPadding * 2),
                            dotSize - (dotPadding * 2));
                    }
                }
                else
                {
                    if (foodImage != null)
                    {
                        int foodSize = (int)(Settings.Width * 1.6f);
                        int offset = (foodSize - Settings.Width) / 2;

                        canvas.DrawImage(foodImage,
                            food.X * Settings.Width - offset,
                            food.Y * Settings.Height - offset,
                            foodSize,
                            foodSize);
                    }
                    else
                    {
                        int dotSize = Settings.Width;
                        int dotPadding = 2;

                        Color neonBlue = Color.FromArgb(0, 255, 220);
                        using (Brush neonBrush = new SolidBrush(neonBlue))
                        {
                            canvas.FillEllipse(neonBrush,
                                food.X * Settings.Width + dotPadding,
                                food.Y * Settings.Height + dotPadding,
                                dotSize - (dotPadding * 2),
                                dotSize - (dotPadding * 2));
                        }
                    }
                }
            }
            else
            {
                if (bossTargetImage != null)
                {
                    int bossSize = (int)(Settings.Width * 2.2f);
                    int offset = (bossSize - Settings.Width) / 2;

                    canvas.DrawImage(bossTargetImage,
                        alienBoss.X * Settings.Width - offset,
                        alienBoss.Y * Settings.Height - offset,
                        bossSize,
                        bossSize);
                }
                else
                {
                    canvas.FillEllipse(Brushes.Purple,
                        alienBoss.X * Settings.Width,
                        alienBoss.Y * Settings.Height,
                        Settings.Width,
                        Settings.Height);
                }
            }
        }

        private void RestartGame()
        {
            maxWidth = picCanvas.Width / Settings.Width - 1;
            maxHeight = picCanvas.Height / Settings.Height - 1;

            Snake.Clear();

            startButton.Enabled = false;
            snapButton.Enabled = false;

            score = 0;
            UpdateScoreUI();

            bossActive = false;

            Settings.directions = "down";
            goLeft = goRight = goUp = goDown = false;

            txtHighScore.Text = "High Score: " + highScore;
            txtHighScore.ForeColor = Color.Black;
            txtHighScore.TextAlign = ContentAlignment.MiddleLeft;

            Circle head = new Circle { X = 10, Y = 5 };
            Snake.Add(head);

            for (int i = 0; i < 10; i++)
                Snake.Add(new Circle());

            SpawnFood();

            bossLevel = 0;

            currentIntervalMs = baseIntervalMs;
            gameTimer.Interval = currentIntervalMs;

            if (bossSprites.Count > 0)
            {
                alienImage = bossSprites[0];
                currentBossSpriteIndex = 0;
            }
            if (pictureBox2 != null) pictureBox2.Image = alienImage;

            lastBossHitTime = DateTime.Now;

            this.ActiveControl = picCanvas;
            picCanvas.Focus();

            gameTimer.Start();
        }

        private void SpawnFood()
        {
            Circle newFood;
            do
            {
                newFood = new Circle
                {
                    X = rand.Next(2, maxWidth + 1),
                    Y = rand.Next(2, maxHeight + 1)
                };
            }
            while (Snake.Any(s => s.X == newFood.X && s.Y == newFood.Y));

            food = newFood;
        }

        private void EatFood()
        {
            score++;
            UpdateScoreUI();

            Snake.Add(new Circle
            {
                X = lastTailPosition.X,
                Y = lastTailPosition.Y
            });

            if (!bossActive && score >= 5 && (score - 5) % 5 == 0)
                SpawnNextBoss();
            else
                SpawnFood();
        }

        private void SpawnNextBoss()
        {
            bossActive = true;
            bossLevel++;

            if (bossSprites.Count > 0)
            {
                currentBossSpriteIndex = rand.Next(bossSprites.Count);
                alienImage = bossSprites[currentBossSpriteIndex];
                if (pictureBox2 != null) pictureBox2.Image = alienImage;
            }

            bossMaxHP = baseBossHP + bossLevel * 2;
            bossHP = bossMaxHP;

            bossTeleportCooldownMs = Math.Max(2500, baseTeleportCooldownMs - bossLevel * 500);

            currentIntervalMs = Math.Max(90, baseIntervalMs - bossLevel * 5);
            gameTimer.Interval = currentIntervalMs;

            do
            {
                alienBoss.X = rand.Next(2, maxWidth + 1);
                alienBoss.Y = rand.Next(2, maxHeight + 1);
            }
            while (Snake.Any(s => s.X == alienBoss.X && s.Y == alienBoss.Y));

            lastBossTeleportTime = DateTime.Now;
            lastBossHitTime = DateTime.Now;

            txtHighScore.Text = $"BOSS LEVEL {bossLevel} 👽\nAlien HP: {bossHP}";
            txtHighScore.ForeColor = Color.Aqua;
            txtHighScore.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void HitBoss()
        {
            score++;
            UpdateScoreUI();

            bossHP--;
            lastBossHitTime = DateTime.Now;

            if (bossSprites.Count > 1)
            {
                currentBossSpriteIndex = (currentBossSpriteIndex + 1) % bossSprites.Count;
                alienImage = bossSprites[currentBossSpriteIndex];

                if (pictureBox2 != null)
                    pictureBox2.Image = alienImage;
            }

            txtHighScore.Text = $"BOSS LEVEL {bossLevel} 👽\nAlien HP: {bossHP}";

            TeleportBoss();
            lastBossTeleportTime = DateTime.Now;

            if (bossHP <= 0)
                BossDefeated();
        }

        private void BossDefeated()
        {
            txtHighScore.Text = $"BOSS DOWN ✅\nPreparing next boss...";
            txtHighScore.ForeColor = Color.LawnGreen;
            txtHighScore.TextAlign = ContentAlignment.MiddleCenter;

            SpawnNextBoss();
        }

        private void TeleportBoss()
        {
            Circle newPos;
            do
            {
                newPos = new Circle
                {
                    X = rand.Next(2, maxWidth + 1),
                    Y = rand.Next(2, maxHeight + 1)
                };
            }
            while (
                Snake.Any(s => s.X == newPos.X && s.Y == newPos.Y) ||
                (Math.Abs(newPos.X - Snake[0].X) + Math.Abs(newPos.Y - Snake[0].Y) < 3)
            );

            alienBoss.X = newPos.X;
            alienBoss.Y = newPos.Y;
        }

        private void GameOver()
        {
            gameTimer.Stop();

            bossActive = false;

            startButton.Enabled = true;
            snapButton.Enabled = true;

            txtHighScore.Text = "GAME OVER";
            txtHighScore.ForeColor = Color.DarkRed;
            txtHighScore.TextAlign = ContentAlignment.MiddleCenter;

            UpdateHighScore(true);

            // ✅ SAVE SCORE TO DB (after game ends)
            try
            {
                int earnedXp = score * 10; // ✅ 10 EXP per orb/score

                string q = @"
UPDATE user_statistics
SET snake_score = GREATEST(snake_score, @score),
    total_xp = total_xp + @xp
WHERE id = @user;
";
                DbHelper.ExecuteNonQuery(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@score", score);
                    cmd.Parameters.AddWithValue("@xp", earnedXp);
                    cmd.Parameters.AddWithValue("@user", UserId);
                });
            }
            catch
            {
                // optional: ignore DB errors so game doesn't crash
            }

            // ✅ refresh leaderboard
            LoadDummyLeaderboardData();
        }


        private void UpdateHighScore(bool showAsAppend)
        {
            if (score > highScore)
                highScore = score;

            if (showAsAppend)
                txtHighScore.Text += "\nHigh Score: " + highScore;
            else
            {
                txtHighScore.Text = "High Score: " + highScore;
                txtHighScore.ForeColor = Color.Maroon;
                txtHighScore.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (gameTimer != null) gameTimer.Stop();
            Close();
           

        }

        private void picCanvas_Click(object sender, EventArgs e)
        {
            this.ActiveControl = picCanvas;
            picCanvas.Focus();
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void TakeSnapShot(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblScore_Click(object sender, EventArgs e) { }

        private void EnableDoubleBuffer(Control c)
        {
            if (c == null) return;
            try
            {
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(c, true, null);
            }
            catch { }
        }

        private void pnlHud_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = pnlHud.ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;

            using (LinearGradientBrush bg = new LinearGradientBrush(
                r,
                Color.FromArgb(18, 0, 255, 220),
                Color.FromArgb(6, 0, 0, 0),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, r);
            }

            int pad = 22;
            int len = 28;

            using (Pen p = new Pen(Color.FromArgb(120, 67, 222, 202), 2))
            {
                g.DrawLine(p, pad, pad, pad + len, pad);
                g.DrawLine(p, pad, pad, pad, pad + len);

                g.DrawLine(p, r.Width - pad, pad, r.Width - pad - len, pad);
                g.DrawLine(p, r.Width - pad, pad, r.Width - pad, pad + len);

                g.DrawLine(p, pad, r.Height - pad, pad + len, r.Height - pad);
                g.DrawLine(p, pad, r.Height - pad, pad, r.Height - pad - len);

                g.DrawLine(p, r.Width - pad, r.Height - pad, r.Width - pad - len, r.Height - pad);
                g.DrawLine(p, r.Width - pad, r.Height - pad, r.Width - pad, r.Height - pad - len);
            }

            using (Pen scan = new Pen(Color.FromArgb(10, 0, 255, 220), 1))
            {
                int step = 7;
                for (int y = 0; y < r.Height; y += step)
                    g.DrawLine(scan, 0, y, r.Width, y);
            }

            using (Brush b = new SolidBrush(Color.FromArgb(90, 67, 222, 202)))
            {
                int x0 = 60, y0 = 120, s = 3, gap = 10;
                for (int i = 0; i < 10; i++)
                    g.FillEllipse(b, x0 + i * gap, y0, s, s);
            }
        }
    }
}
