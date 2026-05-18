using ClinicSystem.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class MainForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Panel pnlDashboard;

        private bool _loggingOut = false;

        public MainForm()
        {
            Text = "Clinic Management System";
            Size = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(245, 247, 250);
            MinimumSize = new Size(1100, 650);
            BuildUI();
            ShowDashboard();
            // Only shut down if user clicked X, not if they logged out
            FormClosed += (s, e) => { if (!_loggingOut) Application.Exit(); };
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
                Size = new Size(400, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblUserInfo = new Label()
            {
                Text = $"👤 {SessionHelper.FullName}  |  {SessionHelper.Role}",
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

            AddNavButton(pnlNav, "🏠   Dashboard", ref navY, (s, e) =>
            {
                lblPageTitle.Text = "Dashboard";
                ShowDashboard();
            });

            AddNavSeparator(pnlNav, "MANAGEMENT", ref navY);

            AddNavButton(pnlNav, "👤   Patients", ref navY, (s, e) =>
            {
                lblPageTitle.Text = "Patients";
                OpenContent(new PatientForm());
            });

            AddNavButton(pnlNav, "📅   Appointments", ref navY, (s, e) =>
            {
                lblPageTitle.Text = "Appointments";
                OpenContent(new AppointmentForm());
            });

            AddNavButton(pnlNav, "💰   Billing", ref navY, (s, e) =>
            {
                lblPageTitle.Text = "Billing";
                OpenContent(new BillingForm());
            });

            AddNavButton(pnlNav, "💊   Medicine", ref navY, (s, e) =>
            {
                lblPageTitle.Text = "Medicine Inventory";
                OpenContent(new MedicineForm());
            });

            if (SessionHelper.IsAdmin)
            {
                AddNavSeparator(pnlNav, "ADMIN ONLY", ref navY);

                AddNavButton(pnlNav, "🩺   Doctors", ref navY, (s, e) =>
                {
                    lblPageTitle.Text = "Doctors";
                    OpenContent(new DoctorForm());
                });

                AddNavButton(pnlNav, "📊   Reports", ref navY, (s, e) =>
                {
                    lblPageTitle.Text = "Reports";
                    ShowReportMenu();
                });

                AddNavButton(pnlNav, "⚙️   Users", ref navY, (s, e) =>
                {
                    lblPageTitle.Text = "User Management";
                    OpenContent(new UserForm());
                });
            }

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
                _loggingOut = true;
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

            pnlDashboard = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10)
            };

            var pnlCards = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            int totalPatients = 0, todayAppts = 0, unpaidBills = 0, lowStock = 0;
            decimal totalRevenue = 0;

            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    var cmd = new MySqlCommand("SELECT COUNT(*) FROM patients", conn);
                    totalPatients = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM appointments WHERE appt_date = CURDATE()", conn);
                    todayAppts = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM billing WHERE payment_status='Unpaid'", conn);
                    unpaidBills = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COALESCE(SUM(total_amount),0) FROM billing WHERE payment_status='Paid'", conn);
                    totalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM medicines WHERE quantity <= low_stock_alert", conn);
                    lowStock = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { }

            int cardX = 0;
            AddStatCard(pnlCards, ref cardX, "👥 Total Patients",
                totalPatients.ToString(), Color.FromArgb(52, 152, 219));
            AddStatCard(pnlCards, ref cardX, "📅 Today's Appointments",
                todayAppts.ToString(), Color.FromArgb(39, 174, 96));
            AddStatCard(pnlCards, ref cardX, "💵 Total Revenue",
                $"₱{totalRevenue:N0}", Color.FromArgb(155, 89, 182));
            AddStatCard(pnlCards, ref cardX, "⏳ Unpaid Bills",
                unpaidBills.ToString(), Color.FromArgb(230, 126, 34));
            if (lowStock > 0)
                AddStatCard(pnlCards, ref cardX, "💊 Low Stock",
                    lowStock.ToString(), Color.FromArgb(231, 76, 60));

            var lblRecent = new Label()
            {
                Text = "Recent Appointments",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock = DockStyle.Top,
                Height = 35,
                Padding = new Padding(0, 8, 0, 0)
            };

            var dgvRecent = CreateStyledDGV();

            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string sql = @"SELECT 
                                  a.appt_date AS 'Date',
                                  a.appt_time AS 'Time',
                                  CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                                  CONCAT(d.first_name,' ',d.last_name) AS 'Doctor',
                                  a.reason AS 'Reason',
                                  a.status AS 'Status'
                                  FROM appointments a
                                  JOIN patients p ON a.patient_id = p.patient_id
                                  JOIN doctors d ON a.doctor_id = d.doctor_id
                                  ORDER BY a.appt_date DESC, a.appt_time DESC
                                  LIMIT 15";
                    var adapter = new MySqlDataAdapter(sql, conn);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvRecent.DataSource = dt;
                }

                foreach (DataGridViewRow row in dgvRecent.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    if (status == "Done")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                    else if (status == "Cancelled")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                }
            }
            catch { }

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            pnlTable.Controls.Add(dgvRecent);
            pnlTable.Controls.Add(lblRecent);

            pnlDashboard.Controls.Add(pnlTable);
            pnlDashboard.Controls.Add(pnlCards);
            pnlContent.Controls.Add(pnlDashboard);
        }

        private void AddStatCard(Panel parent, ref int x, string title, string value, Color color)
        {
            var card = new Panel()
            {
                Location = new Point(x, 5),
                Size = new Size(190, 115),
                BackColor = Color.White,
                Cursor = Cursors.Default
            };

            var accent = new Panel() { Dock = DockStyle.Top, Height = 5, BackColor = color };
            var lblValue = new Label() { Text = value, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = color, Location = new Point(15, 20), Size = new Size(160, 45), TextAlign = ContentAlignment.MiddleLeft };
            var lblTitle = new Label() { Text = title, Font = new Font("Segoe UI", 8), ForeColor = Color.FromArgb(127, 140, 141), Location = new Point(15, 68), Size = new Size(165, 30) };

            card.Controls.AddRange(new Control[] { accent, lblValue, lblTitle });
            parent.Controls.Add(card);
            x += 200;
        }

        private void ShowReportMenu()
        {
            pnlContent.Controls.Clear();

            var pnlReports = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            var lblHeader = new Label()
            {
                Text = "Select a Report",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock = DockStyle.Top,
                Height = 40
            };

            int rx = 20;
            AddReportCard(pnlReports, ref rx, "📅 Daily Appointments",
                "View all appointments by date range",
                Color.FromArgb(52, 152, 219), () => OpenContent(new ReportForm("daily")));

            AddReportCard(pnlReports, ref rx, "💵 Revenue Summary",
                "View billing and revenue statistics",
                Color.FromArgb(39, 174, 96), () => OpenContent(new ReportForm("revenue")));

            pnlReports.Controls.Add(lblHeader);
            pnlContent.Controls.Add(pnlReports);
        }

        private void AddReportCard(Panel parent, ref int x,
            string title, string desc, Color color, Action onClick)
        {
            var card = new Button()
            {
                Location = new Point(x, 50),
                Size = new Size(220, 130),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.FlatAppearance.BorderColor = color;
            card.FlatAppearance.BorderSize = 2;
            card.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 248, 255);
            card.Click += (s, e) => onClick();

            var accent = new Panel() { Dock = DockStyle.Top, Height = 6, BackColor = color };
            var lblT = new Label() { Text = title, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = color, Location = new Point(10, 20), Size = new Size(200, 30), TextAlign = ContentAlignment.MiddleCenter };
            var lblD = new Label() { Text = desc, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Location = new Point(10, 55), Size = new Size(200, 40), TextAlign = ContentAlignment.MiddleCenter };

            card.Controls.AddRange(new Control[] { accent, lblT, lblD });
            parent.Controls.Add(card);
            x += 240;
        }
    }
}