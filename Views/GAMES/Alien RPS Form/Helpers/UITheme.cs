using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceInvaders.Views.Alien_RPS_Form.Helpers
{
        public static class UITheme
        {
            /// <summary>
            /// HUD button styling with full color set (matches your 9-arg call).
            /// </summary>
            public static void SetupHudButton(
                Button b,
                Color borderColor,
                Color backColor,
                Color foreColor,
                Color hoverTint,
                Color pressTint,
                Color disabledBack,
                Color disabledFore,
                Color disabledBorder)
            {
                if (b == null) return;

                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 2;
                b.FlatAppearance.BorderColor = borderColor;
                b.BackColor = backColor;
                b.ForeColor = foreColor;
                b.Cursor = Cursors.Hand;

                b.EnabledChanged += (s, e) =>
                {
                    if (!b.Enabled)
                    {
                        b.BackColor = disabledBack;
                        b.ForeColor = disabledFore;
                        b.FlatAppearance.BorderColor = disabledBorder;
                    }
                    else
                    {
                        b.BackColor = backColor;
                        b.ForeColor = foreColor;
                        b.FlatAppearance.BorderColor = borderColor;
                    }
                };

                b.MouseEnter += (s, e) => { if (b.Enabled) b.BackColor = hoverTint; };
                b.MouseLeave += (s, e) => { if (b.Enabled) b.BackColor = backColor; };
                b.MouseDown += (s, e) => { if (b.Enabled) b.BackColor = pressTint; };
                b.MouseUp += (s, e) => { if (b.Enabled) b.BackColor = hoverTint; };

                // apply initial enabled state
                if (!b.Enabled)
                {
                    b.BackColor = disabledBack;
                    b.ForeColor = disabledFore;
                    b.FlatAppearance.BorderColor = disabledBorder;
                }
            }
        }
    }
