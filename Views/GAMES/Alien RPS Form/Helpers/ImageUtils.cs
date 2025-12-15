using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.Helpers
{
        public static class ImageUtils
        {
            // draws the cyan HUD glow border around pictureboxes
            public static void PaintPictureGlow(object sender, PaintEventArgs e)
            {
                PictureBox pb = sender as PictureBox;
                if (pb == null) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rOuter = new Rectangle(1, 1, pb.Width - 3, pb.Height - 3);
                Rectangle rInner = new Rectangle(3, 3, pb.Width - 7, pb.Height - 7);

                using (Pen glow = new Pen(Color.FromArgb(90, 67, 222, 202), 5))
                using (Pen core = new Pen(Color.FromArgb(67, 222, 202), 2))
                {
                    glow.Alignment = PenAlignment.Inset;
                    core.Alignment = PenAlignment.Inset;

                    e.Graphics.DrawRectangle(glow, rOuter);
                    e.Graphics.DrawRectangle(core, rInner);
                }
            }

            // makes a panel rounded
            public static void RoundPanel(Panel p, int radius)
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

            // opacity helper for disabling powerups
            public static Image SetOpacity(Image image, float opacity)
            {
                if (image == null) return null;

                Bitmap bmp = new Bitmap(image.Width, image.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ColorMatrix cm = new ColorMatrix();
                    cm.Matrix33 = opacity;
                    ia.SetColorMatrix(cm);

                    g.DrawImage(
                        image,
                        new Rectangle(0, 0, bmp.Width, bmp.Height),
                        0, 0, bmp.Width, bmp.Height,
                        GraphicsUnit.Pixel,
                        ia
                    );
                }
                return bmp;
            }
        }
    }
