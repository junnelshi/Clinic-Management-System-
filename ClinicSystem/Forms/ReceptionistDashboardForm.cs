using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClinicSystem.Helpers;

namespace ClinicSystem.Forms
{
    public class ReceptionistDashboardForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlTopBar;
        private Label lblPageTitle;

        public ReceptionistDashboardForm()
        {
            Text = "Clinic Management System — Receptionist";
            Size = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(245, 247, 250);
            MinimumSize = new Size(1100, 650);
            BuildUI();
            ShowDashboard();
        }

        private void BuildUI()
        {
            pnlTopBar = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White
            };
            pnlTopBar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(230, 232, 235)),
                    0, 54, pnlTopBar.Width, 54);
            };

            lblPageTitle = new Label()
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Location = new Point(220, 0),
                Size = new Size(500, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblUserInfo = new Label()
            {
                Text = $"👩‍💼 {SessionHelper.FullName}  |  Receptionist",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(127, 140, 141),
                Dock = DockStyle.Right,
                Width = 300,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0)
            };

            pnlTopBar.Controls.AddRange(new Control[] { lblPageTitle, lblUserInfo });

            pnlSidebar = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = Color.FromArgb(26, 58, 92)
            };

            var pnlLogo = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(20, 45, 75)
            };

            var lblLogo = new Label()
            {
                Text = "🏥 ClinicSystem",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);

            var pnlNav = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(26, 58, 92),
                Padding = new Padding(0, 10, 0, 0)
            };

            int navY = 10;

            AddNavButton(pnlNav, "🏠   Dashboard", ref navY,
                (s, e) => { lblPageTitle.Text = "Dashboard"; ShowDashboard(); });

            AddNavSeparator(pnlNav, "MANAGEMENT", ref navY);

            AddNavButton(pnlNav, "👥   Patients", ref navY,
                (s, e) => { lblPageTitle.Text = "Patients"; OpenContent(new PatientForm()); });

            AddNavButton(pnlNav, "📅   Appointments", ref navY,
                (s, e) => { lblPageTitle.Text = "Appointments"; OpenContent(new AppointmentForm()); });

            AddNavButton(pnlNav, "💰   Billing", ref navY,
                (s, e) => { lblPageTitle.Text = "Billing"; OpenContent(new BillingForm()); });

            AddNavSeparator(pnlNav, "NOTIFICATIONS", ref navY);

            AddNavButton(pnlNav, "🔔   Notifications", ref navY,
                (s, e) => { lblPageTitle.Text = "Notifications"; ShowNotifications(); });

            var btnLogout = new Button()
            {
                Text = "🚪   Logout",
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                SessionHelper.Clear();
                new LoginForm().Show();
                Close();
            };

            pnlSidebar.Controls.Add(pnlNav);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnLogout);

            pnlContent = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTopBar);
        }

        private void AddNavButton(Panel parent, string text, ref int y, EventHandler click)
        {
            var btn = new Button()
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(210, 45),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 80, 130);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 40, 70);
            btn.Click += click;
            parent.Controls.Add(btn);
            y += 45;
        }

        private void AddNavSeparator(Panel parent, string text, ref int y)
        {
            var lbl = new Label()
            {
                Text = text,
                Location = new Point(15, y + 8),
                Size = new Size(180, 18),
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 140, 180)
            };
            parent.Controls.Add(lbl);
            y += 35;
        }

        private void OpenContent(Form form)
        {
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Normal;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        // ── Exact copy of PatientForm's dgv ──
        private DataGridView CreateStyledDGV()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
        }

        private void ShowDashboard()
        {
            pnlContent.Controls.Clear();

            var pnlDash = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            var pnlCards = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            int totalPatients = 0, todayAppts = 0,
                waitingPatients = 0, unreadNotifs = 0;
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    var cmd = new MySqlCommand("SELECT COUNT(*) FROM patients", conn);
                    totalPatients = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM appointments WHERE appt_date=CURDATE()", conn);
                    todayAppts = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM patients WHERE status='Waiting'", conn);
                    waitingPatients = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM notifications WHERE is_read=0", conn);
                    unreadNotifs = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { }

            int cx = 0;
            AddStatCard(pnlCards, ref cx, "👥 Total Patients",
                totalPatients.ToString(), Color.FromArgb(52, 152, 219));
            AddStatCard(pnlCards, ref cx, "📅 Today's Appointments",
                todayAppts.ToString(), Color.FromArgb(39, 174, 96));
            AddStatCard(pnlCards, ref cx, "⏳ Waiting Patients",
                waitingPatients.ToString(), Color.FromArgb(230, 126, 34));
            if (unreadNotifs > 0)
                AddStatCard(pnlCards, ref cx, "🔔 New Notifications",
                    unreadNotifs.ToString(), Color.FromArgb(231, 76, 60));

            var lblQueue = new Label()
            {
                Text = "Patient Queue",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 8, 0, 0)
            };

            var dgv = CreateStyledDGV();

            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT 
                                    CONCAT(first_name,' ',last_name) AS 'Patient Name',
                                    status AS 'Status',
                                    created_at AS 'Registered'
                                    FROM patients
                                    ORDER BY created_at DESC
                                    LIMIT 15";
                    var adapter = new MySqlDataAdapter(query, conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch { }

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            pnlTable.Controls.Add(dgv);
            pnlTable.Controls.Add(lblQueue);

            pnlDash.Controls.Add(pnlTable);
            pnlDash.Controls.Add(pnlCards);
            pnlContent.Controls.Add(pnlDash);
        }

        private void ShowNotifications()
        {
            pnlContent.Controls.Clear();

            var dgv = CreateStyledDGV();

            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT message AS 'Message',
                                    type AS 'Type',
                                    created_at AS 'Time',
                                    CASE WHEN is_read=0 THEN '🔴 NEW'
                                    ELSE '✅ Read' END AS 'Status'
                                    FROM notifications
                                    ORDER BY created_at DESC";
                    var adapter = new MySqlDataAdapter(query, conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    var cmd = new MySqlCommand("UPDATE notifications SET is_read=1", conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            var lblSub = new Label()
            {
                Text = "All notifications — marked as read on open",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 25
            };

            pnlTable.Controls.Add(dgv);
            pnlTable.Controls.Add(lblSub);
            pnlContent.Controls.Add(pnlTable);
        }

        private void AddStatCard(Panel parent, ref int x,
            string title, string value, Color color)
        {
            var card = new Panel()
            {
                Location = new Point(x, 5),
                Size = new Size(190, 115),
                BackColor = Color.White
            };

            var accent = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = color
            };

            var lblValue = new Label()
            {
                Text = value,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 20),
                Size = new Size(160, 45),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblTitle = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(15, 68),
                Size = new Size(165, 30)
            };

            card.Controls.AddRange(new Control[] { accent, lblValue, lblTitle });
            parent.Controls.Add(card);
            x += 200;
        }
    }
}