using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.Helpers
{
    public static class PictureBoxButtonStates
    {
        /// <summary>
        /// Applies hover/press/disabled visual state to a PictureBox.
        /// </summary>
        public static void ApplyState(
            PictureBox pb,
            Size originalSize,
            Point originalLoc,
            Color baseBack,
            Color hoverBack,
            Color pressBack,
            bool hovered,
            bool pressed)
        {
            if (pb == null) return;

            pb.Size = originalSize;
            pb.Location = originalLoc;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(20, 20, 20);
                return;
            }

            pb.BackColor = baseBack;

            if (hovered)
            {
                int pop = 6;
                pb.Size = new Size(originalSize.Width + pop, originalSize.Height + pop);
                pb.Location = new Point(originalLoc.X - pop / 2, originalLoc.Y - pop / 2);
                pb.BackColor = hoverBack;
            }

            if (pressed)
            {
                int push = 2;
                pb.Size = new Size(pb.Size.Width - push, pb.Size.Height - push);
                pb.Location = new Point(pb.Location.X + push / 2, pb.Location.Y + push / 2);
                pb.BackColor = pressBack;
            }

            pb.Invalidate();
        }
    }
}
