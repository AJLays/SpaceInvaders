using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace SpaceInvaders
{
    public class HudTitleLabel : Control
    {
        public string Subtitle { get; set; } = "";
        private readonly Timer pulseTimer;
        private float glow = 0f;
        private bool glowUp = true;

        public HudTitleLabel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            Font = new Font("Bahnschrift SemiBold", 24f, FontStyle.Bold);
            ForeColor = ColorTranslator.FromHtml("#E6FFF9");

            // IMPORTANT: solid color, no transparency
            BackColor = ColorTranslator.FromHtml("#07161C");

            pulseTimer = new Timer { Interval = 40 };
            pulseTimer.Tick += (s, e) =>
            {
                glow += glowUp ? 0.03f : -0.03f;
                if (glow >= 1f) glowUp = false;
                if (glow <= 0f) glowUp = true;
                Invalidate();
            };
            pulseTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color neon = ColorTranslator.FromHtml("#4FFFEA");
            Color darkTop = ColorTranslator.FromHtml("#0C2A36");
            Color darkBottom = ColorTranslator.FromHtml("#041118");

            Rectangle plate = new Rectangle(0, 0, Width - 1, Height - 1);

            // Background plate (RECTANGLE)
            using (LinearGradientBrush bg = new LinearGradientBrush(
                plate, darkTop, darkBottom, 90f))
            {
                g.FillRectangle(bg, plate);
            }

            // Neon border
            using (Pen border = new Pen(Color.FromArgb(180, neon), 2))
            {
                g.DrawRectangle(border, plate);
            }

            // Title text
            string text = Text?.ToUpperInvariant() ?? "SPACE INVADERS";
            string spaced = string.Join(" ", text.ToCharArray());

            Font f = Font;

            SizeF size = g.MeasureString(spaced, f);
            float x = (Width - size.Width) / 2f;
            float y = (Height - size.Height) / 2f;

            // Soft glow
            using (Brush glowBrush = new SolidBrush(Color.FromArgb(120, 79, 255, 234)))
            {
                g.DrawString(spaced, f, glowBrush, x + 1.5f, y + 1.5f);
            }

            // Main text
            using (Brush textBrush = new SolidBrush(ForeColor))
            {
                g.DrawString(spaced, f, textBrush, x, y);
            }
        }
    }
}
