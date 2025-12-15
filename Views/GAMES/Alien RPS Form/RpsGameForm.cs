using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SpaceInvaders.Views.Alien_RPS_Form.GameLogic;
using SpaceInvaders.Views.Alien_RPS_Form.Leaderboards_Form;
using SpaceInvaders.Data; // ✅ ADDED for DbHelper

namespace SpaceInvaders.Views.Alien_RPS_Form
{
    public partial class RpsGameForm : Form
    {
        private static class Hud
        {
            public static readonly Color Panel = Color.FromArgb(10, 18, 32);
            public static readonly Color NeonDim = Color.FromArgb(0, 160, 150);
            public static readonly Color Text = Color.FromArgb(210, 255, 250);
        }
        // ✅ ADDED: username for DB updates
        private int userId;

        private Size _designClientSize;
        private bool _scaleCaptured = false;
        private readonly Dictionary<Control, Rectangle> _origBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, float> _origFontSize = new Dictionary<Control, float>();

        // ================== CENTERING (UPDATED) ==================
        private bool _hudCenterCaptured = false;
        private readonly List<Control> _hudControls = new List<Control>();
        private readonly Dictionary<Control, Point> _hudOrigLoc = new Dictionary<Control, Point>();
        private Rectangle _hudOrigBounds;
        private ToolTip powerupTip;

        private const int TipPadX = 12;
        private const int TipPadY = 10;

        private void PowerupTip_Popup(object sender, PopupEventArgs e)
        {
            string text = powerupTip.GetToolTip(e.AssociatedControl) ?? "";
            if (string.IsNullOrWhiteSpace(text)) text = " ";

            using (Font f = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            {
                Size textSize = TextRenderer.MeasureText(text, f, new Size(340, 0), TextFormatFlags.WordBreak);
                e.ToolTipSize = new Size(textSize.Width + TipPadX * 2, textSize.Height + TipPadY * 2);
            }
        }

        private void PowerupTip_Draw(object sender, DrawToolTipEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Rectangle r = e.Bounds;
            using (SolidBrush bg = new SolidBrush(Hud.Panel))
                e.Graphics.FillRectangle(bg, r);

            using (Pen border = new Pen(Hud.NeonDim, 2))
                e.Graphics.DrawRectangle(border, r.X + 1, r.Y + 1, r.Width - 3, r.Height - 3);

            Rectangle textRect = new Rectangle(r.X + TipPadX, r.Y + TipPadY, r.Width - TipPadX * 2, r.Height - TipPadY * 2);
            TextRenderer.DrawText(
                e.Graphics,
                e.ToolTipText,
                new Font("Segoe UI", 9.5F, FontStyle.Regular),
                textRect,
                Hud.Text,
                TextFormatFlags.WordBreak
            );
        }

        private void SetPowerupTip(Control c, string text)
        {
            if (powerupTip == null || c == null) return;
            powerupTip.SetToolTip(c, text ?? "");
        }
        private void CaptureHudOriginalLayout()
        {
            if (_hudCenterCaptured) return;
            _hudCenterCaptured = true;

            _hudControls.Clear();
            _hudOrigLoc.Clear();

            void AddControl(Control c)
            {
                if (c == null) return;
                if (_hudOrigLoc.ContainsKey(c)) return;
                _hudControls.Add(c);
                _hudOrigLoc[c] = c.Location;
            }

            // Main HUD panels
            AddControl(pnlLeft);
            AddControl(pnlCenter);
            AddControl(pnlRight);

            // Powerup panels (potion panel is pnlThreat - keep it that way)
            AddControl(pnlThreat);
            AddControl(pnlShieldGlow);
            AddControl(pnlGambleGlow);

            // Include controls near the powerup strip (labels, etc.)
            if (pbPotionPowerup != null && pbShield1 != null && pbGamble != null)
            {
                Rectangle strip = Rectangle.Union(pbPotionPowerup.Bounds, Rectangle.Union(pbShield1.Bounds, pbGamble.Bounds));

                if (pnlThreat != null) strip = Rectangle.Union(strip, pnlThreat.Bounds);
                if (pnlShieldGlow != null) strip = Rectangle.Union(strip, pnlShieldGlow.Bounds);
                if (pnlGambleGlow != null) strip = Rectangle.Union(strip, pnlGambleGlow.Bounds);

                strip.Inflate(120, 120);

                Control parent = pbPotionPowerup.Parent;
                if (parent != null)
                {
                    foreach (Control c in parent.Controls)
                    {
                        if (c == null) continue;
                        if (strip.IntersectsWith(c.Bounds))
                            AddControl(c);
                    }
                }
            }

            int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;

            foreach (var c in _hudControls)
            {
                if (c == null) continue;
                left = Math.Min(left, c.Left);
                top = Math.Min(top, c.Top);
                right = Math.Max(right, c.Right);
                bottom = Math.Max(bottom, c.Bottom);
            }

            _hudOrigBounds = Rectangle.FromLTRB(left, top, right, bottom);
        }

        private void CenterHudAll()
        {
            if (!_hudCenterCaptured) return;

            int groupW = _hudOrigBounds.Width;
            int groupH = _hudOrigBounds.Height;

            int targetLeft = (ClientSize.Width - groupW) / 2;
            int targetTop = (ClientSize.Height - groupH) / 2;

            int dx = targetLeft - _hudOrigBounds.Left;
            int dy = targetTop - _hudOrigBounds.Top;

            foreach (var c in _hudControls)
            {
                if (c == null) continue;
                if (_hudOrigLoc.TryGetValue(c, out Point p))
                    c.Location = new Point(p.X + dx, p.Y + dy);
            }
        }

        // ✅ NEW: re-capture the "original" positions AFTER centering
        private void CaptureInteractiveOriginalsFromCurrent()
        {
            // RPS baselines
            if (pbRock != null) { pbRockOriginalSize = pbRock.Size; pbRockOriginalLocation = pbRock.Location; }
            if (pbPaper != null) { pbPaperOriginalSize = pbPaper.Size; pbPaperOriginalLocation = pbPaper.Location; }
            if (pbScissors != null) { pbScissorsOriginalSize = pbScissors.Size; pbScissorsOriginalLocation = pbScissors.Location; }

            // Powerup baselines
            if (pbPotionPowerup != null) { pbPotionOriginalSize = pbPotionPowerup.Size; pbPotionOriginalLocation = pbPotionPowerup.Location; }
            if (pbShield1 != null) { pbShieldOriginalSize = pbShield1.Size; pbShieldOriginalLocation = pbShield1.Location; }
            if (pbGamble != null) { pbGambleOriginalSize = pbGamble.Size; pbGambleOriginalLocation = pbGamble.Location; }
        }

        // ================== HUD THEME ==================
        private readonly Color hudBorderColor = Color.FromArgb(67, 222, 202);
        private readonly Color hudHoverTint = Color.FromArgb(14, 30, 46);
        private readonly Color hudPressTint = Color.FromArgb(18, 40, 58);

        private readonly Color hudButtonBack = Color.FromArgb(10, 25, 38);
        private readonly Color hudButtonFore = Color.FromArgb(67, 222, 202);
        private readonly Color hudButtonDisabledBack = Color.FromArgb(6, 12, 20);
        private readonly Color hudButtonDisabledFore = Color.FromArgb(90, 150, 150);
        private readonly Color hudButtonDisabledBorder = Color.FromArgb(35, 130, 125);

        // ================== DEFAULT MOVE IMAGES ==================
        private readonly Image defaultPlayerMoveImg = Properties.Resources.default_player_move;
        private readonly Image defaultAlienMoveImg = Properties.Resources.default_alien_move;

        private void CaptureOriginalLayout(Control root)
        {
            if (_scaleCaptured) return;
            _scaleCaptured = true;

            _designClientSize = this.ClientSize;

            void Walk(Control c)
            {
                _origBounds[c] = c.Bounds;
                if (c.Font != null) _origFontSize[c] = c.Font.Size;

                foreach (Control child in c.Controls)
                    Walk(child);
            }

            Walk(root);
        }

        private void ApplyScale(Control root)
        {
            if (!_scaleCaptured) return;

            float sx = (float)this.ClientSize.Width / _designClientSize.Width;
            float sy = (float)this.ClientSize.Height / _designClientSize.Height;

            float s = Math.Min(sx, sy);

            this.SuspendLayout();

            void Walk(Control c)
            {
                if (_origBounds.TryGetValue(c, out var r))
                {
                    int newX = (int)Math.Round(r.X * s);
                    int newY = (int)Math.Round(r.Y * s);
                    int newW = (int)Math.Round(r.Width * s);
                    int newH = (int)Math.Round(r.Height * s);

                    c.Bounds = new Rectangle(newX, newY, newW, newH);
                }

                if (_origFontSize.TryGetValue(c, out float fs) && c.Font != null)
                {
                    float newFs = fs * s;
                    if (newFs < 6f) newFs = 6f;
                    c.Font = new Font(c.Font.FontFamily, newFs, c.Font.Style);
                }

                foreach (Control child in c.Controls)
                    Walk(child);
            }

            Walk(root);
            this.ResumeLayout(true);
        }

        // ================== ALIEN PORTRAITS ==================
        private readonly Image[] alienPortraits =
        {
            Properties.Resources.alien_01,
            Properties.Resources.alien_02,
            Properties.Resources.alien_03,
            Properties.Resources.alien_04,
            Properties.Resources.alien_05,
            Properties.Resources.alien_06
        };

        // ================== GAME STATE ==================
        private bool powerUpUsed = false;

        private int potionCount = 1;
        private int shieldCount = 1;
        private int gambleCount = 1;

        private bool potionUsed;
        private bool gambleUsed;

        private bool shieldActiveThisRound = false;

        private bool gambleActiveThisRound = false;
        private bool roundResolving = false;

        private int rounds = 1000;
        private int countRound = 1;

        private int timerPerRound = 5;
        private bool gameOver = false;

        private readonly string[] ComputerChoiceList = { "rock", "paper", "scissor" };
        private readonly Random rnd = new Random();

        private string CompChoice = "none";
        private string PlayerChoice = "none";

        private int playerScore = 0;
        private int alienScore = 0;

        private System.Windows.Forms.Timer CountDownTimer;

        // ================== NEXT MATCH COUNTDOWN ==================
        private System.Windows.Forms.Timer NextMatchTimer;
        private int nextMatchCountdown = 5;
        private bool nextMatchActive = false;

        // ================== REVEAL DELAY (SHOW ALIEN MOVE) ==================
        private System.Windows.Forms.Timer RevealTimer;

        // ================== POWERUP VISUAL STATE ==================
        private Color pbPotionOriginalBackColor;
        private BorderStyle pbPotionOriginalBorderStyle;
        private Size pbPotionOriginalSize;
        private Point pbPotionOriginalLocation;
        private Image pbPotionOriginalImage;
        private bool pbPotionPressed = false;
        private bool pbPotionHovered = false;
        private bool potionExpired = false;

        private Color pbShieldOriginalBackColor;
        private BorderStyle pbShieldOriginalBorderStyle;
        private Size pbShieldOriginalSize;
        private Point pbShieldOriginalLocation;
        private Image pbShieldOriginalImage;
        private bool pbShieldPressed = false;
        private bool pbShieldHovered = false;
        private bool shieldExpired = false;

        private Color pbGambleOriginalBackColor;
        private BorderStyle pbGambleOriginalBorderStyle;
        private Size pbGambleOriginalSize;
        private Point pbGambleOriginalLocation;
        private Image pbGambleOriginalImage;
        private bool pbGamblePressed = false;
        private bool pbGambleHovered = false;
        private bool gambleExpired = false;

        // ================== RPS VISUAL STATE ==================
        private Size pbRockOriginalSize;
        private Point pbRockOriginalLocation;
        private Size pbPaperOriginalSize;
        private Point pbPaperOriginalLocation;
        private Size pbScissorsOriginalSize;
        private Point pbScissorsOriginalLocation;

        private bool pbRockHovered, pbPaperHovered, pbScissorsHovered;
        private bool pbRockPressed, pbPaperPressed, pbScissorsPressed;

        // ✅ ADDED: keep default constructor working
      

        // ✅ ADDED: pass username here so we can update xp/score
        public RpsGameForm(int currrentUserId)
        { 

            this.userId = currrentUserId; 

            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);

            // ✅ Center HUD + then recapture hover baselines (prevents teleport)
            Shown += (s, e) =>
            {
                CaptureHudOriginalLayout();
                CenterHudAll();

                CaptureInteractiveOriginalsFromCurrent();

                ApplyRpsVisualState();
                ApplyPotionVisualState();
                ApplyShieldVisualState();
                ApplyGambleVisualState();
            };

            Resize += (s, e) =>
            {
                CenterHudAll();

                CaptureInteractiveOriginalsFromCurrent();

                ApplyRpsVisualState();
                ApplyPotionVisualState();
                ApplyShieldVisualState();
                ApplyGambleVisualState();
            };

            // Rounded borders for panels
            pnlLeft.Paint += HudPanel_PaintBorder;
            pnlCenter.Paint += HudPanel_PaintBorder;
            pnlRight.Paint += HudPanel_PaintBorder;
            pnlPlayerBox.Paint += HudPanel_PaintBorder;
            pnlAlienBox.Paint += HudPanel_PaintBorder;
            pnlThreat.Paint += HudPanel_PaintBorder_Rect;
            pnlShieldGlow.Paint += HudPanel_PaintBorder_Rect;
            pnlGambleGlow.Paint += HudPanel_PaintBorder_Rect;
            pnlAlienInfo.Paint += HudPanel_PaintBorder_Rect;

            // clicks for choices
            pbRock.Cursor = Cursors.Hand;
            pbPaper.Cursor = Cursors.Hand;
            pbScissors.Cursor = Cursors.Hand;

            pbRock.Click += (s, e) => SetPlayerChoice("rock");
            pbPaper.Click += (s, e) => SetPlayerChoice("paper");
            pbScissors.Click += (s, e) => SetPlayerChoice("scissor");

            // hover/press for RPS
            pbRock.MouseEnter += (s, e) => { pbRockHovered = true; ApplyRpsVisualState(); };
            pbRock.MouseLeave += (s, e) => { pbRockHovered = false; pbRockPressed = false; ApplyRpsVisualState(); };
            pbRock.MouseDown += (s, e) => { pbRockPressed = true; ApplyRpsVisualState(); };
            pbRock.MouseUp += (s, e) => { pbRockPressed = false; ApplyRpsVisualState(); };

            pbPaper.MouseEnter += (s, e) => { pbPaperHovered = true; ApplyRpsVisualState(); };
            pbPaper.MouseLeave += (s, e) => { pbPaperHovered = false; pbPaperPressed = false; ApplyRpsVisualState(); };
            pbPaper.MouseDown += (s, e) => { pbPaperPressed = true; ApplyRpsVisualState(); };
            pbPaper.MouseUp += (s, e) => { pbPaperPressed = false; ApplyRpsVisualState(); };

            pbScissors.MouseEnter += (s, e) => { pbScissorsHovered = true; ApplyRpsVisualState(); };
            pbScissors.MouseLeave += (s, e) => { pbScissorsHovered = false; pbScissorsPressed = false; ApplyRpsVisualState(); };
            pbScissors.MouseDown += (s, e) => { pbScissorsPressed = true; ApplyRpsVisualState(); };
            pbScissors.MouseUp += (s, e) => { pbScissorsPressed = false; ApplyRpsVisualState(); };

            // powerups
            pbPotionPowerup.Cursor = Cursors.Hand;
            pbShield1.Cursor = Cursors.Hand;
            pbGamble.Cursor = Cursors.Hand;

            pbPotionPowerup.Click += pbPotionPowerup_Click;
            pbShield1.Click += pbShield1_Click;
            pbGamble.Click += pbGamble_Click;

            pbPotionPowerup.MouseEnter += pbPotion_MouseEnter;
            pbPotionPowerup.MouseLeave += pbPotion_MouseLeave;
            pbPotionPowerup.MouseDown += pbPotion_MouseDown;
            pbPotionPowerup.MouseUp += pbPotion_MouseUp;
            pbPotionPowerup.EnabledChanged += pbPotion_EnabledChanged;

            pbShield1.MouseEnter += pbShield_MouseEnter;
            pbShield1.MouseLeave += pbShield_MouseLeave;
            pbShield1.MouseDown += pbShield_MouseDown;
            pbShield1.MouseUp += pbShield_MouseUp;
            pbShield1.EnabledChanged += pbShield_EnabledChanged;

            pbGamble.MouseEnter += pbGamble_MouseEnter;
            pbGamble.MouseLeave += pbGamble_MouseLeave;
            pbGamble.MouseDown += pbGamble_MouseDown;
            pbGamble.MouseUp += pbGamble_MouseUp;
            pbGamble.EnabledChanged += pbGamble_EnabledChanged;

            // buttons
            SetupHudButton(btnGoBack);
            SetupHudButton(btLeaderboards);

            ApplyResultLabelMode();

            // timers
            CountDownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            CountDownTimer.Tick += CountDownTimer_Tick;

            NextMatchTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            NextMatchTimer.Tick += NextMatchTimer_Tick;

            RevealTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            RevealTimer.Tick += RevealTimer_Tick;

            // re-apply rounding on resize
            Resize += (s, e) => ApplyRoundedRegions();
            pnlLeft.Resize += (s, e) => { RoundPanel(pnlLeft, 18); pnlLeft.Invalidate(); };
            pnlCenter.Resize += (s, e) => { RoundPanel(pnlCenter, 18); pnlCenter.Invalidate(); };
            pnlRight.Resize += (s, e) => { RoundPanel(pnlRight, 18); pnlRight.Invalidate(); };
            pnlPlayerBox.Resize += (s, e) => { RoundPanel(pnlPlayerBox, 12); pnlPlayerBox.Invalidate(); };
            pnlAlienBox.Resize += (s, e) => { RoundPanel(pnlAlienBox, 12); pnlAlienBox.Invalidate(); };

            pbRock.Resize += (s, e) => RoundPictureBox(pbRock, 12);
            pbPaper.Resize += (s, e) => RoundPictureBox(pbPaper, 12);
            pbScissors.Resize += (s, e) => RoundPictureBox(pbScissors, 12);
            pbPotionPowerup.Resize += (s, e) => RoundPictureBox(pbPotionPowerup, 12);
            pbShield1.Resize += (s, e) => RoundPictureBox(pbShield1, 12);
            pbGamble.Resize += (s, e) => RoundPictureBox(pbGamble, 12);
            pbAlienPortrait.Resize += (s, e) => RoundPictureBox(pbAlienPortrait, 12);
        }
        private string GetUsernameById(int id)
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
        private void RpsGameForm_Load(object sender, EventArgs e)
        {
            powerupTip = new ToolTip
            {
                AutoPopDelay = 9000,
                InitialDelay = 250,
                ReshowDelay = 80,
                ShowAlways = true,
                OwnerDraw = true
            };
            SetPowerupTip(pbPotionPowerup,
    "POTION\n\nDrain Protocol: -2 score to you AND the alien.");

            SetPowerupTip(pbShield1,
                "SHIELD\n\nFail-safe: If you lose this round, the result is negated (no score change).");

            SetPowerupTip(pbGamble,
                "GAMBLE\n\nHigh risk, high reward:\n• Win: +2 score\n• Lose: -2 score");

            powerupTip.Popup += PowerupTip_Popup;
            powerupTip.Draw += PowerupTip_Draw;

            ApplyRoundedRegions();

            lblRoundTitle.Text = $"ROUND {countRound}";
            lblPlayerScore.Text = $"Player: {playerScore}";
            label1.Text = $"Alien: {alienScore}";
            btnResult.Text = "RESULT";
            lblTimer.Text = timerPerRound.ToString();

            pbPotionOriginalBackColor = pbPotionPowerup.BackColor;
            pbPotionOriginalBorderStyle = pbPotionPowerup.BorderStyle;
            pbPotionOriginalImage = Properties.Resources.pu_potion;
            pbPotionPowerup.Image = pbPotionOriginalImage;

            pbShieldOriginalBackColor = pbShield1.BackColor;
            pbShieldOriginalBorderStyle = pbShield1.BorderStyle;
            pbShieldOriginalImage = Properties.Resources.pu_shield;
            pbShield1.Image = pbShieldOriginalImage;

            pbGambleOriginalBackColor = pbGamble.BackColor;
            pbGambleOriginalBorderStyle = pbGamble.BorderStyle;
            pbGambleOriginalImage = Properties.Resources.pu_gamble;
            pbGamble.Image = pbGambleOriginalImage;

            pbRock.Image = Properties.Resources.rps_rock;
            pbPaper.Image = Properties.Resources.rps_paper;
            pbScissors.Image = Properties.Resources.rps_scissor;

            pbRock.BackColor = Color.Transparent;
            pbPaper.BackColor = Color.Transparent;
            pbScissors.BackColor = Color.Transparent;

            ApplyRpsVisualState();
            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();
            RefreshPotionGambleGate();

            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            PickRandomAlienPortrait();

            CountDownTimer.Start();
        }

        // ================== RESULT BUTTON -> LABEL MODE ==================
        private void ApplyResultLabelMode()
        {
            btnResult.FlatStyle = FlatStyle.Flat;
            btnResult.FlatAppearance.BorderSize = 0;
            btnResult.TabStop = false;
            btnResult.Cursor = Cursors.Default;
            btnResult.Enabled = false;

            btnResult.Paint -= BtnResult_Paint;
            btnResult.Paint += BtnResult_Paint;

            btnResult.TextChanged += (s, e) => btnResult.Invalidate();
        }

        private void BtnResult_Paint(object sender, PaintEventArgs e)
        {
            var b = btnResult;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(1, 1, b.Width - 3, b.Height - 3);

            using (SolidBrush bg = new SolidBrush(hudButtonBack))
            using (Pen border = new Pen(hudBorderColor, 2))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.FillRectangle(bg, rect);
                e.Graphics.DrawRectangle(border, rect);
                using (SolidBrush textBrush = new SolidBrush(hudBorderColor))
                    e.Graphics.DrawString(b.Text, b.Font, textBrush, rect, sf);
            }
        }

        // ================== HUD BUTTON STYLING ==================
        private void SetupHudButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = hudBorderColor;
            b.BackColor = hudButtonBack;
            b.ForeColor = hudButtonFore;
            b.Cursor = Cursors.Hand;

            b.EnabledChanged += (s, e) => ApplyHudButtonEnabledState(b);

            b.MouseEnter += (s, e) => { if (b.Enabled) b.BackColor = hudHoverTint; };
            b.MouseLeave += (s, e) => { if (b.Enabled) b.BackColor = hudButtonBack; };
            b.MouseDown += (s, e) => { if (b.Enabled) b.BackColor = hudPressTint; };
            b.MouseUp += (s, e) => { if (b.Enabled) b.BackColor = hudHoverTint; };

            ApplyHudButtonEnabledState(b);
        }

        private void ApplyHudButtonEnabledState(Button b)
        {
            if (!b.Enabled)
            {
                b.BackColor = hudButtonDisabledBack;
                b.ForeColor = hudButtonDisabledFore;
                b.FlatAppearance.BorderColor = Color.FromArgb(40, hudBorderColor);
            }
            else
            {
                b.BackColor = hudButtonBack;
                b.ForeColor = hudButtonFore;
                b.FlatAppearance.BorderColor = hudBorderColor;
            }
        }

        // ================== HUD ROUNDING ==================
        private void ApplyRoundedRegions()
        {
            RoundPanel(pnlLeft, 18);
            RoundPanel(pnlCenter, 18);
            RoundPanel(pnlRight, 18);
            RoundPanel(pnlPlayerBox, 12);
            RoundPanel(pnlAlienBox, 12);

            pnlLeft.Invalidate();
            pnlCenter.Invalidate();
            pnlRight.Invalidate();
            pnlPlayerBox.Invalidate();
            pnlAlienBox.Invalidate();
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

        private void HudPanel_PaintBorder(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = (p == pnlPlayerBox || p == pnlAlienBox) ? 12 : 18;
            int borderWidth = 3;

            Rectangle rect;
            if (p == pnlRight)
            {
                rect = new Rectangle(borderWidth / 2 + 1, borderWidth / 2 + 1,
                    p.Width - borderWidth - 2,
                    p.Height - borderWidth - 6);
            }
            else if (p == pnlAlienBox || p == pnlPlayerBox)
            {
                rect = new Rectangle(borderWidth / 2 + 3, borderWidth / 2 + 3,
                    p.Width - borderWidth - 6,
                    p.Height - borderWidth - 6);
            }
            else
            {
                rect = new Rectangle(borderWidth / 2 + 2, borderWidth / 2 + 2,
                    p.Width - borderWidth - 4,
                    p.Height - borderWidth - 4);
            }

            using (GraphicsPath path = GetRoundRectPath(rect, radius))
            using (Pen pen = new Pen(hudBorderColor, borderWidth))
            {
                pen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void HudPanel_PaintBorder_Rect(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int borderWidth = 3;

            Rectangle rect;

            if (p == pnlRight)
            {
                rect = new Rectangle(
                    borderWidth / 2 + 1, borderWidth / 2 + 1,
                    p.Width - borderWidth - 2,
                    p.Height - borderWidth - 6
                );
            }
            else if (p == pnlAlienBox || p == pnlPlayerBox)
            {
                rect = new Rectangle(
                    borderWidth / 2 + 3, borderWidth / 2 + 3,
                    p.Width - borderWidth - 6,
                    p.Height - borderWidth - 6
                );
            }
            else
            {
                rect = new Rectangle(
                    borderWidth / 2 + 2, borderWidth / 2 + 2,
                    p.Width - borderWidth - 4,
                    p.Height - borderWidth - 4
                );
            }

            using (Pen pen = new Pen(hudBorderColor, borderWidth))
            {
                pen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawRectangle(pen, rect);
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

        private void RoundPictureBox(PictureBox pb, int radius)
        {
            if (pb.Width <= 0 || pb.Height <= 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = radius * 2;
                int margin = 4;

                path.StartFigure();
                path.AddArc(margin, margin, d, d, 180, 90);
                path.AddArc(pb.Width - d - margin, margin, d, d, 270, 90);
                path.AddArc(pb.Width - d - margin, pb.Height - d - margin, d, d, 0, 90);
                path.AddArc(margin, pb.Height - d - margin, d, d, 90, 90);
                path.CloseFigure();

                pb.Region = new Region(path);
            }
        }

        // ================== RANDOM ALIEN PORTRAIT ==================
        private void PickRandomAlienPortrait()
        {
            if (alienPortraits.Length == 0) return;
            pbAlienPortrait.Image = alienPortraits[rnd.Next(alienPortraits.Length)];
            pbAlienPortrait.Invalidate();
        }

        // ================== RPS VISUALS ==================
        private void ApplyRpsVisualState()
        {
            ApplySingleRps(pbRock, pbRockOriginalSize, pbRockOriginalLocation, pbRockHovered, pbRockPressed);
            ApplySingleRps(pbPaper, pbPaperOriginalSize, pbPaperOriginalLocation, pbPaperHovered, pbPaperPressed);
            ApplySingleRps(pbScissors, pbScissorsOriginalSize, pbScissorsOriginalLocation, pbScissorsHovered, pbScissorsPressed);
        }

        private void ApplySingleRps(PictureBox pb, Size originalSize, Point originalLoc, bool hovered, bool pressed)
        {
            if (!pb.Enabled)
            {
                pb.BackColor = Color.Transparent;
                pb.Size = originalSize;
                pb.Location = originalLoc;
                return;
            }

            pb.BackColor = Color.Transparent;
            pb.Size = originalSize;
            pb.Location = originalLoc;

            if (hovered)
            {
                int pop = 6;
                pb.Size = new Size(originalSize.Width + pop, originalSize.Height + pop);
                pb.Location = new Point(originalLoc.X - pop / 2, originalLoc.Y - pop / 2);
                pb.BackColor = hudHoverTint;
            }

            if (pressed)
            {
                int push = 2;
                pb.Size = new Size(pb.Size.Width - push, pb.Size.Height - push);
                pb.Location = new Point(pb.Location.X + push / 2, pb.Location.Y + push / 2);
                pb.BackColor = hudPressTint;
            }

            pb.Invalidate();
        }

        // ================== PLAYER INPUT ==================
        private void SetPlayerChoice(string choice)
        {
            if (gameOver || roundResolving || nextMatchActive) return;

            PlayerChoice = choice;

            switch (choice)
            {
                case "rock": pbPlayerChoice.Image = pbRock.Image; break;
                case "paper": pbPlayerChoice.Image = pbPaper.Image; break;
                case "scissor": pbPlayerChoice.Image = pbScissors.Image; break;
            }
        }

        // ================== TIMER / ROUND ==================
        private void CountDownTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || nextMatchActive) return;

            timerPerRound--;
            lblTimer.Text = timerPerRound.ToString();

            if (!powerUpUsed && timerPerRound == 1)
            {
                if (!potionUsed)
                {
                    potionExpired = true;
                    pbPotionPowerup.Enabled = false;
                    pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                    ApplyPotionVisualState();
                }

                if (shieldCount > 0)
                {
                    shieldExpired = true;
                    pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
                    pbShield1.Enabled = false;
                    ApplyShieldVisualState();
                }

                if (!gambleUsed)
                {
                    gambleExpired = true;
                    pbGamble.Enabled = false;
                    pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                    ApplyGambleVisualState();
                }
            }

            if (timerPerRound <= 0)
            {
                CountDownTimer.Stop();
                roundResolving = true;

                pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = false;
                pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = false;

                CompChoice = ComputerChoiceList[rnd.Next(ComputerChoiceList.Length)];

                switch (CompChoice)
                {
                    case "rock": pbAlienChoice.Image = pbRock.Image; break;
                    case "paper": pbAlienChoice.Image = pbPaper.Image; break;
                    case "scissor": pbAlienChoice.Image = pbScissors.Image; break;
                }

                CheckGame();
            }
        }

        // ================== OUTCOME + SCORING ==================
        private void CheckGame()
        {
            int playerDelta = 0;
            int alienDelta = 0;
            string roundText = "";

            var outcome = RoundOutcomeEvaluator.GetOutcome(
                RpsMoveExtensions.FromString(PlayerChoice),
                RpsMoveExtensions.FromString(CompChoice)
            );

            switch (outcome)
            {
                case RoundOutcome.NoMove:
                    alienDelta = 1;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    roundText = "Alien Wins (No Move)";
                    break;

                case RoundOutcome.AlienWin:
                    alienDelta = 1;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    roundText = "Alien Wins";
                    break;

                case RoundOutcome.PlayerWin:
                    playerDelta += (gambleActiveThisRound ? 2 : 1);
                    roundText = "Player Wins";
                    break;

                case RoundOutcome.Draw:
                    roundText = "Draw";
                    break;
            }

            bool alienWouldScorePoint = (alienDelta > 0);

            if (shieldActiveThisRound)
            {
                shieldActiveThisRound = false;

                if (outcome == RoundOutcome.Draw)
                {
                    alienDelta = 0;
                    playerDelta = 0;
                    roundText = "DRAW - SHIELD WASTED.";
                }
                else if (alienWouldScorePoint)
                {
                    alienDelta = 0;
                    playerDelta = 0;
                    roundText = "IMMUNE! Alien Attack Blocked";
                }
            }

            playerScore += playerDelta;
            alienScore += alienDelta;

            btnResult.Text = roundText;
            gambleActiveThisRound = false;

            rounds--;
            UpdateScoresUI();

            EndMatchByScore();

            if (!gameOver)
            {
                RevealTimer.Stop();
                RevealTimer.Start();
            }
        }

        private void RevealTimer_Tick(object sender, EventArgs e)
        {
            RevealTimer.Stop();
            StartNextRound();
        }

        private void StartNextRound()
        {
            if (gameOver) return;

            roundResolving = false;
            powerUpUsed = false;
            gambleActiveThisRound = false;
            shieldActiveThisRound = false;

            PlayerChoice = "none";
            CompChoice = "none";

            countRound++;
            lblRoundTitle.Text = $"ROUND {countRound}";

            timerPerRound = 5;
            lblTimer.Text = timerPerRound.ToString();

            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = true;

            if (!potionUsed)
            {
                potionExpired = false;
                pbPotionPowerup.Image = pbPotionOriginalImage;
                pbPotionPressed = pbPotionHovered = false;
            }

            if (shieldCount > 0)
            {
                shieldExpired = false;
                pbShield1.Enabled = true;
                pbShield1.Image = pbShieldOriginalImage;
                pbShieldPressed = pbShieldHovered = false;
            }

            if (!gambleUsed)
            {
                gambleExpired = false;
                pbGamble.Image = pbGambleOriginalImage;
                pbGamblePressed = pbGambleHovered = false;
            }

            RefreshPotionGambleGate();

            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();

            CountDownTimer.Start();
        }

        private void UpdateScoresUI()
        {
            lblPlayerScore.Text = $"Player: {playerScore}";
            label1.Text = $"Alien: {alienScore}";
        }

        // ================== MATCH END + NEXT MATCH COUNTDOWN ==================
        private void EndMatchByScore()
        {
            if (alienScore >= 5 || playerScore >= 5)
            {
                gameOver = true;
                CountDownTimer.Stop();

                pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = false;
                pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = false;

                if (playerScore > alienScore)
                {
                    btnResult.Text = "MATCH OVER — YOU WIN!";

                    // ✅ ADDED: award DB XP + RPS score on match win
                    AwardRpsWinXp();
                }
                else if (alienScore > playerScore) btnResult.Text = "MATCH OVER — ALIEN WINS!";
                else btnResult.Text = "MATCH OVER — IT'S A TIE!";

                StartNextMatchCountdown();
            }
        }

        // ✅ ADDED: updates rps_score +1 and total_xp +200 for this username
        private void AwardRpsWinXp()
        {
            try
            {
                string uname = GetUsernameById(userId);
                if (string.IsNullOrWhiteSpace(uname)) return;

                const string q = @"
UPDATE user_statistics
SET rps_score = IFNULL(rps_score,0) + 1,
    total_xp  = IFNULL(total_xp,0)  + 200
WHERE UserName = @uname;";

                int rows = DbHelper.ExecuteNonQuery(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@uname", uname);
                });

                // OPTIONAL debug (remove later)
                // MessageBox.Show($"RPS updated rows = {rows} for {uname}");
            }
            catch
            {
                // silent
            }
        }

        private void StartNextMatchCountdown()
        {
            nextMatchActive = true;
            nextMatchCountdown = 5;
            lblTimer.Text = $"Next match starts in {nextMatchCountdown}";
            NextMatchTimer.Stop();
            NextMatchTimer.Start();
        }

        private void NextMatchTimer_Tick(object sender, EventArgs e)
        {
            if (!nextMatchActive) return;

            nextMatchCountdown--;
            if (nextMatchCountdown > 0)
            {
                lblTimer.Text = $"Next match starts in {nextMatchCountdown}";
                return;
            }

            NextMatchTimer.Stop();
            nextMatchActive = false;

            ResetMatch();
        }

        private void ResetMatch()
        {
            powerUpUsed = false;
            potionCount = shieldCount = gambleCount = 1;

            potionUsed = gambleUsed = false;
            potionExpired = shieldExpired = gambleExpired = false;

            gambleActiveThisRound = false;
            roundResolving = false;
            shieldActiveThisRound = false;

            rounds = 1000;
            countRound = 1;
            timerPerRound = 5;
            gameOver = false;

            playerScore = 0;
            alienScore = 0;

            lblRoundTitle.Text = $"ROUND {countRound}";
            btnResult.Text = "RESULT";
            UpdateScoresUI();

            pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = true;
            pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = true;

            pbPotionPowerup.Image = pbPotionOriginalImage;
            pbShield1.Image = pbShieldOriginalImage;
            pbGamble.Image = pbGambleOriginalImage;

            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            PickRandomAlienPortrait();

            ApplyRpsVisualState();
            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();
            RefreshPotionGambleGate();

            lblTimer.Text = timerPerRound.ToString();
            CountDownTimer.Start();
        }

        // ================== POWERUP GATES ==================
        private void RefreshPotionGambleGate()
        {
            bool potionGateOpen = (playerScore >= 2 && alienScore >= 2);
            bool gambleGateOpen = (playerScore >= 2);

            if (!potionUsed)
            {
                bool potionAvailable = potionGateOpen && !potionExpired && !powerUpUsed;

                if (potionAvailable)
                {
                    pbPotionPowerup.Enabled = true;
                    pbPotionPowerup.Image = pbPotionOriginalImage;
                }
                else
                {
                    pbPotionPowerup.Enabled = false;
                    pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                }
                ApplyPotionVisualState();
            }

            if (!gambleUsed)
            {
                bool gambleAvailable = gambleGateOpen && !gambleExpired && !powerUpUsed;

                if (gambleAvailable)
                {
                    pbGamble.Enabled = true;
                    pbGamble.Image = pbGambleOriginalImage;
                }
                else
                {
                    pbGamble.Enabled = false;
                    pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                }
                ApplyGambleVisualState();
            }
        }

        private bool CanUsePowerup(PictureBox pb)
        {
            if (gameOver) return false;
            if (roundResolving) return false;
            if (nextMatchActive) return false;
            if (timerPerRound <= 0) return false;
            if (!pb.Enabled) return false;
            if (powerUpUsed) return false;
            return true;
        }

        // ================== POWERUPS ==================
        private void pbPotionPowerup_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbPotionPowerup) || potionCount <= 0) return;

            potionExpired = true;
            pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
            pbPotionPowerup.Enabled = false;

            potionUsed = true;
            powerUpUsed = true;
            potionCount--;

            playerScore -= 2;
            alienScore -= 2;

            UpdateScoresUI();
            DisableOtherPowerups(pbPotionPowerup);

            ApplyPotionVisualState();
            RefreshPotionGambleGate();
        }

        private void pbShield1_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbShield1) || shieldCount <= 0) return;

            shieldCount = 0;
            powerUpUsed = true;

            shieldActiveThisRound = true;

            shieldExpired = true;
            pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
            pbShield1.Enabled = false;

            DisableOtherPowerups(pbShield1);
            ApplyShieldVisualState();
        }

        private void pbGamble_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbGamble) || gambleCount <= 0) return;

            gambleExpired = true;
            pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
            pbGamble.Enabled = false;

            gambleUsed = true;
            powerUpUsed = true;
            gambleCount--;

            gambleActiveThisRound = true;

            DisableOtherPowerups(pbGamble);

            ApplyGambleVisualState();
            RefreshPotionGambleGate();
        }

        private void DisableOtherPowerups(PictureBox usedOne)
        {
            if (usedOne != pbPotionPowerup && !potionUsed)
            {
                potionExpired = true;
                pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                pbPotionPowerup.Enabled = false;
                ApplyPotionVisualState();
            }

            if (usedOne != pbShield1 && shieldCount > 0)
            {
                shieldExpired = true;
                pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
                pbShield1.Enabled = false;
                ApplyShieldVisualState();
            }

            if (usedOne != pbGamble && !gambleUsed)
            {
                gambleExpired = true;
                pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                pbGamble.Enabled = false;
                ApplyGambleVisualState();
            }
        }

        // ================== IMAGE OPACITY ==================
        private Image SetOpacity(Image image, float opacity)
        {
            if (image == null) return null;

            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var ia = new System.Drawing.Imaging.ImageAttributes())
            {
                var cm = new System.Drawing.Imaging.ColorMatrix();
                cm.Matrix33 = opacity;
                ia.SetColorMatrix(cm);

                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
            }
            return bmp;
        }

        // ================== POWERUP VISUALS ==================
        private void pbPotion_MouseEnter(object sender, EventArgs e) { pbPotionHovered = true; ApplyPotionVisualState(); }
        private void pbPotion_MouseLeave(object sender, EventArgs e) { pbPotionHovered = false; pbPotionPressed = false; ApplyPotionVisualState(); }
        private void pbPotion_MouseDown(object sender, MouseEventArgs e) { if (!pbPotionPowerup.Enabled) return; pbPotionPressed = true; ApplyPotionVisualState(); }
        private void pbPotion_MouseUp(object sender, MouseEventArgs e) { if (!pbPotionPowerup.Enabled) return; pbPotionPressed = false; ApplyPotionVisualState(); }
        private void pbPotion_EnabledChanged(object sender, EventArgs e) { pbPotionHovered = false; pbPotionPressed = false; ApplyPotionVisualState(); }

        private void ApplyPotionVisualState()
        {
            var pb = pbPotionPowerup;
            pb.Size = pbPotionOriginalSize;
            pb.Location = pbPotionOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbPotionOriginalBackColor;
            if (pbPotionHovered) pb.BackColor = hudHoverTint;
            if (pbPotionPressed) pb.BackColor = hudPressTint;
        }

        private void pbShield_MouseEnter(object sender, EventArgs e) { pbShieldHovered = true; ApplyShieldVisualState(); }
        private void pbShield_MouseLeave(object sender, EventArgs e) { pbShieldHovered = false; pbShieldPressed = false; ApplyShieldVisualState(); }
        private void pbShield_MouseDown(object sender, MouseEventArgs e) { if (!pbShield1.Enabled) return; pbShieldPressed = true; ApplyShieldVisualState(); }
        private void pbShield_MouseUp(object sender, MouseEventArgs e) { if (!pbShield1.Enabled) return; pbShieldPressed = false; ApplyShieldVisualState(); }
        private void pbShield_EnabledChanged(object sender, EventArgs e) { pbShieldHovered = false; pbShieldPressed = false; ApplyShieldVisualState(); }

        private void ApplyShieldVisualState()
        {
            var pb = pbShield1;
            pb.Size = pbShieldOriginalSize;
            pb.Location = pbShieldOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbShieldOriginalBackColor;
            if (pbShieldHovered) pb.BackColor = hudHoverTint;
            if (pbShieldPressed) pb.BackColor = hudPressTint;
        }

        private void pbGamble_MouseEnter(object sender, EventArgs e) { pbGambleHovered = true; ApplyGambleVisualState(); }
        private void pbGamble_MouseLeave(object sender, EventArgs e) { pbGambleHovered = false; pbGamblePressed = false; ApplyGambleVisualState(); }
        private void pbGamble_MouseDown(object sender, MouseEventArgs e) { if (!pbGamble.Enabled) return; pbGamblePressed = true; ApplyGambleVisualState(); }
        private void pbGamble_MouseUp(object sender, MouseEventArgs e) { if (!pbGamble.Enabled) return; pbGamblePressed = false; ApplyGambleVisualState(); }
        private void pbGamble_EnabledChanged(object sender, EventArgs e) { pbGambleHovered = false; pbGamblePressed = false; ApplyGambleVisualState(); }

        private void ApplyGambleVisualState()
        {
            var pb = pbGamble;
            pb.Size = pbGambleOriginalSize;
            pb.Location = pbGambleOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbGambleOriginalBackColor;
            if (pbGambleHovered) pb.BackColor = hudHoverTint;
            if (pbGamblePressed) pb.BackColor = hudPressTint;
        }

        // ================== DESIGNER WIRED EVENTS ==================
        private void pnlAlienBox_Paint(object sender, PaintEventArgs e) { }
        private void pnlThreat_Paint(object sender, PaintEventArgs e) { }
        private void pnlAlienInfo_Paint(object sender, PaintEventArgs e) { }
        private void pbAlienPortrait_Click(object sender, EventArgs e) { }

        // ================== BUTTONS ==================
        private void btnGoBack_Click(object sender, EventArgs e) { Close(); }

        private void btLeaderboards_Click(object sender, EventArgs e)
        {
            CountDownTimer.Stop();
            RPSLeaderboardsForm leaderboard = new RPSLeaderboardsForm();
            leaderboard.ShowDialog(this);
            if (!gameOver)
                CountDownTimer.Start();
        }
    }
}
