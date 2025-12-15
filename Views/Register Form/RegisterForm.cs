using SpaceInvaders.Data;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // ✅ needed for MySqlCommand / transaction

namespace SpaceInvaders
{
    public partial class RegisterForm : Form
    {
        private Panel shadow;

        public RegisterForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += RegisterForm_Load;
            this.Resize += RegisterForm_Resize;
            this.FormClosed += RegisterForm_FormClosed; // cleanup like LoginForm

            btnRegister.Click += BtnRegister_Click;
            btnBackToLogin.Click += BtnBackToLogin_Click;
        }

        private void RegisterForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Clean up styler resources
            RegisterFormStyler.Dispose();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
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
                pbGifBackground.BackColor = Color.Black;
            }

            RegisterFormStyler.SetupStaticUI(
                btnRegister,
                btnBackToLogin,
                pnlUsername,
                pnlEmail,
                pnlPassword,
                pnlFirstName,
                pnlLastName,
                pnlAge,
                pnlContact
            );

            RegisterFormStyler.SetPlaceholder(txtUsername, "Username");
            RegisterFormStyler.SetPlaceholder(txtEmail, "Email");
            RegisterFormStyler.SetPlaceholder(txtPassword, "Password", isPassword: true);
            RegisterFormStyler.SetPlaceholder(txtFirstName, "First Name");
            RegisterFormStyler.SetPlaceholder(txtLastName, "Last Name");
            RegisterFormStyler.SetPlaceholder(txtAge, "Age");
            RegisterFormStyler.SetPlaceholder(txtContact, "Contact Number");
            CenterCard();

            this.Resize += (s, ev) => CenterCard();
            ApplyUI();
        }

        private void CenterCard()
        {
            pnlCard.Left = (ClientSize.Width - pnlCard.Width) / 2;
            pnlCard.Top = (ClientSize.Height - pnlCard.Height) / 2;
        }

        private void RegisterForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            shadow = RegisterFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                pnlUsername,
                pnlEmail,
                pnlPassword,
                pnlFirstName,
                pnlLastName,
                pnlAge,
                pnlContact,
                btnRegister,
                btnBackToLogin,
                txtUsername,
                txtEmail,
                txtPassword,
                txtFirstName,
                txtLastName,
                txtAge,
                txtContact
            );
        }

        // =========================
        // VALIDATION HELPERS
        // =========================

        // username must be unique (compare across tables)
        private bool IsUsernameUniqueAcrossTables(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            try
            {
                object c1 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_info WHERE UserName = @un;",
                    cmd => cmd.Parameters.AddWithValue("@un", username));

                if (c1 != null && int.TryParse(c1.ToString(), out int n1) && n1 > 0)
                    return false;

                object c2 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM login_info WHERE UserName = @un;",
                    cmd => cmd.Parameters.AddWithValue("@un", username));

                if (c2 != null && int.TryParse(c2.ToString(), out int n2) && n2 > 0)
                    return false;

                object c3 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_statistics WHERE UserName = @un;",
                    cmd => cmd.Parameters.AddWithValue("@un", username));

                if (c3 != null && int.TryParse(c3.ToString(), out int n3) && n3 > 0)
                    return false;

                // ✅ ALSO check user_status uniqueness (since you're inserting there now)
                object c4 = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_status WHERE username = @un;",
                    cmd => cmd.Parameters.AddWithValue("@un", username));

                if (c4 != null && int.TryParse(c4.ToString(), out int n4) && n4 > 0)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        // ✅ email must also be unique (check user_info since Email lives there)
        private bool IsEmailUnique(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                object c = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM user_info WHERE Email = @em;",
                    cmd => cmd.Parameters.AddWithValue("@em", email));

                if (c != null && int.TryParse(c.ToString(), out int n) && n > 0)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        // age must be 18++
        private bool AgeMeetsRules(string ageText, out int age)
        {
            age = 0;
            if (!int.TryParse(ageText?.Trim(), out age)) return false;
            return age >= 18;
        }

        // email must be: hed-user@smu.edu.ph
        private bool IsValidSmuEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            return Regex.IsMatch(
                email.Trim(),
                @"^hed-[A-Za-z0-9._%+\-]+@smu\.edu\.ph$",
                RegexOptions.IgnoreCase
            );
        }

        // contact number must be a number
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

        // password must be 8+ chars with 1 uppercase + 1 number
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

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = txtUsername.Text.Trim();
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string contact = txtContact.Text.Trim();
                string ageText = txtAge.Text.Trim();

                if (string.IsNullOrWhiteSpace(userName) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(ageText) ||
                    string.IsNullOrWhiteSpace(contact))
                {
                    HudMessageBox.Show(
                        "Please complete all required fields.",
                        "INCOMPLETE DATA",
                        HudMessageBoxButtons.OK,
                        HudMessageBoxIcon.Warning,
                        this
                    );
                    return;
                }

                string errors = "";

                // username unique
                if (!IsUsernameUniqueAcrossTables(userName))
                    errors += "• Username must be unique.\n";

                // age 18+
                if (!AgeMeetsRules(ageText, out int age))
                    errors += "• Age must be 18+\n";

                // email format + unique
                if (!IsValidSmuEmail(email))
                {
                    errors += "• Email must be in this format: hed-user@smu.edu.ph\n";
                }
                else
                {
                    if (!IsEmailUnique(email))
                        errors += "• Email must be unique.\n";
                }

                // contact numeric
                if (!IsContactNumberNumeric(contact))
                    errors += "• Contact number must be a number.\n";

                // password rule
                if (!PasswordMeetsRules(password))
                    errors += "• Password Format Invalid\n";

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

                // =========================
                // ✅ INSERTS + NEW user_status (all in one transaction)
                // =========================
                using (var conn = DbConnectionFactory.Create())
                {
                    conn.Open();

                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1) user_info -> get new Id
                            string qUserInfo = @"
INSERT INTO user_info
    (UserName, FirstName, LastName, Age, Email, Contact_Number)
VALUES
    (@UserName, @FirstName, @LastName, @Age, @Email, @Contact);
SELECT LAST_INSERT_ID();";

                            int newId = 0;
                            using (var cmd = new MySqlCommand(qUserInfo, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@UserName", userName);
                                cmd.Parameters.AddWithValue("@FirstName", firstName);
                                cmd.Parameters.AddWithValue("@LastName", lastName);
                                cmd.Parameters.AddWithValue("@Age", age);
                                cmd.Parameters.AddWithValue("@Email", email);
                                cmd.Parameters.AddWithValue("@Contact", contact);

                                object res = cmd.ExecuteScalar();
                                int.TryParse(res?.ToString(), out newId);
                            }

                            if (newId <= 0)
                                throw new Exception("Failed to generate user ID.");

                            // 2) login_info (same Id)
                            string qLogin = @"
INSERT INTO login_info
    (Id, UserName, Password)
VALUES
    (@Id, @UserName, @Password);";

                            using (var cmd = new MySqlCommand(qLogin, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Id", newId);
                                cmd.Parameters.AddWithValue("@UserName", userName);
                                cmd.Parameters.AddWithValue("@Password", password);
                                cmd.ExecuteNonQuery();
                            }

                            // 3) user_statistics (same Id)
                            string qStats = @"
INSERT INTO user_statistics
    (Id, UserName, rps_score, total_xp)
VALUES
    (@Id, @UserName, 0, 0);";

                            using (var cmd = new MySqlCommand(qStats, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Id", newId);
                                cmd.Parameters.AddWithValue("@UserName", userName);
                                cmd.ExecuteNonQuery();
                            }

                            // ✅ 4) user_status (same Id) — status defaults to 'active'
                            string qStatus = @"
INSERT INTO user_status
    (id, username)
VALUES
    (@Id, @UserName);";

                            using (var cmd = new MySqlCommand(qStatus, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Id", newId);
                                cmd.Parameters.AddWithValue("@UserName", userName);
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                HudMessageBox.Show(
                    "Registration successful!\nYou may now log in.",
                    "WELCOME PILOT",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Success,
                    this
                );

                LoginForm form = new LoginForm();
                form.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                HudMessageBox.Show(
                    "Registration failed:\n" + ex.Message,
                    "ERROR",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Error,
                    this
                );
            }
        }

        private void BtnBackToLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}
