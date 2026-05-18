using ClinicSystem.DAL;
using ClinicSystem.Helpers;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private Label lblTitle, lblUser, lblPass, lblError;

        public LoginForm()
        {
            Text            = "Clinic Management System – Login";
            Size            = new System.Drawing.Size(380, 300);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = System.Drawing.Color.FromArgb(240, 248, 255);

            lblTitle = new Label { Text = "🏥  Simple Clinic System", Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                                   Location = new System.Drawing.Point(40, 20), Size = new System.Drawing.Size(300, 30), TextAlign = System.Drawing.ContentAlignment.MiddleCenter };

            lblUser = new Label { Text = "Username:", Location = new System.Drawing.Point(60, 80), Size = new System.Drawing.Size(80, 22) };
            txtUsername = new TextBox { Location = new System.Drawing.Point(150, 78), Size = new System.Drawing.Size(160, 22) };

            lblPass = new Label { Text = "Password:", Location = new System.Drawing.Point(60, 120), Size = new System.Drawing.Size(80, 22) };
            txtPassword = new TextBox { Location = new System.Drawing.Point(150, 118), Size = new System.Drawing.Size(160, 22), PasswordChar = '*' };

            lblError = new Label { ForeColor = System.Drawing.Color.Red, Location = new System.Drawing.Point(60, 155), Size = new System.Drawing.Size(260, 20), Text = "" };

            btnLogin = new Button { Text = "Login", Location = new System.Drawing.Point(130, 185), Size = new System.Drawing.Size(110, 35),
                                    BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White,
                                    FlatStyle = FlatStyle.Flat };
            btnLogin.Click += BtnLogin_Click;

            // Allow Enter key to login
            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, lblError, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Please enter username and password.";
                return;
            }

            try
            {
                var user = UserDAL.Login(txtUsername.Text.Trim(), txtPassword.Text.Trim());
                if (user == null)
                {
                    lblError.Text = "Invalid username or password.";
                    return;
                }

                SessionHelper.UserId   = user.UserId;
                SessionHelper.Username = user.Username;
                SessionHelper.FullName = user.FullName;
                SessionHelper.Role     = user.Role;

                new MainForm().Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
