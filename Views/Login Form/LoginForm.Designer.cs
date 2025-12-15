using System.Drawing;
using System.Windows.Forms;

namespace SpaceInvaders
{
    partial class LoginForm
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
            ForgotPasswordlbl = new Label();
            lblRegister = new Label();
            btnLogin = new Button();
            panelPass = new Panel();
            txtPassword = new TextBox();
            panelUsername = new Panel();
            txtUsername = new TextBox();
            lblTitle = new HudTitleLabel();
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).BeginInit();
            pnlCard.SuspendLayout();
            panelPass.SuspendLayout();
            panelUsername.SuspendLayout();
            SuspendLayout();
            // 
            // pbGifBackground
            // 
            pbGifBackground.Dock = DockStyle.Fill;
            pbGifBackground.Location = new Point(0, 0);
            pbGifBackground.Name = "pbGifBackground";
            pbGifBackground.Size = new Size(1260, 831);
            pbGifBackground.SizeMode = PictureBoxSizeMode.StretchImage;
            pbGifBackground.TabIndex = 99;
            pbGifBackground.TabStop = false;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.FromArgb(2, 24, 33);
            pnlCard.Controls.Add(ForgotPasswordlbl);
            pnlCard.Controls.Add(lblRegister);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(panelPass);
            pnlCard.Controls.Add(panelUsername);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Location = new Point(140, 57);
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(817, 620);
            pnlCard.TabIndex = 0;
            // 
            // ForgotPasswordlbl
            // 
            ForgotPasswordlbl.AutoSize = true;
            ForgotPasswordlbl.Cursor = Cursors.Hand;
            ForgotPasswordlbl.Font = new Font("Segoe UI", 10F);
            ForgotPasswordlbl.ForeColor = Color.Black;
            ForgotPasswordlbl.Location = new Point(202, 431);
            ForgotPasswordlbl.Name = "ForgotPasswordlbl";
            ForgotPasswordlbl.Size = new Size(118, 19);
            ForgotPasswordlbl.TabIndex = 5;
            ForgotPasswordlbl.Text = "Forgot Password?";
            ForgotPasswordlbl.Click += ForgotPasswordlbl_Click;
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Cursor = Cursors.Hand;
            lblRegister.Font = new Font("Segoe UI", 10F);
            lblRegister.ForeColor = Color.Black;
            lblRegister.Location = new Point(204, 536);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(120, 19);
            lblRegister.TabIndex = 4;
            lblRegister.Text = "Create an account";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ControlDark;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F);
            btnLogin.ForeColor = Color.IndianRed;
            btnLogin.Location = new Point(78, 471);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(653, 63);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // panelPass
            // 
            panelPass.BackColor = Color.FromArgb(2, 24, 33);
            panelPass.Controls.Add(txtPassword);
            panelPass.Location = new Point(78, 366);
            panelPass.Margin = new Padding(0);
            panelPass.Name = "panelPass";
            panelPass.Size = new Size(653, 63);
            panelPass.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Location = new Point(0, 0);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(653, 22);
            txtPassword.TabIndex = 0;
            txtPassword.Text = "Password";
            // 
            // panelUsername
            // 
            panelUsername.BackColor = Color.FromArgb(2, 24, 33);
            panelUsername.Controls.Add(txtUsername);
            panelUsername.Location = new Point(78, 308);
            panelUsername.Margin = new Padding(0);
            panelUsername.Name = "panelUsername";
            panelUsername.Size = new Size(653, 63);
            panelUsername.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.ForeColor = Color.Gray;
            txtUsername.Location = new Point(0, 0);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(653, 22);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "Username";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(7, 22, 29);
            lblTitle.Font = new Font("Bahnschrift SemiBold", 40F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(230, 255, 248);
            lblTitle.Location = new Point(24, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(769, 78);
            lblTitle.Subtitle = "";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Space Invaders";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 831);
            Controls.Add(pnlCard);
            Controls.Add(pbGifBackground);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            panelPass.ResumeLayout(false);
            panelPass.PerformLayout();
            panelUsername.ResumeLayout(false);
            panelUsername.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbGifBackground;
        private Panel pnlCard;

        private Panel panelUsername;
        private TextBox txtUsername;

        private Panel panelPass;
        private TextBox txtPassword;

        private Button btnLogin;
        private Label lblRegister;
        private Label ForgotPasswordlbl;

        private HudTitleLabel lblTitle;
    }
}
