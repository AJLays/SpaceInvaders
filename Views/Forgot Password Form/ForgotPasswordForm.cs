using SpaceInvaders.Data;
using System;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace SpaceInvaders
{
    public partial class ForgotPasswordForm : Form
    {
        private string generatedCode = "";
        private bool verified = false;

        public ForgotPasswordForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.BackColor = Color.Black;
            pbGifBackground.BackColor = Color.Black;

            this.Load += ForgotPasswordForm_Load;
            this.Resize += ForgotPasswordForm_Resize;
            this.FormClosed += ForgotPasswordForm_FormClosed;

            btnSendCode.Click += BtnSendCode_Click;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            btnResetPassword.Click += BtnResetPassword_Click;
            btnBackToLogin.Click += BtnBackToLogin_Click;
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "PASSWORD RECOVERY";

            try
            {
                pbGifBackground.Image = Image.FromFile("space.gif");
                pbGifBackground.Dock = DockStyle.Fill;
                pbGifBackground.SizeMode = PictureBoxSizeMode.StretchImage;
                pbGifBackground.SendToBack();
                pnlCard.BringToFront();
            }
            catch
            {
                pbGifBackground.Image = null;
                pbGifBackground.BackColor = Color.Black;
            }

            ForgotPasswordFormStyler.SetupStaticUI(
                btnResetPassword,
                btnBackToLogin,
                btnSendCode,
                btnVerifyCode,
                pnlEmail,
                pnlCode,
                pnlNewPassword,
                pnlConfirmPassword
            );

            ForgotPasswordFormStyler.SetPlaceholder(txtEmail, "Email");
            ForgotPasswordFormStyler.SetPlaceholder(txtCode, "Verification Code");
            ForgotPasswordFormStyler.SetPlaceholder(txtNewPassword, "New Password", isPassword: true);
            ForgotPasswordFormStyler.SetPlaceholder(txtConfirmPassword, "Confirm Password", isPassword: true);

            SetPasswordFieldsEnabled(false);

            ApplyUI();
        }

        private void ForgotPasswordForm_Resize(object sender, EventArgs e) => ApplyUI();

        private void ApplyUI()
        {
            ForgotPasswordFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                lblTitle,
                pnlEmail,
                pnlCodeRow,
                pnlCode,
                pnlNewPassword,
                pnlConfirmPassword,
                btnSendCode,
                btnVerifyCode,
                btnResetPassword,
                btnBackToLogin,
                txtEmail,
                txtCode,
                txtNewPassword,
                txtConfirmPassword
            );

            pbGifBackground.SendToBack();
            pnlCard.BringToFront();
        }

        private void ForgotPasswordForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ForgotPasswordFormStyler.Dispose();
        }

        private void SetPasswordFieldsEnabled(bool enabled)
        {
            pnlNewPassword.Enabled = enabled;
            pnlConfirmPassword.Enabled = enabled;
            btnResetPassword.Enabled = enabled;
        }

        // =========================
        // HELPERS
        // =========================

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Equals("Email", StringComparison.OrdinalIgnoreCase))
                return false;

            try { new MailAddress(email); return true; }
            catch { return false; }
        }

        private bool EmailExistsInSystem(string email)
        {
            // SpaceInvaders schema: Email is stored in user_info
            object result = DbHelper.ExecuteScalar(
                "SELECT 1 FROM user_info WHERE Email = @Email LIMIT 1;",
                cmd => cmd.Parameters.AddWithValue("@Email", email)
            );

            return result != null;
        }

        // ✅ INCORPORATED LOGIC FROM ATTENDANCETRACKER (working SMTP creds)
        private void SendVerificationEmail(string toEmail, string code)
        {
            // Use your working sender credentials
            string fromEmail = "hed-mblatog@smu.edu.ph";
            string fromPass = "maiheqmjjffsfsbe";

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var msg = new MailMessage(fromEmail, toEmail))
            {
                msg.Subject = "SpaceInvaders Password Recovery Code";
                msg.Body = code; // same style as AttendanceTracker (just send code)

                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPass);
                    smtp.Send(msg);
                }
            }
        }

        // =========================
        // BUTTON LOGIC
        // =========================

        private void BtnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (!IsValidEmail(email))
            {
                HudMessageBox.Show("Please enter a valid email.", "INVALID EMAIL",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                return;
            }

            try
            {
                if (!EmailExistsInSystem(email))
                {
                    HudMessageBox.Show("Email cannot be found.", "NOT FOUND",
                        HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
                    return;
                }
            }
            catch (Exception ex)
            {
                HudMessageBox.Show("Database check failed:\n" + ex.Message, "DB ERROR",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
                return;
            }

            generatedCode = new Random().Next(100000, 999999).ToString();
            verified = false;
            SetPasswordFieldsEnabled(false);

            try
            {
                SendVerificationEmail(email, generatedCode);

                HudMessageBox.Show(
                    "Verification code sent to your email.",
                    "CODE SENT",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Success,
                    this
                );
            }
            catch (Exception)
            {
                // Keep your UI message exactly like your screenshot (no extra changes)
                HudMessageBox.Show(
                    "Email failed to send.\n\n(TEST MODE FALLBACK)",
                    "SEND FAILED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Warning,
                    this
                );
            }
        }

        private void BtnVerifyCode_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(generatedCode))
            {
                HudMessageBox.Show("Press Send Code first.", "NO CODE",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                return;
            }

            if (string.IsNullOrWhiteSpace(code) || code.Equals("Verification Code", StringComparison.OrdinalIgnoreCase))
            {
                HudMessageBox.Show("Enter the verification code.", "CODE REQUIRED",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                return;
            }

            if (code != generatedCode)
            {
                HudMessageBox.Show("Invalid verification code.", "INVALID",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
                verified = false;
                SetPasswordFieldsEnabled(false);
                return;
            }

            verified = true;
            SetPasswordFieldsEnabled(true);

            HudMessageBox.Show("Verified! You can now reset your password.", "VERIFIED",
                HudMessageBoxButtons.OK, HudMessageBoxIcon.Success, this);
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (!verified)
            {
                HudMessageBox.Show("Verify the code first.", "VERIFY FIRST",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                return;
            }

            string email = txtEmail.Text.Trim();
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(newPass) || newPass.Equals("New Password", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(confirm) || confirm.Equals("Confirm Password", StringComparison.OrdinalIgnoreCase))
            {
                HudMessageBox.Show("Please enter and confirm your new password.", "PASSWORD REQUIRED",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                return;
            }

            if (!string.Equals(newPass, confirm))
            {
                HudMessageBox.Show("Passwords do not match.", "MISMATCH",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
                return;
            }

            try
            {
                string userName = Convert.ToString(DbHelper.ExecuteScalar(
                    "SELECT UserName FROM user_info WHERE Email = @Email LIMIT 1;",
                    cmd => cmd.Parameters.AddWithValue("@Email", email)
                ));

                if (string.IsNullOrWhiteSpace(userName))
                {
                    HudMessageBox.Show("Could not find account for this email.", "NOT FOUND",
                        HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE login_info SET Password = @Password WHERE UserName = @UserName;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@Password", newPass);
                        cmd.Parameters.AddWithValue("@UserName", userName);
                    }
                );

                HudMessageBox.Show("Password reset successful!\nYou may now log in.", "SUCCESS",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Success, this);

                new LoginForm().Show();
                this.Hide();
            } 
            catch (Exception ex)
            {
                HudMessageBox.Show("Reset failed:\n" + ex.Message, "ERROR",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
            }
        }

        private void BtnBackToLogin_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}
//powerupTip = new ToolTip
//{
//    AutoPopDelay = 9000,
//    InitialDelay = 250,
//    ReshowDelay = 80,
//    ShowAlways = true,
//    OwnerDraw = true
//};
//powerupTip.Popup += PowerupTip_Popup;
//powerupTip.Draw += PowerupTip_Draw;