using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.Helpers
{
    internal static class HudRenderUtils
    {
        public static void RoundPanel(Panel p, int radius)
        {
            if (p == null || p.Width <= 0 || p.Height <= 0) return;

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

        /// <summary>
        /// Gets a rounded rectangle GraphicsPath for drawing borders.
        /// </summary>
        public static GraphicsPath GetRoundRectPath(Rectangle rect, int radius)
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

        /// <summary>
        /// Draws a clean HUD border for a Panel.
        /// Call from a Panel.Paint event.
        /// </summary>
        public static void PaintHudPanelBorder(Panel p, PaintEventArgs e, Color borderColor, int radius)
        {
            if (p == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = GetRoundRectPath(
                       new Rectangle(1, 1, p.Width - 3, p.Height - 3),
                       radius))
            using (Pen pen = new Pen(borderColor, 2))
            {
                pen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Draws a glow + core border for a PictureBox.
        /// Call from PictureBox.Paint.
        /// </summary>
        public static void PaintPictureBoxGlow(PictureBox pb, PaintEventArgs e, Color borderColor)
        {
            if (pb == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rOuter = new Rectangle(1, 1, pb.Width - 3, pb.Height - 3);
            Rectangle rInner = new Rectangle(3, 3, pb.Width - 7, pb.Height - 7);

            using (Pen glow = new Pen(Color.FromArgb(90, borderColor), 5))
            using (Pen core = new Pen(borderColor, 2))
            {
                glow.Alignment = PenAlignment.Inset;
                core.Alignment = PenAlignment.Inset;

                e.Graphics.DrawRectangle(glow, rOuter);
                e.Graphics.DrawRectangle(core, rInner);
            }
        }
    }
}

