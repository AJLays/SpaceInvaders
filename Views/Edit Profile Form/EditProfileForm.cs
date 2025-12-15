// EditProfileForm.cs
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SpaceInvaders.Data;

namespace SpaceInvaders
{
    public partial class EditProfileForm : Form
    {
        private Panel shadow;
        private readonly int currentUserId;
        private bool accountDeleted = false;
        public bool AccountDeleted => accountDeleted;

        private bool disabled = false;
        private bool abled = true;

        private string oFirst, oLast, oUser, oEmail, oAge, oContact;

        private Button btnDeleteAccount;

        public EditProfileForm(int userId, string connStr)
        {
            InitializeComponent();

            currentUserId = userId;

            if (!string.IsNullOrWhiteSpace(connStr))
                DbConfig.ConnectionString = connStr;

            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            DoubleBuffered = true;
            KeyPreview = true;

            Load += EditProfileForm_Load;
            Resize += EditProfileForm_Resize;
            KeyDown += EditProfileForm_KeyDown;

            btnBack.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnReset.Click += (s, e) => ResetFields();
            btnSave.Click += (s, e) => SaveProfile();
            btnEdit.Click += (s, e) => EnableEditing();
        }

        private void EditProfileForm_Load(object sender, EventArgs e)
        {
            EditProfileFormStyler.SetupStaticUI(
                pnlCard, pnlHeader, pnlLeft, pnlRight, pnlFooter,
                lblTitle,
                lblAccountHeader, lblSecurityHeader,
                btnBack, btnSave, btnReset, btnEdit,
                lblFirstName, txtFirstName,
                lblLastName, txtLastName,
                lblUsername, txtUsername,
                lblSection, txtSection,
                lblYear, txtYearLevel,
                lblContact, txtContactNo,
                lblOldPass, txtOldPass,
                lblNewPass, txtNewPass,
                lblConfirmPass, txtConfirmPass,
                lblNote, lblStatus
            );

            lblTitle.Text = "USER PROFILE";

            MakeUiBiggerSafe();
            SetupDeleteAccountButton();

            ApplyUI();
            LoadUserProfile();

            FixHeaderBarLayout();
        }

        private void EditProfileForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
            LayoutDeleteButton();
            FixHeaderBarLayout();
        }

        private void ApplyUI()
        {
            shadow = EditProfileFormStyler.ApplyRuntimeLayout(this, pnlCard, shadow, pnlRight);
        }

        // ✅ NEW: fixes the header strip you showed
        private void FixHeaderBarLayout()
        {
            if (pnlHeader == null || lblTitle == null || btnBack == null) return;

            lblTitle.AutoSize = true;

            int paddingTop = 10;
            int paddingBottom = 10;

            int desired = lblTitle.Height + paddingTop + paddingBottom;
            if (desired < 68) desired = 68;
            pnlHeader.Height = desired;

            lblTitle.Top = (pnlHeader.Height - lblTitle.Height) / 2;
            if (lblTitle.Left < 22) lblTitle.Left = 22;

            btnBack.Top = (pnlHeader.Height - btnBack.Height) / 2;

            int rightPad = 22;
            btnBack.Left = pnlHeader.Width - btnBack.Width - rightPad;

            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void MakeUiBiggerSafe()
        {
            if (pnlLeft != null) pnlLeft.Padding = new Padding(24, 18, 24, 18);
            if (pnlRight != null) pnlRight.Padding = new Padding(24, 18, 24, 18);

            BumpFont(lblTitle, 1.05f, FontStyle.Bold);

            BumpFont(lblAccountHeader, 1.10f, lblAccountHeader.Font.Style);
            BumpFont(lblSecurityHeader, 1.10f, lblSecurityHeader.Font.Style);

            MakeButtonBiggerSafe(btnSave);
            MakeButtonBiggerSafe(btnEdit);
            MakeButtonBiggerSafe(btnReset);
            MakeButtonBiggerSafe(btnBack);
        }

        private void BumpFont(Control c, float mult, FontStyle style)
        {
            if (c == null || c.Font == null) return;
            float newSize = Math.Max(8f, c.Font.Size * mult);
            c.Font = new Font(c.Font.FontFamily, newSize, style);
        }

        private void MakeButtonBiggerSafe(Button b)
        {
            if (b == null) return;
            b.Font = new Font(b.Font.FontFamily, b.Font.Size + 1f, FontStyle.Bold);
            b.Height = Math.Max(b.Height, 44);
        }

        // =========================
        // DELETE ACCOUNT BUTTON
        // =========================
        private void SetupDeleteAccountButton()
        {
            if (pnlFooter == null) return;

            btnDeleteAccount = new Button
            {
                Text = "DELETE ACCOUNT",
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font(btnSave.Font.FontFamily, btnSave.Font.Size, FontStyle.Bold),
                Height = btnSave.Height,
                Width = 210,
                BackColor = ColorTranslator.FromHtml("#0B1116"),
                ForeColor = ColorTranslator.FromHtml("#FF9A9A"),
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                TabStop = false
            };

            btnDeleteAccount.FlatAppearance.BorderSize = 1;
            btnDeleteAccount.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#FF4B4B");

            btnDeleteAccount.MouseEnter += (s, e) =>
            {
                btnDeleteAccount.BackColor = ColorTranslator.FromHtml("#1A0A0A");
                btnDeleteAccount.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#FF8A8A");
            };

            btnDeleteAccount.MouseLeave += (s, e) =>
            {
                btnDeleteAccount.BackColor = ColorTranslator.FromHtml("#0B1116");
                btnDeleteAccount.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#FF4B4B");
            };

            btnDeleteAccount.Click += (s, e) => ConfirmAndDeleteAccount();

            pnlFooter.Controls.Add(btnDeleteAccount);
            btnDeleteAccount.BringToFront();
            LayoutDeleteButton();
        }

        private void LayoutDeleteButton()
        {
            if (btnDeleteAccount == null || pnlFooter == null) return;

            int marginRight = 18;
            int marginBottom = 10;

            btnDeleteAccount.Left = pnlFooter.Width - btnDeleteAccount.Width - marginRight;
            btnDeleteAccount.Top = pnlFooter.Height - btnDeleteAccount.Height - marginBottom;
        }

        private void ConfirmAndDeleteAccount()
        {
            var confirm = HudMessageBox.Show(
                "This will permanently delete your account and all related data.\n\nContinue?",
                "DELETE ACCOUNT",
                HudMessageBoxButtons.YesNo,
                HudMessageBoxIcon.Warning,
                this,
                "DELETE",
                "CANCEL"
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                string un = oUser;

                DbHelper.ExecuteNonQuery(
                    "DELETE FROM user_statistics WHERE Id = @id OR UserName = @un;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                        cmd.Parameters.AddWithValue("@un", un);
                    });

                // ✅ NEW: also remove from user_status
                DbHelper.ExecuteNonQuery(
                    "DELETE FROM user_status WHERE Id = @id OR UserName = @un;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                        cmd.Parameters.AddWithValue("@un", un);
                    });

                DbHelper.ExecuteNonQuery(
                    "DELETE FROM login_info WHERE Id = @id OR UserName = @un;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                        cmd.Parameters.AddWithValue("@un", un);
                    });

                DbHelper.ExecuteNonQuery(
                    "DELETE FROM user_info WHERE Id = @id;",
                    cmd => cmd.Parameters.AddWithValue("@id", currentUserId)
                );

                // ✅ FIX: flag that account is deleted so Dashboard can exit
                accountDeleted = true;

                HudMessageBox.Show("Account deleted.", "DONE",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Success, this);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                HudMessageBox.Show("Delete failed:\n" + ex.Message, "ERROR",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
            }
        }

        // =========================
        // LOAD / EDIT / RESET
        // =========================
        private void LoadUserProfile()
        {
            lblStatus.Text = "";

            txtFirstName.Enabled = disabled;
            txtLastName.Enabled = disabled;
            txtUsername.Enabled = disabled;
            txtSection.Enabled = disabled;
            txtYearLevel.Enabled = disabled;
            txtContactNo.Enabled = disabled;

            txtOldPass.Enabled = disabled;
            txtNewPass.Enabled = disabled;
            txtConfirmPass.Enabled = disabled;

            try
            {
                string query = "SELECT * FROM user_info WHERE id = @id LIMIT 1;";

                DataTable dt = DbHelper.ExecuteQuery(query, cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", currentUserId);
                });

                if (dt.Rows.Count == 0)
                {
                    HudMessageBox.Show("User not found.", "NOT FOUND",
                        HudMessageBoxButtons.OK, HudMessageBoxIcon.Warning, this);
                    return;
                }

                DataRow r = dt.Rows[0];

                txtFirstName.Text = r["FirstName"]?.ToString();
                txtLastName.Text = r["LastName"]?.ToString();
                txtUsername.Text = r["UserName"]?.ToString();
                txtSection.Text = r["Email"]?.ToString();
                txtYearLevel.Text = r["Age"]?.ToString();
                txtContactNo.Text = r["Contact_Number"]?.ToString();

                oFirst = txtFirstName.Text;
                oLast = txtLastName.Text;
                oUser = txtUsername.Text;
                oEmail = txtSection.Text;
                oAge = txtYearLevel.Text;
                oContact = txtContactNo.Text;

                lblStatus.Text = "Loaded.";
            }
            catch (Exception ex)
            {
                HudMessageBox.Show("Load failed:\n" + ex.Message, "ERROR",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
            }
        }

        private void EnableEditing()
        {
            txtFirstName.Enabled = abled;
            txtLastName.Enabled = abled;
            txtUsername.Enabled = abled;
            txtSection.Enabled = abled;
            txtYearLevel.Enabled = abled;
            txtContactNo.Enabled = abled;

            txtOldPass.Enabled = abled;
            txtNewPass.Enabled = abled;
            txtConfirmPass.Enabled = abled;

            lblStatus.Text = "";
        }

        private void ResetFields()
        {
            txtFirstName.Text = oFirst;
            txtLastName.Text = oLast;
            txtUsername.Text = oUser;
            txtSection.Text = oEmail;
            txtYearLevel.Text = oAge;
            txtContactNo.Text = oContact;

            txtOldPass.Clear();
            txtNewPass.Clear();
            txtConfirmPass.Clear();

            txtFirstName.Enabled = disabled;
            txtLastName.Enabled = disabled;
            txtUsername.Enabled = disabled;
            txtSection.Enabled = disabled;
            txtYearLevel.Enabled = disabled;
            txtContactNo.Enabled = disabled;

            txtOldPass.Enabled = disabled;
            txtNewPass.Enabled = disabled;
            txtConfirmPass.Enabled = disabled;

            lblStatus.Text = "";
        }

        // =========================
        // VALIDATION + SAVE
        // =========================

        private bool IsUsernameUniqueAcrossTables(string username)
        {
            if (string.Equals(username, oUser, StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.IsNullOrWhiteSpace(username))
                return false;

            try
            {
                object c1 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_info WHERE UserName = @un AND Id <> @id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@un", username);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                if (c1 != null && int.TryParse(c1.ToString(), out int n1) && n1 > 0)
                    return false;

                object c2 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM login_info WHERE UserName = @un AND Id <> @id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@un", username);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                if (c2 != null && int.TryParse(c2.ToString(), out int n2) && n2 > 0)
                    return false;

                object c3 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_statistics WHERE UserName = @un AND Id <> @id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@un", username);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                if (c3 != null && int.TryParse(c3.ToString(), out int n3) && n3 > 0)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        // ✅ NEW: email must be unique (ignore if unchanged)
        private bool IsEmailUnique(string email)
        {
            if (string.Equals(email, oEmail, StringComparison.OrdinalIgnoreCase))
                return true;

            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                object c = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_info WHERE Email = @em AND Id <> @id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@em", email);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                if (c != null && int.TryParse(c.ToString(), out int n) && n > 0)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        private bool IsValidSmuEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            return Regex.IsMatch(
                email.Trim(),
                @"^hed-[A-Za-z0-9._%+\-]+@smu\.edu\.ph$",
                RegexOptions.IgnoreCase
            );
        }

        private bool IsContactNumberNumeric(string contact)
        {
            if (string.IsNullOrWhiteSpace(contact)) return false;

            contact = contact.Trim();
            for (int i = 0; i < contact.Length; i++)
            {
                if (!char.IsDigit(contact[i])) return false;
            }
            return true;
        }

        private bool PasswordMeetsRules(string pw)
        {
            if (string.IsNullOrEmpty(pw)) return false;
            if (pw.Length < 8) return false;

            bool hasUpper = false;
            bool hasDigit = false;

            foreach (char ch in pw)
            {
                if (char.IsUpper(ch)) hasUpper = true;
                if (char.IsDigit(ch)) hasDigit = true;
                if (hasUpper && hasDigit) return true;
            }

            return false;
        }

        private bool AgeMeetsRules(string ageText)
        {
            if (!int.TryParse(ageText?.Trim(), out int age)) return false;
            return age >= 18;
        }

        private void SaveProfile()
        {
            try
            {
                string first = txtFirstName.Text?.Trim();
                string last = txtLastName.Text?.Trim();
                string username = txtUsername.Text?.Trim();
                string email = txtSection.Text?.Trim();
                string ageText = txtYearLevel.Text?.Trim();
                string contact = txtContactNo.Text?.Trim();

                string oldPw = txtOldPass.Text;
                string newPw = txtNewPass.Text;
                string confirmPw = txtConfirmPass.Text;

                string errors = "";

                if (string.IsNullOrWhiteSpace(username))
                    errors += "• Username is required.\n";
                else if (!IsUsernameUniqueAcrossTables(username))
                    errors += "• Username must be unique.\n";

                if (!AgeMeetsRules(ageText))
                    errors += "• Age must be 18+.\n";

                // email format + unique
                if (!IsValidSmuEmail(email))
                {
                    errors += "• Email must be in this format: hed-user@smu.edu.ph\n";
                }
                else
                {
                    if (!IsEmailUnique(email))
                        errors += "• Email already in use.\n";
                }

                if (!IsContactNumberNumeric(contact))
                    errors += "• Contact number must be a number.\n";

                bool tryingToChangePassword =
                    !string.IsNullOrWhiteSpace(oldPw) ||
                    !string.IsNullOrWhiteSpace(newPw) ||
                    !string.IsNullOrWhiteSpace(confirmPw);

                if (tryingToChangePassword)
                {
                    if (string.IsNullOrWhiteSpace(oldPw))
                        errors += "• Old password is required to change password.\n";

                    if (string.IsNullOrWhiteSpace(newPw))
                        errors += "• New password is required.\n";
                    else if (!PasswordMeetsRules(newPw))
                        errors += "• Password must be 8+ characters long with one uppercase and one number.\n";

                    if (newPw != confirmPw)
                        errors += "• Passwords does not match.\n";
                }

                if (!string.IsNullOrWhiteSpace(errors))
                {
                    HudMessageBox.Show(
                        "Please fix the following:\n\n" + errors.TrimEnd(),
                        "VALIDATION ERROR",
                        HudMessageBoxButtons.OK,
                        HudMessageBoxIcon.Warning,
                        this
                    );
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE user_info SET FirstName=@fn, LastName=@ln, UserName=@un, Email=@em, Age=@age, Contact_Number=@cn WHERE Id=@id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@fn", first);
                        cmd.Parameters.AddWithValue("@ln", last);
                        cmd.Parameters.AddWithValue("@un", username);
                        cmd.Parameters.AddWithValue("@em", email);
                        cmd.Parameters.AddWithValue("@age", ageText);
                        cmd.Parameters.AddWithValue("@cn", contact);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                if (tryingToChangePassword)
                {
                    object dbPwObj = DbHelper.ExecuteScalar(
                        "SELECT Password FROM login_info WHERE Id=@id LIMIT 1;",
                        cmd => cmd.Parameters.AddWithValue("@id", currentUserId));

                    string dbPw = dbPwObj?.ToString() ?? "";

                    if (!string.Equals(dbPw, oldPw, StringComparison.Ordinal))
                    {
                        HudMessageBox.Show(
                            "Old password is incorrect.",
                            "SECURITY",
                            HudMessageBoxButtons.OK,
                            HudMessageBoxIcon.Error,
                            this
                        );
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "UPDATE login_info SET UserName=@un, Password=@pw WHERE Id=@id;",
                        cmd =>
                        {
                            cmd.Parameters.AddWithValue("@un", username);
                            cmd.Parameters.AddWithValue("@pw", newPw);
                            cmd.Parameters.AddWithValue("@id", currentUserId);
                        });
                }
                else
                {
                    DbHelper.ExecuteNonQuery(
                        "UPDATE login_info SET UserName=@un WHERE Id=@id;",
                        cmd =>
                        {
                            cmd.Parameters.AddWithValue("@un", username);
                            cmd.Parameters.AddWithValue("@id", currentUserId);
                        });
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE user_statistics SET UserName=@un WHERE Id=@id;",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@un", username);
                        cmd.Parameters.AddWithValue("@id", currentUserId);
                    });

                oFirst = first;
                oLast = last;
                oUser = username;
                oEmail = email;
                oAge = ageText;
                oContact = contact;

                txtOldPass.Clear();
                txtNewPass.Clear();
                txtConfirmPass.Clear();

                lblStatus.Text = "Saved.";

                HudMessageBox.Show(
                    "Changes saved!",
                    "NOTICE",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Success,
                    this
                );
            }
            catch (Exception ex)
            {
                HudMessageBox.Show("Save failed:\n" + ex.Message, "ERROR",
                    HudMessageBoxButtons.OK, HudMessageBoxIcon.Error, this);
            }
        }

        private void EditProfileForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            EditProfileFormStyler.PaintGradientBackground(this, e);
        }
    }
}
