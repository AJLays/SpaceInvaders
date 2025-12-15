using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpaceInvaders
{
    public partial class HudPasswordPrompt : Form
    {
        private Label lblTitle;
        private Label lblPrompt;
        private TextBox txtPassword;
        private Button btnOk;
        private Panel pnlCard;

        public string PasswordText => txtPassword?.Text ?? "";

        public HudPasswordPrompt(string title, string promptText)
        {
            Text = "HUD_PASSWORD_PROMPT_" + DateTime.Now.ToString("HHmmss");

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.Black;
            Opacity = 0.98;
            Size = new Size(520, 240);
            DoubleBuffered = true;
            ShowInTaskbar = false;
            KeyPreview = true;

            Paint += HudFrame_Paint;

            // Card panel (same idea as HudMessageBox)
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

            // prompt text above textbox
            lblPrompt = new Label
            {
                Text = promptText,
                ForeColor = ColorTranslator.FromHtml("#9AD7CF"),
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(28, 0, 28, 0)
            };

            // password textbox (HUD-ish)
            txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*',
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#031A22"),
                ForeColor = ColorTranslator.FromHtml("#E6FFF9"),
                TextAlign = HorizontalAlignment.Center,
                Width = 360,
                Height = 32
            };

            // OK button (use same style + paint as HudMessageBox primary button)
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
                Text = "OK",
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

            // Layout container inside card
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill
            };

            Panel pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                Padding = new Padding(0, 6, 0, 10)
            };
            pnlButtons.Controls.Add(btnOk);

            pnlBody.Controls.Add(txtPassword);

            pnlCard.Controls.Add(pnlBody);
            pnlCard.Controls.Add(pnlButtons);
            pnlCard.Controls.Add(lblPrompt);
            pnlCard.Controls.Add(lblTitle);

            // Manual layout
            pnlBody.Resize += (s, e) => LayoutInner(pnlBody, pnlButtons);
            pnlButtons.Resize += (s, e) => LayoutInner(pnlBody, pnlButtons);

            Shown += (s, e) =>
            {
                LayoutInner(pnlBody, pnlButtons);
                txtPassword.Focus();
            };

            // Enter/Esc behavior
            AcceptButton = btnOk;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };

            // drag like your msgbox
            lblTitle.MouseDown += Drag_MouseDown;
            lblPrompt.MouseDown += Drag_MouseDown;
            pnlCard.MouseDown += Drag_MouseDown;
        }

        private void LayoutInner(Panel pnlBody, Panel pnlButtons)
        {
            // Center textbox
            int tbW = txtPassword.Width;
            int tbX = (pnlBody.Width - tbW) / 2;

            // Place textbox around the middle
            int tbY = (pnlBody.Height - txtPassword.Height) / 2 - 6;
            if (tbY < 6) tbY = 6;

            txtPassword.Location = new Point(tbX, tbY);

            // Center OK button
            btnOk.Left = (pnlButtons.Width - btnOk.Width) / 2;
            btnOk.Top = 6;
        }

        // ===== SAME FRAME PAINT AS HudMessageBox =====
        private void HudFrame_Paint(object sender, PaintEventArgs e)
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

        // ===== SAME CARD PAINT AS HudMessageBox =====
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

        // ===== SAME BUTTON PAINT AS HudMessageBox =====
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

        // Drag support (same as your HudMessageBox)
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
    }
}
