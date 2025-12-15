using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using Font = System.Drawing.Font;

namespace SpaceInvaders
{
    public static class ForgotPasswordFormStyler
    {
        private static Timer pulseTimer;
        private static float pulse = 0f;
        private static bool pulseUp = true;
        private static float lightSweepPosition = -1f;

        public static void SetupStaticUI(
            Button btnReset,
            Button btnBackToLogin,
            Button btnSendCode,
            Button btnVerifyCode,
            params Panel[] inputPanels)
        {
            // Primary
            btnReset.BackColor = ColorTranslator.FromHtml("#4FFFEA");
            btnReset.ForeColor = ColorTranslator.FromHtml("#07161C");
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Height = 54;
            btnReset.Font = new Font("Segoe UI Black", 13F, FontStyle.Bold);
            btnReset.Cursor = Cursors.Hand;

            btnReset.MouseEnter += (s, e) => btnReset.BackColor = ColorTranslator.FromHtml("#1FE0CA");
            btnReset.MouseLeave += (s, e) => btnReset.BackColor = ColorTranslator.FromHtml("#4FFFEA");

            // Secondary
            if (btnBackToLogin != null)
            {
                btnBackToLogin.BackColor = ColorTranslator.FromHtml("#021821");
                btnBackToLogin.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
                btnBackToLogin.FlatStyle = FlatStyle.Flat;
                btnBackToLogin.FlatAppearance.BorderSize = 2;
                btnBackToLogin.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
                btnBackToLogin.Height = 44;
                btnBackToLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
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

            StyleMiniHudButton(btnSendCode);
            StyleMiniHudButton(btnVerifyCode);

            foreach (var p in inputPanels)
            {
                p.BackColor = ColorTranslator.FromHtml("#021821");
                p.Padding = new Padding(12, 0, 12, 0);

                p.Paint -= DrawNeonBorder;
                p.Paint += DrawNeonBorder;
            }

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

                    btnReset.BackColor = Color.FromArgb(r, g, b);
                };
                pulseTimer.Start();
            }
        }

        private static void StyleMiniHudButton(Button b)
        {
            if (b == null) return;

            b.BackColor = ColorTranslator.FromHtml("#021821");
            b.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            b.MouseEnter += (s, e) =>
            {
                b.ForeColor = ColorTranslator.FromHtml("#CAF7F7");
                b.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#CAF7F7");
            };
            b.MouseLeave += (s, e) =>
            {
                b.ForeColor = ColorTranslator.FromHtml("#7DDDD9");
                b.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#4FFFEA");
            };
        }

        public static void ApplyRuntimeTweaks(
            Form form,
            Panel pnlCard,
            Control lblTitle,
            Panel pnlEmail,
            Panel pnlCodeRow,
            Panel pnlCode,
            Panel pnlNewPassword,
            Panel pnlConfirmPassword,
            Button btnSendCode,
            Button btnVerifyCode,
            Button btnResetPassword,
            Button btnBackToLogin,
            TextBox txtEmail,
            TextBox txtCode,
            TextBox txtNewPassword,
            TextBox txtConfirmPassword)
        {
            // ✅ smaller “red box” sizing
            pnlCard.Width = (int)(form.ClientSize.Width * 0.48);
            pnlCard.Height = (int)(form.ClientSize.Height * 0.56);
            if (pnlCard.Width < 660) pnlCard.Width = 660;
            if (pnlCard.Height < 460) pnlCard.Height = 460;

            pnlCard.Left = (form.ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (form.ClientSize.Height - pnlCard.Height) / 2;

            pnlCard.BackColor = ColorTranslator.FromHtml("#021821");
            pnlCard.Paint -= DrawHudCard;
            pnlCard.Paint += DrawHudCard;

            // Title tighter
            int marginLR = 22;
            int marginTop = 20;
            int titleHeight = 86;

            lblTitle.Left = marginLR;
            lblTitle.Top = marginTop;
            lblTitle.Width = pnlCard.Width - (marginLR * 2);
            lblTitle.Height = titleHeight;

            int sidePadding = 54;
            int fullWidth = pnlCard.Width - (sidePadding * 2);

            int rowH = 54;

            pnlEmail.Left = sidePadding;
            pnlEmail.Width = fullWidth;
            pnlEmail.Height = rowH;

            pnlCodeRow.Left = sidePadding;
            pnlCodeRow.Width = fullWidth;
            pnlCodeRow.Height = rowH;

            int gap = 10;
            int btnW = 118; // slimmer for compact shape

            pnlCode.Left = 0;
            pnlCode.Height = rowH;
            pnlCode.Width = fullWidth - (btnW * 2) - (gap * 2);
            if (pnlCode.Width < 250) pnlCode.Width = 250;

            btnSendCode.Width = btnW;
            btnSendCode.Height = rowH;
            btnSendCode.Left = pnlCode.Right + gap;

            btnVerifyCode.Width = btnW;
            btnVerifyCode.Height = rowH;
            btnVerifyCode.Left = btnSendCode.Right + gap;

            pnlNewPassword.Left = sidePadding;
            pnlNewPassword.Width = fullWidth;
            pnlNewPassword.Height = rowH;

            pnlConfirmPassword.Left = sidePadding;
            pnlConfirmPassword.Width = fullWidth;
            pnlConfirmPassword.Height = rowH;

            btnResetPassword.Left = sidePadding;
            btnResetPassword.Width = fullWidth;
            btnResetPassword.Height = 54;

            btnBackToLogin.Left = sidePadding;
            btnBackToLogin.Width = fullWidth;

            // ✅ compressed spacing
            int top = lblTitle.Bottom + 14;
            int gapY = 12;

            pnlEmail.Top = top;
            pnlCodeRow.Top = pnlEmail.Bottom + gapY;
            pnlNewPassword.Top = pnlCodeRow.Bottom + gapY;
            pnlConfirmPassword.Top = pnlNewPassword.Bottom + gapY;
            btnResetPassword.Top = pnlConfirmPassword.Bottom + 14;
            btnBackToLogin.Top = btnResetPassword.Bottom + 12;

            AlignInPanel(txtEmail, pnlEmail);
            AlignInPanel(txtCode, pnlCode);
            AlignInPanel(txtNewPassword, pnlNewPassword);
            AlignInPanel(txtConfirmPassword, pnlConfirmPassword);

            StyleTextBox(txtEmail);
            StyleTextBox(txtCode);
            StyleTextBox(txtNewPassword);
            StyleTextBox(txtConfirmPassword);
        }

        private static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.None;
            t.BackColor = ColorTranslator.FromHtml("#021821");
            t.ForeColor = ColorTranslator.FromHtml("#9EF9F3");
            t.Font = new Font("Segoe UI", 12.5F);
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
            tb.Height = 28;
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb.Top = (p.Height - tb.Height) / 2;
            tb.Left = p.Padding.Left;
            int w = p.ClientSize.Width - p.Padding.Horizontal;
            if (w > 0) tb.Width = w;
        }

        private static void DrawHudCard(object sender, PaintEventArgs e)
        {
            if (sender is not Panel card) return;

            Graphics g = e.Graphics;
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
