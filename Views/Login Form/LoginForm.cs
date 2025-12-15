using SpaceInvaders.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

// ✅ added
using MySql.Data.MySqlClient;
using SpaceInvaders.Data;

namespace SpaceInvaders
{
    public partial class LoginForm : Form
    {
        private Panel shadow;

        private const string PH_USERNAME = "Username";
        private const string PH_PASSWORD = "Password";

        private readonly Color PlaceholderColor = Color.Gray;
        private readonly Color InputColor = ColorTranslator.FromHtml("#E6FFF9");

        public LoginForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Load += LoginForm_Load;
            this.Resize += LoginForm_Resize;
            this.FormClosed += LoginForm_FormClosed;  // Added for cleanup

            btnLogin.Click += BtnLogin_Click;
            lblRegister.Click += LblRegister_Click;
            ForgotPasswordlbl.Click += ForgotPasswordlbl_Click;

            this.AcceptButton = btnLogin;

            txtUsername.Enter += TxtUsername_Enter;
            txtUsername.Leave += TxtUsername_Leave;

            txtPassword.Enter += TxtPassword_Enter;
            txtPassword.Leave += TxtPassword_Leave;
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Clean up styler resources
            LoginFormStyler.Dispose();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Background GIF
            try
            {
                pbGifBackground.Image = Image.FromFile("space.gif");

                pbGifBackground.Dock = DockStyle.Fill;
                pbGifBackground.SizeMode = PictureBoxSizeMode.StretchImage;
                pbGifBackground.SendToBack();
            }
            catch
            {
                pbGifBackground.BackColor = Color.Black;
            }

            // ✅ Safety: ensure card is above background
            pnlCard.BringToFront();

            LoginFormStyler.SetupStaticUI(
                btnLogin,
                lblRegister,
                panelUsername,
                panelPass
            );

            ApplyUsernamePlaceholder();
            ApplyPasswordPlaceholder();

            ApplyUI();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            ApplyUI();
        }

        private void ApplyUI()
        {
            // ✅ if lblTitle ever becomes null (designer issues), don't crash
            if (lblTitle == null) return;

            shadow = LoginFormStyler.ApplyRuntimeTweaks(
                this,
                pnlCard,
                shadow,
                lblTitle,
                panelUsername,
                panelPass,
                btnLogin,
                lblRegister,
                txtUsername,
                txtPassword,
                ForgotPasswordlbl
            );
        }

        private void TxtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == PH_USERNAME)
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = InputColor;
            }
        }

        private void TxtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
                ApplyUsernamePlaceholder();
        }

        private void ApplyUsernamePlaceholder()
        {
            txtUsername.Text = PH_USERNAME;
            txtUsername.ForeColor = PlaceholderColor;
        }

        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == PH_PASSWORD)
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = InputColor;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void TxtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
                ApplyPasswordPlaceholder();
        }

        private void ApplyPasswordPlaceholder()
        {
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.Text = PH_PASSWORD;
            txtPassword.ForeColor = PlaceholderColor;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string userName = (txtUsername.Text == PH_USERNAME) ? "" : txtUsername.Text;
            string password = (txtPassword.Text == PH_PASSWORD) ? "" : txtPassword.Text;

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                HudMessageBox.Show(
                    "Please enter your username and password.",
                    "INPUT REQUIRED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Warning,
                    this
                );
                return;
            }

            // ✅ NEW: block login if banned
            if (IsUserBanned(userName))
            {
                HudMessageBox.Show(
                    "ACCESS OVERRIDDEN.\n\nYour account has been marked as BANNED.\nIf you think this is a mistake, contact an admin.",
                    "BANNED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Error,
                    this
                );
                return;
            }

            // ✅ SWITCHED UP: get userId directly from credentials
            int userId = GetUserIdByCredentials(userName, password);

            if (userId > 0)
            {
                OpenFormByName("SpaceInvaders.DashboardForm", userId);
                this.Hide();
            }
            else
            {
                HudMessageBox.Show(
                    "Wrong username or password.",
                    "ACCESS DENIED",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Error,
                    this
                );
            }
        }

        // ✅ NEW: checks user_status table, if status == "banned" => block login
        private bool IsUserBanned(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return false;

            try
            {
                const string q = @"
SELECT status
FROM user_status
WHERE username = @un
LIMIT 1;";

                object res = DbHelper.ExecuteScalar(q, cmd =>
                {
                    cmd.Parameters.AddWithValue("@un", userName.Trim());
                });

                string status = res?.ToString()?.Trim() ?? "";
                return string.Equals(status, "banned", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                // if table/column missing, don't hard-block logins
                return false;
            }
        }

        // ✅ NEW: returns Id ONLY if username+password match
        // Tries common schemas safely (no crash if table/column doesn’t exist).
        private int GetUserIdByCredentials(string userName, string password)
        {
            // 1) If your password is stored in user_info (some schemas do this)
            try
            {
                const string q1 = "SELECT Id FROM user_info WHERE UserName = @uname AND Password = @pass LIMIT 1;";
                object res1 = DbHelper.ExecuteScalar(q1, cmd =>
                {
                    cmd.Parameters.AddWithValue("@uname", userName);
                    cmd.Parameters.AddWithValue("@pass", password);
                });

                if (res1 != null && int.TryParse(res1.ToString(), out int id1))
                    return id1;
            }
            catch { }

            // 2) If your password is stored in login_info (like your old working program)
            try
            {
                const string q2 = @"
SELECT ui.Id
FROM user_info ui
JOIN login_info li ON li.UserName = ui.UserName
WHERE ui.UserName = @uname AND li.Password = @pass
LIMIT 1;";
                object res2 = DbHelper.ExecuteScalar(q2, cmd =>
                {
                    cmd.Parameters.AddWithValue("@uname", userName);
                    cmd.Parameters.AddWithValue("@pass", password);
                });

                if (res2 != null && int.TryParse(res2.ToString(), out int id2))
                    return id2;
            }
            catch { }

            // 3) If login is stored in a table named users (common)
            try
            {
                const string q3 = "SELECT Id FROM users WHERE UserName = @uname AND Password = @pass LIMIT 1;";
                object res3 = DbHelper.ExecuteScalar(q3, cmd =>
                {
                    cmd.Parameters.AddWithValue("@uname", userName);
                    cmd.Parameters.AddWithValue("@pass", password);
                });

                if (res3 != null && int.TryParse(res3.ToString(), out int id3))
                    return id3;
            }
            catch { }

            return 0;
        }

        private void ForgotPasswordlbl_Click(object sender, EventArgs e)
        {
            OpenFormByName("SpaceInvaders.ForgotPasswordForm");
            this.Hide();
        }

        private void LblRegister_Click(object sender, EventArgs e)
        {
            OpenFormByName("SpaceInvaders.RegisterForm");
            this.Hide();
        }

        private void OpenFormByName(string fullTypeName, params object[] args)
        {
            try
            {
                Type t = Type.GetType(fullTypeName);

                if (t == null)
                {
                    HudMessageBox.Show(
                        $"Form not found yet:\n{fullTypeName}",
                        "FORM MISSING",
                        HudMessageBoxButtons.OK,
                        HudMessageBoxIcon.Warning,
                        this
                    );
                    this.Show();
                    return;
                }

                Form f = (Form)Activator.CreateInstance(t, args);
                f.FormClosed += (s, e) => this.Show();
                f.Show();
            }
            catch (Exception ex)
            {
                HudMessageBox.Show(
                    $"Could not open form:\n{fullTypeName}\n\n{ex.Message}",
                    "ERROR",
                    HudMessageBoxButtons.OK,
                    HudMessageBoxIcon.Error,
                    this
                );
                this.Show();
            }
        }

        private void LoginForm_Load_1(object sender, EventArgs e) { }
        private void btnLogin_Click_1(object sender, EventArgs e) { }
    }
}
