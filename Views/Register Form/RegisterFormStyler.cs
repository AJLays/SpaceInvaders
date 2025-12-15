using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace SpaceInvaders
{
    /// <summary>
    /// Register form styling aligned to LoginFormStyler visuals (same HUD card, title plate, neon inputs, and pulse button).
    /// </summary>
    public static class RegisterFormStyler
    {
        private static Timer pulseTimer;
        private static float pulse = 0f;
        private static bool pulseUp = true;
        private static float lightSweepPosition = -1f;

        public static void SetupStaticUI(
            Button btnRegister,
            Button btnBackToLogin,
            params Panel[] inputPanels)
        {
            // Register button = same as Login button look
            btnRegister.BackColor = ColorTranslator.FromHtml("#4FFFEA");
            btnRegister.ForeColor = ColorTranslator.FromHtml("#07161C");
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Height = 58;
            btnRegister.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            btnRegister.Cursor = Cursors.Hand;

            btnRegister.MouseEnter += (s, e) => btnRegister.BackColor = ColorTranslator.FromHtml("#1FE0CA");
            btnRegister.MouseLeave += (s, e) => btnRegister.BackColor = ColorTranslator.FromHtml("#4FFFEA");

            // Back button = HUD bar style (matches screenshot and theme)
            if (btnBackToLogin != null)
            {
                btnBackToLogin.Visible = true;
                btnBackToLogin.BackColor = ColorTranslator.FromHtml("#021821");
                btnBackToLogin.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
                btnBackToLogin.FlatStyle = FlatStyle.Flat;
                btnBackToLogin.FlatAppearance.BorderSize = 2;
                btnBackToLogin.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                btnBackToLogin.Height = 46;
                btnBackToLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                btnBackToLogin.Cursor = Cursors.Hand;

                btnBackToLogin.MouseEnter += (s, e) =>
                {
                    btnBackToLogin.ForeColor = ColorTranslator.FromHtml("#CAF7F7");
                    btnBackToLogin.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#CAF7F7");
                };
                btnBackToLogin.MouseLeave += (s, e) =>
                {
                    btnBackToLogin.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
                    btnBackToLogin.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                };
            }

            // Inputs = same neon border and padding as Login
            foreach (var p in inputPanels)
            {
                StyleInputPanel(p);

                p.Paint -= DrawNeonBorder;
                p.Paint += DrawNeonBorder;
            }

            // Pulse animation (same vibe as login)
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

                    btnRegister.BackColor = Color.FromArgb(r, g, b);
                };
                pulseTimer.Start();
            }
        }

        public static Panel ApplyRuntimeTweaks(
            Form form,
            Panel pnlCard,
            Panel shadow,
            Control lblTitle,
            Panel pnlUsername,
            Panel pnlEmail,
            Panel pnlPassword,
            Panel pnlFirstName,
            Panel pnlLastName,
            Panel pnlAge,
            Panel pnlContact,
            Button btnRegister,
            Button btnBackToLogin,
            TextBox txtUsername,
            TextBox txtEmail,
            TextBox txtPassword,
            TextBox txtFirstName,
            TextBox txtLastName,
            TextBox txtAge,
            TextBox txtContact)
        {
            // Size + center like Login
            pnlCard.Width = (int)(form.ClientSize.Width * 0.60);
            pnlCard.Height = (int)(form.ClientSize.Height * 0.70);
            if (pnlCard.Width < 760) pnlCard.Width = 760;
            if (pnlCard.Height < 580) pnlCard.Height = 580;

            CenterCard(form, pnlCard);

            pnlCard.BackColor = ColorTranslator.FromHtml("#021821");
            pnlCard.Paint -= DrawHudCard;
            pnlCard.Paint += DrawHudCard;

            shadow = EnsureShadow(form, pnlCard, shadow);
            UpdateShadow(pnlCard, shadow);

            // Title block (same as login, but supports 2 lines)
            int marginLR = 28;
            int marginTop = 30;
            int titleHeight = 110;

            bool manual = (lblTitle.Tag != null && lblTitle.Tag.ToString() == "MANUAL");
            if (!manual)
            {
                lblTitle.Left = marginLR;
                lblTitle.Top = marginTop;
                lblTitle.Width = pnlCard.Width - (marginLR * 2);
                lblTitle.Height = titleHeight;
            }

            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            if (lblTitle is Label titleLabel)
            {
                titleLabel.AutoSize = false;
                titleLabel.TextAlign = ContentAlignment.MiddleCenter;
                titleLabel.BackColor = ColorTranslator.FromHtml("#021821");
                titleLabel.ForeColor = ColorTranslator.FromHtml("#7DF7F3");

                try { titleLabel.Font = new Font("Orbitron", 30F, FontStyle.Bold); }
                catch { titleLabel.Font = new Font("Bahnschrift SemiBold", 28F, FontStyle.Bold); }

                titleLabel.BorderStyle = BorderStyle.None;

                titleLabel.Paint -= DrawEnhancedTitlePlate;
                titleLabel.Paint += DrawEnhancedTitlePlate;
            }

            // Layout
            int sidePadding = 70;
            int fullWidth = pnlCard.Width - (sidePadding * 2);

            int colGap = 14;
            int colWidth = (fullWidth - colGap) / 2;

            // Standard sizes
            Panel[] fullPanels = { pnlUsername, pnlEmail, pnlPassword };
            foreach (var p in fullPanels)
            {
                p.Width = fullWidth;
                p.Height = 58;
                p.Left = sidePadding;
            }

            Panel[] leftPanels = { pnlFirstName, pnlAge };
            Panel[] rightPanels = { pnlLastName, pnlContact };
            for (int i = 0; i < leftPanels.Length; i++)
            {
                leftPanels[i].Width = colWidth;
                leftPanels[i].Height = 58;
                leftPanels[i].Left = sidePadding;

                rightPanels[i].Width = colWidth;
                rightPanels[i].Height = 58;
                rightPanels[i].Left = sidePadding + colWidth + colGap;
            }

            btnRegister.Width = fullWidth;
            btnRegister.Height = 58;
            btnRegister.Left = sidePadding;

            btnBackToLogin.Width = fullWidth;
            btnBackToLogin.Left = sidePadding;

            int gap1 = 24;
            int gap2 = 14;
            int gap3 = 16;
            int gapButtons = 18;

            int currentTop = lblTitle.Bottom + gap1;

            pnlUsername.Top = currentTop;
            currentTop = pnlUsername.Bottom + gap2;

            pnlFirstName.Top = currentTop;
            pnlLastName.Top = currentTop;
            currentTop = pnlFirstName.Bottom + gap2;

            pnlEmail.Top = currentTop;
            currentTop = pnlEmail.Bottom + gap2;

            pnlPassword.Top = currentTop;
            currentTop = pnlPassword.Bottom + gap2;

            pnlAge.Top = currentTop;
            pnlContact.Top = currentTop;
            currentTop = pnlAge.Bottom + gapButtons;

            btnRegister.Top = currentTop;
            btnBackToLogin.Top = btnRegister.Bottom + gap3;

            // Pull up if overflow
            int bottomPadding = 34;
            int maxBottom = pnlCard.Height - bottomPadding;
            if (btnBackToLogin.Bottom > maxBottom)
            {
                int pullUp = btnBackToLogin.Bottom - maxBottom;
                pnlUsername.Top -= pullUp;
                pnlFirstName.Top -= pullUp;
                pnlLastName.Top -= pullUp;
                pnlEmail.Top -= pullUp;
                pnlPassword.Top -= pullUp;
                pnlAge.Top -= pullUp;
                pnlContact.Top -= pullUp;
                btnRegister.Top -= pullUp;
                btnBackToLogin.Top -= pullUp;
            }

            // Textbox alignment + style
            AlignInPanel(txtUsername, pnlUsername);
            AlignInPanel(txtEmail, pnlEmail);
            AlignInPanel(txtPassword, pnlPassword);
            AlignInPanel(txtFirstName, pnlFirstName);
            AlignInPanel(txtLastName, pnlLastName);
            AlignInPanel(txtAge, pnlAge);
            AlignInPanel(txtContact, pnlContact);

            StyleTextBox(txtUsername);
            StyleTextBox(txtEmail);
            StyleTextBox(txtPassword);
            StyleTextBox(txtFirstName);
            StyleTextBox(txtLastName);
            StyleTextBox(txtAge);
            StyleTextBox(txtContact);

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

            using (LinearGradientBrush bgBrush = new LinearGradientBrush(plate, bgTop, bgBottom, 90f))
                g.FillRectangle(bgBrush, plate);

            using (SolidBrush innerFill = new SolidBrush(ColorTranslator.FromHtml("#021821")))
                g.FillRectangle(innerFill, inner);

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
                g.DrawLine(topLight, plate.Left + 6, plate.Top + 4, plate.Right - 6, plate.Top + 4);

            using (Pen bottomShade = new Pen(Color.FromArgb(200, 0, 0, 0), 6))
                g.DrawLine(bottomShade, plate.Left + 6, plate.Bottom - 3, plate.Right - 6, plate.Bottom - 3);

            // Multi-line text spacing like the login screenshot
            string raw = (lbl.Text ?? "SPACE INVADERS").ToUpperInvariant();
            string[] lines = raw.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                // compute vertical layout
                float lineHeight = lbl.Font.GetHeight(g) * 1.05f;
                float totalHeight = lines.Length * lineHeight;
                float startY = (lbl.Height - totalHeight) / 2f;

                int glowAlpha = (int)(pulse * 255);

                for (int li = 0; li < lines.Length; li++)
                {
                    string spaced = string.Join(" ", lines[li].ToCharArray());
                    RectangleF lineRect = new RectangleF(0, startY + (li * lineHeight), lbl.Width, lineHeight);

                    for (int i = 5; i >= 1; i--)
                    {
                        using (Brush shadowBrush = new SolidBrush(Color.FromArgb(60 / i, 0, 0, 0)))
                            g.DrawString(spaced, lbl.Font, shadowBrush, new RectangleF(i, lineRect.Y + i + 2, lbl.Width, lineHeight), sf);
                    }

                    using (Brush glowBrush = new SolidBrush(Color.FromArgb(glowAlpha, glowBase)))
                        g.DrawString(spaced, lbl.Font, glowBrush, lineRect, sf);

                    using (Brush textBrush = new SolidBrush(Color.FromArgb(230, glowBase)))
                        g.DrawString(spaced, lbl.Font, textBrush, lineRect, sf);
                }
            }

            // Light sweep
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
            if (sender is not Panel card) return;

            Graphics g = e.Graphics;

            // Always clear full surface first
            g.Clear(card.BackColor);
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle outer = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            Rectangle inner = Rectangle.Inflate(outer, -10, -10);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                inner,
                Color.FromArgb(255, 0, 27, 35),
                Color.FromArgb(255, 0, 12, 20),
                45f))
            {
                g.FillRectangle(bgBrush, inner);
            }

            // No AA for glow borders (prevents fringe)
            g.SmoothingMode = SmoothingMode.None;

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

            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen innerPen = new Pen(Color.FromArgb(230, 79, 255, 234), 2))
            {
                innerPen.Alignment = PenAlignment.Inset;
                g.DrawRectangle(innerPen, inner);
            }

            DrawGlowingCorners(g, outer, Color.FromArgb(200, 79, 255, 234), 30, 5);

            using (Pen topHighlight = new Pen(Color.FromArgb(120, 255, 255, 255), 4))
            {
                g.DrawLine(topHighlight, outer.Left + 5, outer.Top + 4, outer.Right - 5, outer.Top + 4);
                g.DrawLine(topHighlight, outer.Left + 5, outer.Top + 4, outer.Left + 5, outer.Bottom - 5);
            }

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

        private static Panel EnsureShadow(Form form, Panel pnlCard, Panel shadow)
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

        private static void UpdateShadow(Panel pnlCard, Panel shadow)
        {

            if (shadow == null) return;
            shadow.Size = pnlCard.Size;
            shadow.Location = new Point(pnlCard.Left + 12, pnlCard.Top + 12);
            shadow.SendToBack();
            pnlCard.BringToFront();

         
        }

        public static void SetPlaceholder(TextBox tb, string placeholder, bool isPassword = false)
        {
            tb.Text = placeholder;
            tb.ForeColor = Color.Gray;
            tb.UseSystemPasswordChar = false;

            tb.Enter += (s, e) =>
            {
                if (tb.Text == placeholder)
                {
                    tb.Text = "";
                    tb.ForeColor = ColorTranslator.FromHtml("#E6FFF9");
                    if (isPassword) tb.UseSystemPasswordChar = true;
                }
            };

            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = placeholder;
                    tb.ForeColor = Color.Gray;
                    if (isPassword) tb.UseSystemPasswordChar = false;
                }
            };
        }

        public static void Dispose()
        {
            pulseTimer?.Stop();
            pulseTimer?.Dispose();
            pulseTimer = null;
        }
    }
}
