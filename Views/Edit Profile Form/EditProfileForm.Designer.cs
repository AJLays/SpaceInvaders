// EditProfileForm.Designer.cs
namespace SpaceInvaders
{
    partial class EditProfileForm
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
            pnlCard = new Panel();
            pnlFooter = new Panel();
            lblStatus = new Label();
            btnReset = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            pnlMain = new Panel();
            pnlRight = new Panel();
            lblNote = new Label();
            txtConfirmPass = new TextBox();
            lblConfirmPass = new Label();
            txtNewPass = new TextBox();
            lblNewPass = new Label();
            txtOldPass = new TextBox();
            lblOldPass = new Label();
            lblSecurityHeader = new Label();
            pnlLeft = new Panel();
            txtContactNo = new TextBox();
            lblContact = new Label();
            txtYearLevel = new TextBox();
            lblYear = new Label();
            txtSection = new TextBox();
            lblSection = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            txtLastName = new TextBox();
            lblLastName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            lblAccountHeader = new Label();
            pnlHeader = new Panel();
            btnBack = new Button();
            lblTitle = new Label();
            pnlCard.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.Transparent;
            pnlCard.Controls.Add(pnlFooter);
            pnlCard.Controls.Add(pnlMain);
            pnlCard.Controls.Add(pnlHeader);
            pnlCard.Location = new Point(30, 30);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1200, 700);
            pnlCard.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.Transparent;
            pnlFooter.Controls.Add(lblStatus);
            pnlFooter.Controls.Add(btnReset);
            pnlFooter.Controls.Add(btnEdit);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 630);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(14);
            pnlFooter.Size = new Size(1200, 70);
            pnlFooter.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(480, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(680, 32);
            lblStatus.TabIndex = 0;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(340, 14);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 40);
            btnReset.TabIndex = 1;
            btnReset.Text = "RESET";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(210, 14);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "EDIT";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(18, 14);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(180, 40);
            btnSave.TabIndex = 3;
            btnSave.Text = "SAVE CHANGES";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 80);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(14);
            pnlMain.Size = new Size(1200, 620);
            pnlMain.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.Transparent;
            pnlRight.Controls.Add(lblNote);
            pnlRight.Controls.Add(txtConfirmPass);
            pnlRight.Controls.Add(lblConfirmPass);
            pnlRight.Controls.Add(txtNewPass);
            pnlRight.Controls.Add(lblNewPass);
            pnlRight.Controls.Add(txtOldPass);
            pnlRight.Controls.Add(lblOldPass);
            pnlRight.Controls.Add(lblSecurityHeader);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(766, 14);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(18);
            pnlRight.Size = new Size(420, 592);
            pnlRight.TabIndex = 0;
            // 
            // lblNote
            // 
            lblNote.Location = new Point(30, 330);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(350, 120);
            lblNote.TabIndex = 0;
            lblNote.Text = "Leave password fields empty if you don’t want to change it.";
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Location = new Point(30, 276);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.Size = new Size(330, 23);
            txtConfirmPass.TabIndex = 1;
            txtConfirmPass.UseSystemPasswordChar = true;
            // 
            // lblConfirmPass
            // 
            lblConfirmPass.Location = new Point(30, 250);
            lblConfirmPass.Name = "lblConfirmPass";
            lblConfirmPass.Size = new Size(170, 24);
            lblConfirmPass.TabIndex = 2;
            lblConfirmPass.Text = "Confirm Password:";
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(30, 186);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(330, 23);
            txtNewPass.TabIndex = 3;
            txtNewPass.UseSystemPasswordChar = true;
            // 
            // lblNewPass
            // 
            lblNewPass.Location = new Point(30, 160);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(160, 24);
            lblNewPass.TabIndex = 4;
            lblNewPass.Text = "New Password:";
            // 
            // txtOldPass
            // 
            txtOldPass.Location = new Point(30, 96);
            txtOldPass.Name = "txtOldPass";
            txtOldPass.Size = new Size(330, 23);
            txtOldPass.TabIndex = 5;
            txtOldPass.UseSystemPasswordChar = true;
            // 
            // lblOldPass
            // 
            lblOldPass.Location = new Point(30, 70);
            lblOldPass.Name = "lblOldPass";
            lblOldPass.Size = new Size(160, 24);
            lblOldPass.TabIndex = 6;
            lblOldPass.Text = "Old Password:";
            // 
            // lblSecurityHeader
            // 
            lblSecurityHeader.Dock = DockStyle.Top;
            lblSecurityHeader.Location = new Point(18, 18);
            lblSecurityHeader.Name = "lblSecurityHeader";
            lblSecurityHeader.Size = new Size(384, 40);
            lblSecurityHeader.TabIndex = 7;
            lblSecurityHeader.Text = "SECURITY / PASSWORD";
            lblSecurityHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.Transparent;
            pnlLeft.Controls.Add(txtContactNo);
            pnlLeft.Controls.Add(lblContact);
            pnlLeft.Controls.Add(txtYearLevel);
            pnlLeft.Controls.Add(lblYear);
            pnlLeft.Controls.Add(txtSection);
            pnlLeft.Controls.Add(lblSection);
            pnlLeft.Controls.Add(txtUsername);
            pnlLeft.Controls.Add(lblUsername);
            pnlLeft.Controls.Add(txtLastName);
            pnlLeft.Controls.Add(lblLastName);
            pnlLeft.Controls.Add(txtFirstName);
            pnlLeft.Controls.Add(lblFirstName);
            pnlLeft.Controls.Add(lblAccountHeader);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(14, 14);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(18);
            pnlLeft.Size = new Size(1172, 592);
            pnlLeft.TabIndex = 1;
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(160, 393);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(360, 23);
            txtContactNo.TabIndex = 0;
            // 
            // lblContact
            // 
            lblContact.Location = new Point(30, 395);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(130, 24);
            lblContact.TabIndex = 1;
            lblContact.Text = "Contact No:";
            // 
            // txtYearLevel
            // 
            txtYearLevel.Location = new Point(160, 328);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Size = new Size(360, 23);
            txtYearLevel.TabIndex = 2;
            // 
            // lblYear
            // 
            lblYear.Location = new Point(30, 330);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(130, 24);
            lblYear.TabIndex = 3;
            lblYear.Text = "Age:";
            // 
            // txtSection
            // 
            txtSection.Location = new Point(160, 263);
            txtSection.Name = "txtSection";
            txtSection.Size = new Size(360, 23);
            txtSection.TabIndex = 4;
            // 
            // lblSection
            // 
            lblSection.Location = new Point(30, 265);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(130, 24);
            lblSection.TabIndex = 5;
            lblSection.Text = "Email:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(160, 198);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(360, 23);
            txtUsername.TabIndex = 6;
            // 
            // lblUsername
            // 
            lblUsername.Location = new Point(30, 200);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(130, 24);
            lblUsername.TabIndex = 7;
            lblUsername.Text = "Username:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(160, 133);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(360, 23);
            txtLastName.TabIndex = 8;
            // 
            // lblLastName
            // 
            lblLastName.Location = new Point(30, 135);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(130, 24);
            lblLastName.TabIndex = 9;
            lblLastName.Text = "Last Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(160, 68);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(360, 23);
            txtFirstName.TabIndex = 10;
            // 
            // lblFirstName
            // 
            lblFirstName.Location = new Point(30, 70);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(130, 24);
            lblFirstName.TabIndex = 11;
            lblFirstName.Text = "First Name:";
            // 
            // lblAccountHeader
            // 
            lblAccountHeader.Dock = DockStyle.Top;
            lblAccountHeader.Location = new Point(18, 18);
            lblAccountHeader.Name = "lblAccountHeader";
            lblAccountHeader.Size = new Size(1136, 40);
            lblAccountHeader.TabIndex = 12;
            lblAccountHeader.Text = "ACCOUNT DETAILS";
            lblAccountHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 80);
            pnlHeader.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.Location = new Point(1020, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 34);
            btnBack.TabIndex = 0;
            btnBack.Text = "RETURN";
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(18, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 40);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "EDIT PROFILE";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // EditProfileForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlCard);
            DoubleBuffered = true;
            Name = "EditProfileForm";
            Text = "Edit Profile";
            pnlCard.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblAccountHeader;

        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;

        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.TextBox txtSection;

        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtYearLevel;

        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContactNo;

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblSecurityHeader;

        private System.Windows.Forms.Label lblOldPass;
        private System.Windows.Forms.TextBox txtOldPass;
        private System.Windows.Forms.Label lblNewPass;
        private System.Windows.Forms.TextBox txtNewPass;
        private System.Windows.Forms.Label lblConfirmPass;
        private System.Windows.Forms.TextBox txtConfirmPass;
        private System.Windows.Forms.Label lblNote;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblStatus;
    }
}
