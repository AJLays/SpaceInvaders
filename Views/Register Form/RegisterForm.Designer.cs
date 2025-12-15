using System.Drawing;
using System.Windows.Forms;

namespace SpaceInvaders
{
    partial class RegisterForm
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
            btnRegister = new Button();
            pnlContact = new Panel();
            txtContact = new TextBox();
            pnlAge = new Panel();
            txtAge = new TextBox();
            pnlLastName = new Panel();
            txtLastName = new TextBox();
            pnlFirstName = new Panel();
            txtFirstName = new TextBox();
            pnlPassword = new Panel();
            txtPassword = new TextBox();
            pnlEmail = new Panel();
            txtEmail = new TextBox();
            pnlUsername = new Panel();
            txtUsername = new TextBox();
            lblTitle = new HudTitleLabel();
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).BeginInit();
            pnlCard.SuspendLayout();
            pnlContact.SuspendLayout();
            pnlAge.SuspendLayout();
            pnlLastName.SuspendLayout();
            pnlFirstName.SuspendLayout();
            pnlPassword.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlUsername.SuspendLayout();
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
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.Controls.Add(btnRegister);
            pnlCard.Controls.Add(pnlContact);
            pnlCard.Controls.Add(pnlAge);
            pnlCard.Controls.Add(pnlLastName);
            pnlCard.Controls.Add(pnlFirstName);
            pnlCard.Controls.Add(pnlPassword);
            pnlCard.Controls.Add(pnlEmail);
            pnlCard.Controls.Add(pnlUsername);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Location = new Point(140, 57);
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(817, 715);
            pnlCard.TabIndex = 0;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.Cursor = Cursors.Hand;
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBackToLogin.ForeColor = Color.White;
            btnBackToLogin.Location = new Point(78, 646);
            btnBackToLogin.Margin = new Padding(0);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(653, 46);
            btnBackToLogin.TabIndex = 9;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ControlDark;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(78, 579);
            btnRegister.Margin = new Padding(0);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(653, 63);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // pnlContact
            // 
            pnlContact.BackColor = Color.FromArgb(2, 24, 33);
            pnlContact.Controls.Add(txtContact);
            pnlContact.Location = new Point(407, 434);
            pnlContact.Margin = new Padding(0);
            pnlContact.Name = "pnlContact";
            pnlContact.Size = new Size(324, 60);
            pnlContact.TabIndex = 7;
            // 
            // txtContact
            // 
            txtContact.BorderStyle = BorderStyle.None;
            txtContact.Font = new Font("Segoe UI", 12F);
            txtContact.ForeColor = Color.Gray;
            txtContact.Location = new Point(0, 0);
            txtContact.Margin = new Padding(0);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(324, 22);
            txtContact.TabIndex = 0;
            txtContact.Text = "Contact Number";
            // 
            // pnlAge
            // 
            pnlAge.BackColor = Color.FromArgb(2, 24, 33);
            pnlAge.Controls.Add(txtAge);
            pnlAge.Location = new Point(78, 434);
            pnlAge.Margin = new Padding(0);
            pnlAge.Name = "pnlAge";
            pnlAge.Size = new Size(315, 60);
            pnlAge.TabIndex = 6;
            // 
            // txtAge
            // 
            txtAge.BorderStyle = BorderStyle.None;
            txtAge.Font = new Font("Segoe UI", 12F);
            txtAge.ForeColor = Color.Gray;
            txtAge.Location = new Point(0, 0);
            txtAge.Margin = new Padding(0);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(315, 22);
            txtAge.TabIndex = 0;
            txtAge.Text = "Age";
            // 
            // pnlLastName
            // 
            pnlLastName.BackColor = Color.FromArgb(2, 24, 33);
            pnlLastName.Controls.Add(txtLastName);
            pnlLastName.Location = new Point(407, 230);
            pnlLastName.Margin = new Padding(0);
            pnlLastName.Name = "pnlLastName";
            pnlLastName.Size = new Size(324, 60);
            pnlLastName.TabIndex = 5;
            // 
            // txtLastName
            // 
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.Font = new Font("Segoe UI", 12F);
            txtLastName.ForeColor = Color.Gray;
            txtLastName.Location = new Point(0, 0);
            txtLastName.Margin = new Padding(0);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(324, 22);
            txtLastName.TabIndex = 0;
            txtLastName.Text = "Last Name";
            // 
            // pnlFirstName
            // 
            pnlFirstName.BackColor = Color.FromArgb(2, 24, 33);
            pnlFirstName.Controls.Add(txtFirstName);
            pnlFirstName.Location = new Point(78, 230);
            pnlFirstName.Margin = new Padding(0);
            pnlFirstName.Name = "pnlFirstName";
            pnlFirstName.Size = new Size(315, 60);
            pnlFirstName.TabIndex = 4;
            // 
            // txtFirstName
            // 
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.Font = new Font("Segoe UI", 12F);
            txtFirstName.ForeColor = Color.Gray;
            txtFirstName.Location = new Point(0, 0);
            txtFirstName.Margin = new Padding(0);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(315, 22);
            txtFirstName.TabIndex = 0;
            txtFirstName.Text = "First Name";
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.FromArgb(2, 24, 33);
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Location = new Point(78, 366);
            pnlPassword.Margin = new Padding(0);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(653, 60);
            pnlPassword.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Location = new Point(0, 0);
            txtPassword.Margin = new Padding(0);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(653, 22);
            txtPassword.TabIndex = 0;
            txtPassword.Text = "Password";
            // 
            // pnlEmail
            // 
            pnlEmail.BackColor = Color.FromArgb(2, 24, 33);
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.Location = new Point(78, 298);
            pnlEmail.Margin = new Padding(0);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Size = new Size(653, 60);
            pnlEmail.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.ForeColor = Color.Gray;
            txtEmail.Location = new Point(0, 0);
            txtEmail.Margin = new Padding(0);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(653, 22);
            txtEmail.TabIndex = 0;
            txtEmail.Text = "Email";
            // 
            // pnlUsername
            // 
            pnlUsername.BackColor = Color.FromArgb(2, 24, 33);
            pnlUsername.Controls.Add(txtUsername);
            pnlUsername.Location = new Point(78, 162);
            pnlUsername.Margin = new Padding(0);
            pnlUsername.Name = "pnlUsername";
            pnlUsername.Size = new Size(653, 60);
            pnlUsername.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.ForeColor = Color.Gray;
            txtUsername.Location = new Point(0, 0);
            txtUsername.Margin = new Padding(0);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(653, 22);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "Username";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(7, 22, 29);
            lblTitle.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(230, 255, 248);
            lblTitle.Location = new Point(24, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(769, 110);
            lblTitle.Subtitle = "";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "REGISTRATION";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 831);
            Controls.Add(pnlCard);
            Controls.Add(pbGifBackground);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "RegisterForm";
            Text = "Register";
            ((System.ComponentModel.ISupportInitialize)pbGifBackground).EndInit();
            pnlCard.ResumeLayout(false);
            pnlContact.ResumeLayout(false);
            pnlContact.PerformLayout();
            pnlAge.ResumeLayout(false);
            pnlAge.PerformLayout();
            pnlLastName.ResumeLayout(false);
            pnlLastName.PerformLayout();
            pnlFirstName.ResumeLayout(false);
            pnlFirstName.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlUsername.ResumeLayout(false);
            pnlUsername.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbGifBackground;
        private Panel pnlCard;
        private HudTitleLabel lblTitle;

        private Panel pnlUsername;
        private TextBox txtUsername;

        private Panel pnlEmail;
        private TextBox txtEmail;

        private Panel pnlPassword;
        private TextBox txtPassword;

        private Panel pnlFirstName;
        private TextBox txtFirstName;

        private Panel pnlLastName;
        private TextBox txtLastName;

        private Panel pnlAge;
        private TextBox txtAge;

        private Panel pnlContact;
        private TextBox txtContact;

        private Button btnRegister;
        private Button btnBackToLogin;
    }
}
