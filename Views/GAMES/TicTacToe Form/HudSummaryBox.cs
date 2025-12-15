using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpaceInvaders.Views.GAMES.TicTacToe_Form
{
    public partial class HudSummaryBox : Form
    {
        private Label lblTitle;
        private TextBox txtBody;
        private Button btnOk;
        private Panel pnlCard;

        private Point _dragStart;

        private HudSummaryBox(string title, string body, Color titleColor, string okText)
        {
            Text = "HUDSUMMARY_" + DateTime.Now.ToString("HHmmss");

            FormBorderStyle = FormBorderStyle.None;

            // IMPORTANT: manual positioning so we can clamp it safely
            StartPosition = FormStartPosition.Manual;

            BackColor = Color.Black;
            Opacity = 0.98;
            Size = new Size(560, 520);
            DoubleBuffered = true;
            ShowInTaskbar = false;

            Paint += HudBox_Paint;

            pnlCard = new Panel
            {
                BackColor = ColorTranslator.FromHtml("#07161C"),
                Location = new Point(8, 8),
                Size = new Size(Width - 16, Height - 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlCard.Paint += PnlCard_Paint;
            pnlCard.BackColorChanged += (s, e) => pnlCard.Invalidate();
            Controls.Add(pnlCard);

            lblTitle = new Label
            {
                Text = title,
                ForeColor = titleColor,
                Font = new Font("Bahnschrift SemiBold", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 56
            };

            // ✅ Make sure body respects multi-line + wraps
            txtBody = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.None,   // ✅ hide scrollbar
                WordWrap = true,
                AcceptsReturn = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = ColorTranslator.FromHtml("#9AD7CF"),
                BackColor = ColorTranslator.FromHtml("#031A22"),
                Text = (body ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n")
            };


            btnOk = new Button
            {
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 2, BorderColor = ColorTranslator.FromHtml("#4FFFEA") },
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Height = 44,
                Width = 160,
                BackColor = ColorTranslator.FromHtml("#4FFFEA"),
                ForeColor = ColorTranslator.FromHtml("#07161C"),
                Text = string.IsNullOrWhiteSpace(okText) ? "OK" : okText,
                Anchor = AnchorStyles.Bottom
            };

            btnOk.MouseEnter += (s, e) =>
            {
                btnOk.BackColor = ColorTranslator.FromHtml("#29C7B8");
                btnOk.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#E6FFF9");
                btnOk.Invalidate();
            };
            btnOk.MouseLeave += (s, e) =>
            {
                btnOk.BackColor = ColorTranslator.FromHtml("#4FFFEA");
                btnOk.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                btnOk.Invalidate();
            };

            btnOk.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnOk.Paint += HudButton_Paint;

            Panel pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                Padding = new Padding(0, 8, 0, 12)
            };
            pnlButtons.Controls.Add(btnOk);

            pnlCard.Controls.Add(txtBody);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(pnlButtons);

            pnlButtons.Resize += (s, e) => LayoutButton(pnlButtons);
            LayoutButton(pnlButtons);

            Shown += (s, e) => LayoutButton(pnlButtons);

            lblTitle.MouseDown += Drag_MouseDown;
            txtBody.MouseDown += Drag_MouseDown;
        }

        // ✅ Safe placement — center on owner screen and clamp inside monitor working area
        private void ForceOnScreen(IWin32Window owner)
        {
            try
            {
                Screen scr;

                if (owner is Control ctl)
                    scr = Screen.FromControl(ctl);
                else
                    scr = Screen.FromPoint(Cursor.Position);

                Rectangle wa = scr.WorkingArea;

                int x, y;

                if (owner is Form f && f.Visible)
                {
                    int cx = f.Left + (f.Width / 2);
                    int cy = f.Top + (f.Height / 2);
                    x = cx - (Width / 2);
                    y = cy - (Height / 2);
                }
                else if (owner is Control c && c.Visible)
                {
                    Rectangle r = c.RectangleToScreen(c.ClientRectangle);
                    int cx = r.Left + (r.Width / 2);
                    int cy = r.Top + (r.Height / 2);
                    x = cx - (Width / 2);
                    y = cy - (Height / 2);
                }
                else
                {
                    x = wa.Left + (wa.Width - Width) / 2;
                    y = wa.Top + (wa.Height - Height) / 2;
                }

                if (x < wa.Left) x = wa.Left;
                if (y < wa.Top) y = wa.Top;
                if (x + Width > wa.Right) x = wa.Right - Width;
                if (y + Height > wa.Bottom) y = wa.Bottom - Height;

                Location = new Point(x, y);
            }
            catch
            {
                StartPosition = FormStartPosition.CenterScreen;
            }
        }

        private void LayoutButton(Panel pnlButtons)
        {
            btnOk.Left = (pnlButtons.Width - btnOk.Width) / 2;
            btnOk.Top = 8;
        }

        private void HudBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;

            Rectangle outer = new Rectangle(0, 0, Width - 1, Height - 1);
            Color neonBase = ColorTranslator.FromHtml("#4FFFEA");

            for (int size = 2; size <= 10; size += 2)
            {
                int alpha = 90 - (size * 6);
                if (alpha < 0) alpha = 0;

                using (Pen glowPen = new Pen(Color.FromArgb(alpha, neonBase), size))
                {
                    glowPen.Alignment = PenAlignment.Inset;
                    g.DrawRectangle(glowPen, outer);
                }
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen frame = new Pen(Color.FromArgb(220, neonBase), 2))
            {
                frame.Alignment = PenAlignment.Inset;
                g.DrawRectangle(frame, outer);
            }

            int c = 18;
            int o = 6;
            using (Pen corner = new Pen(Color.FromArgb(220, neonBase), 3))
            {
                g.DrawLine(corner, o, o, o + c, o);
                g.DrawLine(corner, o, o, o, o + c);

                g.DrawLine(corner, Width - o - c, o, Width - o, o);
                g.DrawLine(corner, Width - o, o, Width - o, o + c);

                g.DrawLine(corner, o, Height - o, o + c, Height - o);
                g.DrawLine(corner, o, Height - o - c, o, Height - o);

                g.DrawLine(corner, Width - o - c, Height - o, Width - o, Height - o);
                g.DrawLine(corner, Width - o, Height - o - c, Width - o, Height - o);
            }
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not Panel card) return;

            Graphics g = e.Graphics;
            g.Clear(card.BackColor);
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle outer = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            Rectangle inner = Rectangle.Inflate(outer, -10, -10);

            Color neonBase = ColorTranslator.FromHtml("#4FFFEA");

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                inner,
                Color.FromArgb(255, 0, 27, 35),
                Color.FromArgb(255, 0, 12, 20),
                45f))
            {
                g.FillRectangle(bgBrush, inner);
            }

            g.SmoothingMode = SmoothingMode.None;
            for (int size = 2; size <= 10; size += 2)
            {
                int alpha = 100 - (size * 7);
                if (alpha < 0) alpha = 0;

                using (Pen glowPen = new Pen(Color.FromArgb(alpha, neonBase), size))
                {
                    glowPen.Alignment = PenAlignment.Inset;
                    g.DrawRectangle(glowPen, outer);
                }
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen innerPen = new Pen(Color.FromArgb(230, neonBase), 2))
            {
                innerPen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(innerPen, inner);
            }
        }

        private void HudButton_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not Button b) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color neon = b.FlatAppearance.BorderColor;
            if (neon.A == 0) neon = ColorTranslator.FromHtml("#4FFFEA");

            Rectangle outer = new Rectangle(1, 1, b.Width - 3, b.Height - 3);
            Rectangle inner = Rectangle.Inflate(outer, -5, -5);

            using (Pen innerPen = new Pen(Color.FromArgb(160, neon), 2))
            {
                innerPen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(innerPen, inner);
            }
        }

        private void Drag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _dragStart = e.Location;
            MouseMove += Drag_MouseMove;
            MouseUp += Drag_MouseUp;
        }

        private void Drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            Left += e.X - _dragStart.X;
            Top += e.Y - _dragStart.Y;
        }

        private void Drag_MouseUp(object sender, MouseEventArgs e)
        {
            MouseMove -= Drag_MouseMove;
            MouseUp -= Drag_MouseUp;
        }

        public static DialogResult Show(string body, string title, bool won, IWin32Window owner = null, string okText = null)
        {
            Color titleColor = won
                ? ColorTranslator.FromHtml("#B8FFB1")
                : ColorTranslator.FromHtml("#FFB0B0");

            using (var box = new HudSummaryBox(title, body, titleColor, okText))
            {
                box.TopMost = true;
                box.ForceOnScreen(owner);

                box.Shown += (s, e) =>
                {
                    box.TopMost = true;
                    box.Activate();
                    box.BringToFront();
                };

                return owner == null ? box.ShowDialog() : box.ShowDialog(owner);
            }
        }
    }
}
