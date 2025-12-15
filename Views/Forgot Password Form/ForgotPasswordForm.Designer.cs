using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace SpaceInvaders
{
    partial class ForgotPasswordForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pbGifBackground = new PictureBox();
            pnlCard = new Panel();

            btnBackToLogin = new Button();
            btnResetPassword = new Button();

            pnlEmail = new Panel();
            txtEmail = new TextBox();

            // Code row
            pnlCodeRow = new Panel();
            pnlCode = new Panel();
            txtCode = new TextBox();
            btnSendCode = new Button();
            btnVerifyCode = new Button();

            pnlNewPassword = new Panel();
            txtNewPassword = new TextBox();

            pnlConfirmPassword = new Panel();
            txtConfirmPassword = new TextBox();

            lblTitle = new HudTitleLabel();

            ((System.ComponentModel.ISupportInitialize)pbGifBackground).BeginInit();
            pnlCard.SuspendLayout();

            pnlEmail.SuspendLayout();

            pnlCodeRow.SuspendLayout();
            pnlCode.SuspendLayout();

            pnlNewPassword.SuspendLayout();
            pnlConfirmPassword.SuspendLayout();

            SuspendLayout();

            // pbGifBackground
            pbGifBackground.Dock = DockStyle.Fill;
            pbGifBackground.Location = new Point(0, 0);
            pbGifBackground.Name = "pbGifBackground";
            pbGifBackground.Size = new Size(1260, 831);
            pbGifBackground.SizeMode = PictureBoxSizeMode.StretchImage;
            pbGifBackground.TabIndex = 99;
            pbGifBackground.TabStop = false;

            // pnlCard
            pnlCard.BackColor = Color.FromArgb(2, 24, 33);
            pnlCard.Location = new Point(140, 57);
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(817, 715);
            pnlCard.TabIndex = 0;

            // lblTitle
            lblTitle.BackColor = Color.FromArgb(7, 22, 29);
            lblTitle.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(230, 255, 248);
            lblTitle.Location = new Point(24, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(769, 110);
            lblTitle.Subtitle = "";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "PASSWORD RECOVERY";

            // pnlEmail
            pnlEmail.BackColor = Color.FromArgb(2, 24, 33);
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.Location = new Point(78, 162);
            pnlEmail.Margin = new Padding(0);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Size = new Size(653, 60);
            pnlEmail.TabIndex = 1;

            // txtEmail
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.ForeColor = Color.Gray;
            txtEmail.Location = new Point(0, 0);
            txtEmail.Margin = new Padding(0);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(653, 22);
            txtEmail.TabIndex = 0;
            txtEmail.Text = "Email";

            // pnlCodeRow
            pnlCodeRow.BackColor = Color.Transparent;
            pnlCodeRow.Location = new Point(78, 236);
            pnlCodeRow.Margin = new Padding(0);
            pnlCodeRow.Name = "pnlCodeRow";
            pnlCodeRow.Size = new Size(653, 60);
            pnlCodeRow.TabIndex = 2;

            // pnlCode
            pnlCode.BackColor = Color.FromArgb(2, 24, 33);
            pnlCode.Controls.Add(txtCode);
            pnlCode.Location = new Point(0, 0);
            pnlCode.Margin = new Padding(0);
            pnlCode.Name = "pnlCode";
            pnlCode.Size = new Size(353, 60);
            pnlCode.TabIndex = 0;

            // txtCode
            txtCode.BorderStyle = BorderStyle.None;
            txtCode.Font = new Font("Segoe UI", 12F);
            txtCode.ForeColor = Color.Gray;
            txtCode.Location = new Point(0, 0);
            txtCode.Margin = new Padding(0);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(353, 22);
            txtCode.TabIndex = 0;
            txtCode.Text = "Verification Code";

            // btnSendCode
            btnSendCode.BackColor = SystemColors.ControlDark;
            btnSendCode.Cursor = Cursors.Hand;
            btnSendCode.FlatAppearance.BorderSize = 0;
            btnSendCode.FlatStyle = FlatStyle.Flat;
            btnSendCode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSendCode.ForeColor = Color.White;
            btnSendCode.Location = new Point(367, 0);
            btnSendCode.Margin = new Padding(0);
            btnSendCode.Name = "btnSendCode";
            btnSendCode.Size = new Size(140, 60);
            btnSendCode.TabIndex = 1;
            btnSendCode.Text = "Send Code";
            btnSendCode.UseVisualStyleBackColor = false;

            // btnVerifyCode
            btnVerifyCode.BackColor = SystemColors.ControlDark;
            btnVerifyCode.Cursor = Cursors.Hand;
            btnVerifyCode.FlatAppearance.BorderSize = 0;
            btnVerifyCode.FlatStyle = FlatStyle.Flat;
            btnVerifyCode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnVerifyCode.ForeColor = Color.White;
            btnVerifyCode.Location = new Point(513, 0);
            btnVerifyCode.Margin = new Padding(0);
            btnVerifyCode.Name = "btnVerifyCode";
            btnVerifyCode.Size = new Size(140, 60);
            btnVerifyCode.TabIndex = 2;
            btnVerifyCode.Text = "Verify";
            btnVerifyCode.UseVisualStyleBackColor = false;

            // pnlNewPassword
            pnlNewPassword.BackColor = Color.FromArgb(2, 24, 33);
            pnlNewPassword.Controls.Add(txtNewPassword);
            pnlNewPassword.Location = new Point(78, 310);
            pnlNewPassword.Margin = new Padding(0);
            pnlNewPassword.Name = "pnlNewPassword";
            pnlNewPassword.Size = new Size(653, 60);
            pnlNewPassword.TabIndex = 3;

            // txtNewPassword
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Font = new Font("Segoe UI", 12F);
            txtNewPassword.ForeColor = Color.Gray;
            txtNewPassword.Location = new Point(0, 0);
            txtNewPassword.Margin = new Padding(0);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(653, 22);
            txtNewPassword.TabIndex = 0;
            txtNewPassword.Text = "New Password";

            // pnlConfirmPassword
            pnlConfirmPassword.BackColor = Color.FromArgb(2, 24, 33);
            pnlConfirmPassword.Controls.Add(txtConfirmPassword);
            pnlConfirmPassword.Location = new Point(78, 384);
            pnlConfirmPassword.Margin = new Padding(0);
            pnlConfirmPassword.Name = "pnlConfirmPassword";
            pnlConfirmPassword.Size = new Size(653, 60);
            pnlConfirmPassword.TabIndex = 4;

            // txtConfirmPassword
            txtConfirmPassword.BorderStyle = BorderStyle.None;
            txtConfirmPassword.Font = new Font("Segoe UI", 12F);
            txtConfirmPassword.ForeColor = Color.Gray;
            txtConfirmPassword.Location = new Point(0, 0);
            txtConfirmPassword.Margin = new Padding(0);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(653, 22);
            txtConfirmPassword.TabIndex = 0;
            txtConfirmPassword.Text = "Confirm Password";

            // btnResetPassword
            btnResetPassword.BackColor = SystemColors.ControlDark;
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(78, 470);
            btnResetPassword.Margin = new Padding(0);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(653, 58);
            btnResetPassword.TabIndex = 5;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = false;

            // btnBackToLogin
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.Cursor = Cursors.Hand;
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBackToLogin.ForeColor = Color.White;
            btnBackToLogin.Location = new Point(78, 536);
            btnBackToLogin.Margin = new Padding(0);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(653, 46);
            btnBackToLogin.TabIndex = 6;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;

            // assemble row
            pnlCodeRow.Controls.Add(pnlCode);
            pnlCodeRow.Controls.Add(btnSendCode);
            pnlCodeRow.Controls.Add(btnVerifyCode);

            // add controls to card
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.Controls.Add(btnResetPassword);
            pnlCard.Controls.Add(pnlConfirmPassword);
            pnlCard.Controls.Add(pnlNewPassword);
            pnlCard.Controls.Add(pnlCodeRow);
            pnlCard.Controls.Add(pnlEmail);
            pnlCard.Controls.Add(lblTitle);

            // ForgotPasswordForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 831);
            Controls.Add(pnlCard);
            Controls.Add(pbGifBackground);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ForgotPasswordForm";
            Text = "Forgot Password";

            ((System.ComponentModel.ISupportInitialize)pbGifBackground).EndInit();
            pnlCard.ResumeLayout(false);

            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();

            pnlCodeRow.ResumeLayout(false);
            pnlCode.ResumeLayout(false);
            pnlCode.PerformLayout();

            pnlNewPassword.ResumeLayout(false);
            pnlNewPassword.PerformLayout();

            pnlConfirmPassword.ResumeLayout(false);
            pnlConfirmPassword.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbGifBackground;
        private Panel pnlCard;
        private HudTitleLabel lblTitle;

        private Panel pnlEmail;
        private TextBox txtEmail;

        private Panel pnlCodeRow;
        private Panel pnlCode;
        private TextBox txtCode;
        private Button btnSendCode;
        private Button btnVerifyCode;

        private Panel pnlNewPassword;
        private TextBox txtNewPassword;

        private Panel pnlConfirmPassword;
        private TextBox txtConfirmPassword;

        private Button btnResetPassword;
        private Button btnBackToLogin;
    }
}
