using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace SpaceInvaders
{
    public static class LoginFormStyler
    {
        private static Timer pulseTimer;
        private static float pulse = 0f;
        private static bool pulseUp = true;
        private static float lightSweepPosition = -1f;

        public static void SetupStaticUI(
            Button btnLogin,
            Label lblRegister,
            Panel panelUsername,
            Panel panelPass)
        {
            btnLogin.BackColor = ColorTranslator.FromHtml("#4FFFEA");
            btnLogin.ForeColor = ColorTranslator.FromHtml("#07161C");
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Height = 56;
            btnLogin.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.MouseEnter += (s, e) =>
                btnLogin.BackColor = ColorTranslator.FromHtml("#1FE0CA");
            btnLogin.MouseLeave += (s, e) =>
                btnLogin.BackColor = ColorTranslator.FromHtml("#4FFFEA");

            StyleInputPanel(panelUsername);
            StyleInputPanel(panelPass);

            panelUsername.Paint -= DrawNeonBorder;
            panelPass.Paint -= DrawNeonBorder;
            panelUsername.Paint += DrawNeonBorder;
            panelPass.Paint += DrawNeonBorder;

            lblRegister.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
            lblRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblRegister.MouseEnter += (s, e) =>
                lblRegister.ForeColor = ColorTranslator.FromHtml("#CAF7F7");
            lblRegister.MouseLeave += (s, e) =>
                lblRegister.ForeColor = ColorTranslator.FromHtml("#7DDDD9");

            if (pulseTimer == null)
            {
                pulseTimer = new Timer { Interval = 30 };
                pulseTimer.Tick += (s, e) =>
                {
                    pulse += pulseUp ? 0.035f : -0.035f;
                    if (pulse >= 1f) pulseUp = false;
                    if (pulse <= 0f) pulseUp = true;

                    lightSweepPosition += 0.03f;
                    if (lightSweepPosition > 2f) lightSweepPosition = -1f;

                    int r = 79 + (int)(pulse * 40);
                    int g = 254 - (int)(pulse * 50);
                    int b = 234 - (int)(pulse * 30);
                    btnLogin.BackColor = Color.FromArgb(r, g, b);
                };
                pulseTimer.Start();
            }
        }

        public static Panel ApplyRuntimeTweaks(
            Form form,
            Panel pnlCard,
            Panel? shadow,
            Control lblTitle,
            Panel panelUsername,
            Panel panelPass,
            Button btnLogin,
            Label lblRegister,
            TextBox txtUsername,
            TextBox txtPassword,
            Label ForgotPasswordlbl)
        {
            pnlCard.Width = (int)(form.ClientSize.Width * 0.6);
            pnlCard.Height = (int)(form.ClientSize.Height * 0.52);
            if (pnlCard.Width < 730) pnlCard.Width = 730;
            if (pnlCard.Height < 430) pnlCard.Height = 430;

            CenterCard(form, pnlCard);

            pnlCard.BackColor = ColorTranslator.FromHtml("#021821");
            pnlCard.Paint -= DrawHudCard;
            pnlCard.Paint += DrawHudCard;

            shadow = EnsureShadow(form, pnlCard, shadow);
            UpdateShadow(pnlCard, shadow);

            int marginLR = 28;
            int marginTop = 50;
            int heightTitle = 95;

            bool manual = (lblTitle.Tag != null && lblTitle.Tag.ToString() == "MANUAL");
            if (!manual)
            {
                lblTitle.Left = marginLR;
                lblTitle.Top = marginTop;
                lblTitle.Width = pnlCard.Width - (marginLR * 2);
                lblTitle.Height = heightTitle;
            }

            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            if (lblTitle is Label titleLabel)
            {
                titleLabel.AutoSize = false;
                titleLabel.TextAlign = ContentAlignment.MiddleCenter;

                titleLabel.BackColor = ColorTranslator.FromHtml("#021821");
                titleLabel.ForeColor = ColorTranslator.FromHtml("#7DF7F3");

                try
                {
                    titleLabel.Font = new Font("Orbitron", 38F, FontStyle.Bold);
                }
                catch
                {
                    titleLabel.Font = new Font("Bahnschrift SemiBold", 36F, FontStyle.Bold);
                }

                titleLabel.BorderStyle = BorderStyle.None;
                titleLabel.Paint -= DrawEnhancedTitlePlate;
                titleLabel.Paint += DrawEnhancedTitlePlate;
            }

            ForgotPasswordlbl.BackColor = pnlCard.BackColor;
            lblRegister.BackColor = pnlCard.BackColor;
            ForgotPasswordlbl.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
            ForgotPasswordlbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRegister.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
            lblRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            int sidePadding = 70;
            int fullWidth = pnlCard.Width - (sidePadding * 2);

            panelUsername.Width = fullWidth;
            panelUsername.Height = 58;
            panelPass.Width = fullWidth;
            panelPass.Height = 58;
            btnLogin.Width = fullWidth;
            btnLogin.Height = 58;

            int gap1 = 34;
            int gap2 = 22;
            int gap3 = 14;
            int gap4 = 28;
            int gap5 = 18;

            panelUsername.Left = sidePadding;
            panelUsername.Top = lblTitle.Bottom + gap1;

            panelPass.Left = sidePadding;
            panelPass.Top = panelUsername.Bottom + gap2;

            ForgotPasswordlbl.Left = sidePadding;
            ForgotPasswordlbl.Top = panelPass.Bottom + gap3;

            btnLogin.Left = sidePadding;
            btnLogin.Top = ForgotPasswordlbl.Bottom + gap4;

            lblRegister.Left = (pnlCard.Width - lblRegister.Width) / 2;
            lblRegister.Top = btnLogin.Bottom + gap5 + 10;

            int bottomPadding = 38;
            int maxBottom = pnlCard.Height - bottomPadding;
            if (lblRegister.Bottom > maxBottom)
            {
                int pullUp = lblRegister.Bottom - maxBottom;
                panelUsername.Top -= pullUp;
                panelPass.Top -= pullUp;
                ForgotPasswordlbl.Top -= pullUp;
                btnLogin.Top -= pullUp;
                lblRegister.Top -= pullUp;
            }

            AlignInPanel(txtUsername, panelUsername);
            AlignInPanel(txtPassword, panelPass);

            StyleTextBox(txtUsername);
            StyleTextBox(txtPassword);

            return shadow;
        }

        private static void DrawEnhancedTitlePlate(object sender, PaintEventArgs e)
        {
            if (sender is not Label lbl) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle plate = new Rectangle(2, 2, lbl.Width - 5, lbl.Height - 5);
            Rectangle inner = new Rectangle(10, 12, lbl.Width - 21, lbl.Height - 24);

            Color glowBase = ColorTranslator.FromHtml("#4FFFEA");
            Color bgTop = ColorTranslator.FromHtml("#062F39");
            Color bgBottom = ColorTranslator.FromHtml("#011518");
            Color lightSweepColor = Color.FromArgb(180, 255, 255, 255);

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(plate, bgTop, bgBottom, 90f))
            {
                g.FillRectangle(bgBrush, plate);
            }

            using (SolidBrush innerFill = new SolidBrush(ColorTranslator.FromHtml("#021821")))
            {
                g.FillRectangle(innerFill, inner);
            }

            for (int i = 4; i <= 10; i += 2)
            {
                int alpha = 60 - (i * 5);
                if (alpha < 0) alpha = 0;
                using (Pen glowPen = new Pen(Color.FromArgb(alpha, glowBase), i))
                {
                    glowPen.Alignment = PenAlignment.Inset;
                    g.DrawRectangle(glowPen, plate);
                }
            }

            using (Pen sharpPen = new Pen(Color.FromArgb(240, glowBase), 2))
            {
                sharpPen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(sharpPen, inner);
            }

            using (Pen topLight = new Pen(Color.FromArgb(150, 255, 255, 255), 5))
            {
                g.DrawLine(topLight, plate.Left + 6, plate.Top + 4, plate.Right - 6, plate.Top + 4);
            }

            using (Pen bottomShade = new Pen(Color.FromArgb(200, 0, 0, 0), 6))
            {
                g.DrawLine(bottomShade, plate.Left + 6, plate.Bottom - 3, plate.Right - 6, plate.Bottom - 3);
            }

            string textRaw = (lbl.Text ?? "SPACE INVADERS").ToUpperInvariant();
            string spaced = string.Join(" ", textRaw.ToCharArray());

            float glowIntensity = pulse;
            int glowAlpha = (int)(glowIntensity * 255);

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                for (int i = 5; i >= 1; i--)
                {
                    using (Brush shadowBrush = new SolidBrush(Color.FromArgb(60 / i, 0, 0, 0)))
                    {
                        g.DrawString(spaced, lbl.Font, shadowBrush, new RectangleF(i, i + 3, lbl.Width, lbl.Height), sf);
                    }
                }

                using (Brush glowBrush = new SolidBrush(Color.FromArgb(glowAlpha, glowBase)))
                {
                    g.DrawString(spaced, lbl.Font, glowBrush, new RectangleF(0, 0, lbl.Width, lbl.Height), sf);
                }

                using (Brush textBrush = new SolidBrush(Color.FromArgb(230, glowBase)))
                {
                    g.DrawString(spaced, lbl.Font, textBrush, new RectangleF(0, 0, lbl.Width, lbl.Height), sf);
                }
            }

            int sweepWidth = lbl.Width / 3;
            int sweepX = (int)(lightSweepPosition * lbl.Width);
            Rectangle sweepRect = new Rectangle(sweepX, plate.Top + 5, sweepWidth, plate.Height - 10);

            using (LinearGradientBrush sweepBrush = new LinearGradientBrush(
                sweepRect,
                Color.FromArgb(0, 255, 255, 255),
                Color.FromArgb(140, 255, 255, 255),
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(sweepBrush, sweepRect);
            }
        }

        private static void DrawHudCard(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            if (card == null) return;

            Graphics g = e.Graphics;

            // Always clear full surface first
            g.Clear(card.BackColor);
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // ✅ Pull everything 1px inward to avoid AA fringe on top/left
            Rectangle outer = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            Rectangle inner = Rectangle.Inflate(outer, -10, -10);

            // Fill inner background
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                inner,
                Color.FromArgb(255, 0, 27, 35),
                Color.FromArgb(255, 0, 12, 20),
                45f))
            {
                g.FillRectangle(bgBrush, inner);
            }

            // ✅ NO AntiAlias for the outer glow borders (prevents grey fringe)
            g.SmoothingMode = SmoothingMode.None;

            // Outer glowing border layers (same thickness on all sides)
            for (int size = 2; size <= 10; size += 2)
            {
                int alpha = 100 - size * 7;
                if (alpha < 0) alpha = 0;

                using (Pen neonPen = new Pen(Color.FromArgb(alpha, 79, 255, 234), size))
                {
                    neonPen.Alignment = PenAlignment.Inset;
                    g.DrawRectangle(neonPen, outer);
                }
            }

            // Back to AntiAlias for inner details/corners
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen innerPen = new Pen(Color.FromArgb(230, 79, 255, 234), 2))
            {
                innerPen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(innerPen, inner);
            }

            // Glowing corners
            DrawGlowingCorners(g, outer, Color.FromArgb(200, 79, 255, 234), 30, 5);

            // Top highlight lines
            using (Pen topHighlight = new Pen(Color.FromArgb(120, 255, 255, 255), 4))
            {
                g.DrawLine(topHighlight, outer.Left + 5, outer.Top + 4, outer.Right - 5, outer.Top + 4);
                g.DrawLine(topHighlight, outer.Left + 5, outer.Top + 4, outer.Left + 5, outer.Bottom - 5);
            }

            // Bottom shadow lines
            using (Pen bottomShade = new Pen(Color.FromArgb(180, 0, 0, 0), 6))
            {
                g.DrawLine(bottomShade, outer.Left + 5, outer.Bottom - 5, outer.Right - 5, outer.Bottom - 5);
                g.DrawLine(bottomShade, outer.Right - 5, outer.Top + 4, outer.Right - 5, outer.Bottom - 5);
            }
        }

        private static void DrawGlowingCorners(Graphics g, Rectangle bounds, Color baseColor, int length, int thickness)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // IMPORTANT: Right/Bottom are outside the drawable area by 1px in GDI+
            int right = bounds.Right - 1;
            int bottom = bounds.Bottom - 1;

            for (int glowLayer = thickness + 2; glowLayer >= thickness; glowLayer--)
            {
                int alpha = 50 + (glowLayer - thickness) * 40;
                using Pen glowPen = new Pen(Color.FromArgb(alpha, baseColor), glowLayer)
                {
                    Alignment = PenAlignment.Inset
                };

                // Top-left
                g.DrawLine(glowPen, bounds.Left, bounds.Top, bounds.Left + length, bounds.Top);
                g.DrawLine(glowPen, bounds.Left, bounds.Top, bounds.Left, bounds.Top + length);

                // Top-right
                g.DrawLine(glowPen, right, bounds.Top, right - length, bounds.Top);
                g.DrawLine(glowPen, right, bounds.Top, right, bounds.Top + length);

                // Bottom-left
                g.DrawLine(glowPen, bounds.Left, bottom, bounds.Left + length, bottom);
                g.DrawLine(glowPen, bounds.Left, bottom, bounds.Left, bottom - length);

                // Bottom-right
                g.DrawLine(glowPen, right, bottom, right - length, bottom);
                g.DrawLine(glowPen, right, bottom, right, bottom - length);
            }
        }

        private static void StyleInputPanel(Panel p)
        {
            p.BackColor = ColorTranslator.FromHtml("#021821");
            p.Padding = new Padding(14, 0, 14, 0);
        }

        private static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.None;
            t.BackColor = ColorTranslator.FromHtml("#021821");
            t.ForeColor = ColorTranslator.FromHtml("#9EF9F3");
            t.Font = new Font("Segoe UI", 13F);
        }

        private static void DrawNeonBorder(object sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // Helps avoid edge artifacts if the panel background ever peeks through
            e.Graphics.Clear(p.BackColor);

            using Pen pen = new Pen(ColorTranslator.FromHtml("#4FFFEA"), 2)
            {
                Alignment = PenAlignment.Inset
            };

            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        }

        private static void AlignInPanel(TextBox tb, Panel p)
        {
            tb.AutoSize = false;
            tb.Height = 30;
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb.Top = (p.Height - tb.Height) / 2;
            tb.Left = p.Padding.Left;
            int w = p.ClientSize.Width - p.Padding.Horizontal;
            if (w > 0) tb.Width = w;
        }

        private static void CenterCard(Form form, Panel pnlCard)
        {
            pnlCard.Left = (form.ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (form.ClientSize.Height - pnlCard.Height) / 2;
        }

        private static Panel? EnsureShadow(Form form, Panel pnlCard, Panel? shadow)
        {
            if (shadow == null)
            {
                shadow = new Panel
                {
                    Size = pnlCard.Size,
                    BackColor = Color.FromArgb(140, 0, 0, 0),
                    Enabled = false
                };
                form.Controls.Add(shadow);
                shadow.SendToBack();
            }
            return shadow;
        }

        private static void UpdateShadow(Panel pnlCard, Panel? shadow)
        {
            if (shadow == null) return;
            shadow.Size = pnlCard.Size;
            shadow.Location = new Point(pnlCard.Left + 12, pnlCard.Top + 12);
            shadow.SendToBack();
            pnlCard.BringToFront();
        }

        public static void Dispose()
        {
            pulseTimer?.Stop();
            pulseTimer?.Dispose();
        }
    }
}
