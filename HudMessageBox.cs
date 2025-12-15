using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpaceInvaders
{
    public enum HudMessageBoxButtons
    {
        OK,
        YesNo
    }

    public enum HudMessageBoxIcon
    {
        None,
        Info,
        Warning,
        Error,
        Success
    }

    public class HudMessageBox : Form
    {
        private Label lblTitle;
        private Label lblMessage;
        private Button btnPrimary;
        private Button btnSecondary;
        private Panel pnlCard;

        private HudMessageBoxButtons _buttons;

        private readonly string _primaryText;
        private readonly string _secondaryText;

        private HudMessageBox(string title, string message, HudMessageBoxButtons buttons, HudMessageBoxIcon icon,
                              string primaryText, string secondaryText)
        {
            this.Text = "HUDMSGBOX_NEW_BUILD_" + DateTime.Now.ToString("HHmmss");
            _buttons = buttons;

            _primaryText = primaryText;
            _secondaryText = secondaryText;

            FormBorderStyle = FormBorderStyle.None;

            // keep this default; Show() will override to Manual when owner is provided
            StartPosition = FormStartPosition.CenterParent;

            BackColor = Color.Black;
            Opacity = 0.98;
            Size = new Size(520, 240);
            DoubleBuffered = true;
            ShowInTaskbar = false;

            this.Paint += HudMessageBox_Paint;

            pnlCard = new Panel
            {
                BackColor = ColorTranslator.FromHtml("#07161C"),
                Location = new Point(8, 8),
                Size = new Size(504, 224)
            };
            pnlCard.Paint += PnlCard_Paint;
            pnlCard.BackColorChanged += (s, e) => pnlCard.Invalidate();
            Controls.Add(pnlCard);

            lblTitle = new Label
            {
                Text = title,
                ForeColor = ColorTranslator.FromHtml("#E6FFF9"),
                Font = new Font("Bahnschrift SemiBold", 16F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 54
            };

            lblMessage = new Label
            {
                Text = message,
                ForeColor = ColorTranslator.FromHtml("#9AD7CF"),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Padding = new Padding(28, 6, 28, 6)
            };

            btnPrimary = new Button
            {
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 2, BorderColor = ColorTranslator.FromHtml("#4FFFEA") },
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Height = 44,
                Width = 160,
                BackColor = ColorTranslator.FromHtml("#4FFFEA"),
                ForeColor = ColorTranslator.FromHtml("#07161C"),
                Text = (buttons == HudMessageBoxButtons.YesNo) ? "Yes" : "OK",
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            if (!string.IsNullOrWhiteSpace(_primaryText))
                btnPrimary.Text = _primaryText;

            btnPrimary.MouseEnter += (s, e) =>
            {
                btnPrimary.BackColor = ColorTranslator.FromHtml("#29C7B8");
                btnPrimary.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#E6FFF9");
                btnPrimary.Invalidate();
            };
            btnPrimary.MouseLeave += (s, e) =>
            {
                btnPrimary.BackColor = ColorTranslator.FromHtml("#4FFFEA");
                btnPrimary.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                btnPrimary.Invalidate();
            };

            btnPrimary.Click += (s, e) =>
            {
                DialogResult = (buttons == HudMessageBoxButtons.YesNo) ? DialogResult.Yes : DialogResult.OK;
                Close();
            };

            btnPrimary.Paint += HudButton_Paint;

            btnSecondary = new Button
            {
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 2, BorderColor = ColorTranslator.FromHtml("#7C5CFF") },
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Height = 44,
                Width = 160,
                BackColor = ColorTranslator.FromHtml("#031A22"),
                ForeColor = ColorTranslator.FromHtml("#9AD7CF"),
                Text = "No",
                Visible = (buttons == HudMessageBoxButtons.YesNo),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            if (!string.IsNullOrWhiteSpace(_secondaryText))
                btnSecondary.Text = _secondaryText;

            btnSecondary.MouseEnter += (s, e) =>
            {
                btnSecondary.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                btnSecondary.ForeColor = ColorTranslator.FromHtml("#E6FFF9");
                btnSecondary.Invalidate();
            };
            btnSecondary.MouseLeave += (s, e) =>
            {
                btnSecondary.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#7C5CFF");
                btnSecondary.ForeColor = ColorTranslator.FromHtml("#9AD7CF");
                btnSecondary.Invalidate();
            };

            btnSecondary.Click += (s, e) =>
            {
                DialogResult = DialogResult.No;
                Close();
            };

            btnSecondary.Paint += HudButton_Paint;

            Panel pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(0, 6, 0, 10)
            };
            pnlButtons.Controls.Add(btnPrimary);
            pnlButtons.Controls.Add(btnSecondary);

            pnlCard.Controls.Add(lblMessage);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(pnlButtons);

            ApplyIconTheme(icon);

            pnlButtons.Resize += (s, e) => LayoutButtons(pnlButtons);
            LayoutButtons(pnlButtons);

            this.Shown += (s, e) => LayoutButtons(pnlButtons);

            lblTitle.MouseDown += Drag_MouseDown;
            lblMessage.MouseDown += Drag_MouseDown;
        }

        private void LayoutButtons(Panel pnlButtons)
        {
            int top = 6;

            if (!btnSecondary.Visible)
            {
                btnPrimary.Left = (pnlButtons.Width - btnPrimary.Width) / 2;
                btnPrimary.Top = top;
                return;
            }

            int margin = 28;

            btnSecondary.Left = margin;
            btnSecondary.Top = top;

            btnPrimary.Left = pnlButtons.Width - margin - btnPrimary.Width;
            btnPrimary.Top = top;
        }

        private void ApplyIconTheme(HudMessageBoxIcon icon)
        {
            switch (icon)
            {
                case HudMessageBoxIcon.Success:
                    lblTitle.ForeColor = ColorTranslator.FromHtml("#B8FFB1");
                    break;
                case HudMessageBoxIcon.Warning:
                    lblTitle.ForeColor = ColorTranslator.FromHtml("#FFE7A1");
                    break;
                case HudMessageBoxIcon.Error:
                    lblTitle.ForeColor = ColorTranslator.FromHtml("#FFB0B0");
                    break;
                case HudMessageBoxIcon.Info:
                    lblTitle.ForeColor = ColorTranslator.FromHtml("#AEE8FF");
                    break;
                default:
                    lblTitle.ForeColor = ColorTranslator.FromHtml("#E6FFF9");
                    break;
            }
        }

        private void HudMessageBox_Paint(object sender, PaintEventArgs e)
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

            int c = 22;
            int o = 8;
            using (Pen corner = new Pen(Color.FromArgb(235, neonBase), 3))
            {
                g.DrawLine(corner, o, o, o + c, o);
                g.DrawLine(corner, o, o, o, o + c);

                g.DrawLine(corner, card.Width - o - c, o, card.Width - o, o);
                g.DrawLine(corner, card.Width - o, o, card.Width - o, o + c);

                g.DrawLine(corner, o, card.Height - o, o + c, card.Height - o);
                g.DrawLine(corner, o, card.Height - o - c, o, card.Height - o);

                g.DrawLine(corner, card.Width - o - c, card.Height - o, card.Width - o, card.Height - o);
                g.DrawLine(corner, card.Width - o, card.Height - o - c, card.Width - o, card.Height - o);
            }

            using (Pen topHighlight = new Pen(Color.FromArgb(120, 255, 255, 255), 4))
            {
                g.DrawLine(topHighlight, outer.Left + 6, outer.Top + 4, outer.Right - 6, outer.Top + 4);
            }
            using (Pen bottomShade = new Pen(Color.FromArgb(180, 0, 0, 0), 6))
            {
                g.DrawLine(bottomShade, outer.Left + 6, outer.Bottom - 3, outer.Right - 6, outer.Bottom - 3);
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

            int c = 10;
            int o = 5;
            using (Pen corner = new Pen(Color.FromArgb(200, neon), 2))
            {
                g.DrawLine(corner, o, o, o + c, o);
                g.DrawLine(corner, o, o, o, o + c);

                g.DrawLine(corner, b.Width - o - c, o, b.Width - o, o);
                g.DrawLine(corner, b.Width - o, o, b.Width - o, o + c);

                g.DrawLine(corner, o, b.Height - o, o + c, b.Height - o);
                g.DrawLine(corner, o, b.Height - o - c, o, b.Height - o);

                g.DrawLine(corner, b.Width - o - c, b.Height - o, b.Width - o, b.Height - o);
                g.DrawLine(corner, b.Width - o, b.Height - o - c, b.Width - o, b.Height - o);
            }

            using (Pen topHighlight = new Pen(Color.FromArgb(60, 255, 255, 255), 2))
            {
                g.DrawLine(topHighlight, 6, 6, b.Width - 7, 6);
            }
        }

        private Point _dragStart;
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

        public static DialogResult Show(string message, string title = "NOTICE",
            HudMessageBoxButtons buttons = HudMessageBoxButtons.OK,
            HudMessageBoxIcon icon = HudMessageBoxIcon.None,
            IWin32Window owner = null,
            string primaryText = null,
            string secondaryText = null)
        {
            using (var box = new HudMessageBox(title, message, buttons, icon, primaryText, secondaryText))
            {
                // ✅ Force same-screen behavior when owner is a Form (fixes “other window/monitor” issue)
                Form ownerForm = owner as Form;

                if (ownerForm != null)
                {
                    // keep it above/with your fullscreen TopMost game form
                    box.TopMost = ownerForm.TopMost;

                    // hard-center on the owner's bounds (reliable even for borderless fullscreen)
                    box.StartPosition = FormStartPosition.Manual;

                    Rectangle r = ownerForm.Bounds;
                    int x = r.Left + (r.Width - box.Width) / 2;
                    int y = r.Top + (r.Height - box.Height) / 2;

                    box.Location = new Point(Math.Max(0, x), Math.Max(0, y));

                    // ensure owner is foreground so modal behaves correctly
                    ownerForm.BringToFront();
                    ownerForm.Activate();

                    return box.ShowDialog(ownerForm);
                }

                // fallback if no owner or owner isn't a Form
                box.TopMost = true;
                box.StartPosition = FormStartPosition.CenterScreen;
                return box.ShowDialog();
            }
        }
    }
}
