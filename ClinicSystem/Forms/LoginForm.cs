using ClinicSystem.DAL;
using ClinicSystem.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Panel pnlLeft, pnlRight;

        public LoginForm()
        {
            Text = "Clinic Management System – Login";
            Size = new Size(850, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            BuildUI();
        }

        private void BuildUI()
        {
            // ── LEFT PANEL (Branding) ──────────────────────────
            pnlLeft = new Panel()
            {
                Size = new Size(400, 520),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 58, 92)
            };

            var circle1 = new Panel()
            {
                Size = new Size(300, 300),
                Location = new Point(-80, -80),
                BackColor = Color.FromArgb(35, 75, 120)
            };
            MakeCircle(circle1);

            var circle2 = new Panel()
            {
                Size = new Size(200, 200),
                Location = new Point(220, 320),
                BackColor = Color.FromArgb(20, 45, 75)
            };
            MakeCircle(circle2);

            var lblHospital = new Label()
            {
                Text = "🏥",
                Font = new Font("Segoe UI", 48),
                ForeColor = Color.White,
                Location = new Point(0, 130),
                Size = new Size(400, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSystemName = new Label()
            {
                Text = "Clinic Management\nSystem",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 215),
                Size = new Size(400, 70),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTagline = new Label()
            {
                Text = "Efficient • Reliable • Professional",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(174, 214, 241),
                Location = new Point(0, 290),
                Size = new Size(400, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblVersion = new Label()
            {
                Text = "v1.0.0",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(100, 140, 180),
                Location = new Point(0, 470),
                Size = new Size(400, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlLeft.Controls.AddRange(new Control[] {
                circle1, circle2, lblHospital,
                lblSystemName, lblTagline, lblVersion
            });

            // ── RIGHT PANEL (Login Form) ───────────────────────
            pnlRight = new Panel()
            {
                Size = new Size(450, 520),
                Location = new Point(400, 0),
                BackColor = Color.White
            };

            var lblWelcome = new Label()
            {
                Text = "Welcome!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Location = new Point(40, 70),
                Size = new Size(370, 40)
            };

            var lblSubtitle = new Label()
            {
                Text = "Sign in to your account",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(40, 115),
                Size = new Size(370, 22)
            };

            var divider = new Panel()
            {
                Location = new Point(40, 145),
                Size = new Size(370, 2),
                BackColor = Color.FromArgb(235, 237, 239)
            };

            var lblUser = new Label()
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(40, 165),
                Size = new Size(370, 18)
            };

            var pnlUsername = new Panel()
            {
                Location = new Point(40, 185),
                Size = new Size(370, 45),
                BackColor = Color.FromArgb(245, 246, 250),
                Padding = new Padding(10, 0, 0, 0)
            };
            pnlUsername.Paint += DrawBorder;

            var lblUserIcon = new Label()
            {
                Text = "👤",
                Location = new Point(8, 10),
                Size = new Size(30, 25),
                Font = new Font("Segoe UI", 12)
            };

            txtUsername = new TextBox()
            {
                Location = new Point(42, 11),
                Size = new Size(315, 23),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 246, 250),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Enter your username"
            };
            pnlUsername.Controls.AddRange(new Control[] { lblUserIcon, txtUsername });

            var lblPass = new Label()
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(40, 245),
                Size = new Size(370, 18)
            };

            var pnlPassword = new Panel()
            {
                Location = new Point(40, 265),
                Size = new Size(370, 45),
                BackColor = Color.FromArgb(245, 246, 250)
            };
            pnlPassword.Paint += DrawBorder;

            var lblPassIcon = new Label()
            {
                Text = "🔒",
                Location = new Point(8, 10),
                Size = new Size(30, 25),
                Font = new Font("Segoe UI", 12)
            };

            txtPassword = new TextBox()
            {
                Location = new Point(42, 11),
                Size = new Size(315, 23),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 246, 250),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●',
                PlaceholderText = "Enter your password"
            };
            pnlPassword.Controls.AddRange(new Control[] { lblPassIcon, txtPassword });

            lblError = new Label()
            {
                ForeColor = Color.FromArgb(231, 76, 60),
                Location = new Point(40, 320),
                Size = new Size(370, 20),
                Font = new Font("Segoe UI", 9),
                Text = ""
            };

            btnLogin = new Button()
            {
                Text = "SIGN IN",
                Location = new Point(40, 348),
                Size = new Size(370, 48),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 80, 130);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 40, 70);
            btnLogin.Click += BtnLogin_Click;

            var lblFooter = new Label()
            {
                Text = "© 2026 Simple Clinic System. All rights reserved.",
                Font = new Font("Segoe UI", 7),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(40, 460),
                Size = new Size(370, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlRight.Controls.AddRange(new Control[] {
                lblWelcome, lblSubtitle, divider,
                lblUser, pnlUsername,
                lblPass, pnlPassword,
                lblError, btnLogin, lblFooter
            });

            AcceptButton = btnLogin;
            Controls.AddRange(new Control[] { pnlLeft, pnlRight });
        }

        private void DrawBorder(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var panel = sender as Panel;
            ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle,
                Color.FromArgb(210, 215, 220), ButtonBorderStyle.Solid);
        }

        private void MakeCircle(Panel p)
        {
            p.Region = new Region(new System.Drawing.Drawing2D.GraphicsPath());
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, p.Width, p.Height);
            p.Region = new Region(path);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            btnLogin.Text = "Signing in...";
            btnLogin.Enabled = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "⚠ Please enter username and password.";
                btnLogin.Text = "SIGN IN";
                btnLogin.Enabled = true;
                return;
            }

            try
            {
                var user = UserDAL.Login(
                    txtUsername.Text.Trim(),
                    txtPassword.Text.Trim());

                if (user == null)
                {
                    lblError.Text = "⚠ Invalid username or password.";
                    btnLogin.Text = "SIGN IN";
                    btnLogin.Enabled = true;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // ── Set all session fields including DoctorId.
                //    DoctorId comes from users.doctor_id (FK → doctors.doctor_id).
                //    Without this, GetQueueForDoctor() filters on 0 and returns nothing.
                SessionHelper.UserId = user.UserId;
                SessionHelper.Username = user.Username;
                SessionHelper.FullName = user.FullName;
                SessionHelper.Role = user.Role;
                SessionHelper.DoctorId = user.DoctorId; // ← THE KEY FIX

                if (SessionHelper.Role == "Doctor")
                    new DoctorDashboardForm().Show();
                else if (SessionHelper.Role == "Receptionist")
                    new ReceptionistDashboardForm().Show();
                else
                    new MainForm().Show();

                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnLogin.Text = "SIGN IN";
                btnLogin.Enabled = true;
            }
        }
    }
}