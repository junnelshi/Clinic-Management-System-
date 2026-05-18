using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClinicSystem.Helpers;
using ClinicSystem.DAL;

namespace ClinicSystem.Forms
{
    public class DoctorDashboardForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlTopBar;
        private Label lblPageTitle;

        public DoctorDashboardForm()
        {
            Text = "Clinic Management System — Doctor";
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
                Text = $"👨‍⚕️ {SessionHelper.FullName}  |  Doctor",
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

            AddNavSeparator(pnlNav, "PATIENT CARE", ref navY);

            AddNavButton(pnlNav, "👥   Patient Queue", ref navY,
                (s, e) => { lblPageTitle.Text = "Patient Queue"; ShowPatientQueue(); });

            AddNavButton(pnlNav, "📋   Patient History", ref navY,
                (s, e) => { lblPageTitle.Text = "Patient History"; ShowPatientHistory(); });

            AddNavButton(pnlNav, "💊   Prescription Pad", ref navY,
                (s, e) => { lblPageTitle.Text = "Prescription Pad"; ShowPrescriptionPad(); });

            AddNavButton(pnlNav, "📄   My Prescriptions", ref navY,
                (s, e) => { lblPageTitle.Text = "My Prescriptions"; ShowMyPrescriptions(); });

            AddNavButton(pnlNav, "📝   Add Diagnosis", ref navY,
                (s, e) => { lblPageTitle.Text = "Add Diagnosis"; ShowPatientQueueForDiagnosis(); });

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
                RowHeadersVisible = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(26, 58, 92),
                    SelectionForeColor = Color.White
                }
            };
        }

        // ═══════════════════════════════════════════
        //  DASHBOARD
        // ═══════════════════════════════════════════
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

            int waiting = 0, todayAppts = 0, doneToday = 0, myRxToday = 0;
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM appointments WHERE appt_date >= CURDATE() AND status='Pending'", conn);
                    waiting = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM appointments WHERE appt_date=CURDATE()", conn);
                    todayAppts = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM appointments WHERE status='Done' AND appt_date=CURDATE()", conn);
                    doneToday = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM prescriptions WHERE doctor_id=@did AND DATE(created_at)=CURDATE()", conn);
                    cmd.Parameters.AddWithValue("@did", SessionHelper.UserId);
                    myRxToday = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { }

            int cx = 0;
            AddStatCard(pnlCards, ref cx, "⏳ Pending Queue",
                waiting.ToString(), Color.FromArgb(230, 126, 34));
            AddStatCard(pnlCards, ref cx, "📅 Today's Appointments",
                todayAppts.ToString(), Color.FromArgb(52, 152, 219));
            AddStatCard(pnlCards, ref cx, "✅ Done Today",
                doneToday.ToString(), Color.FromArgb(39, 174, 96));
            AddStatCard(pnlCards, ref cx, "💊 My Rx Today",
                myRxToday.ToString(), Color.FromArgb(155, 89, 182));

            var lblQueue = new Label()
            {
                Text = "Current Patient Queue",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 8, 0, 0)
            };

            var dgv = CreateStyledDGV();
            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.Columns["patient_id"] != null)
                    dgv.Columns["patient_id"].Visible = false;
            };
            dgv.DataSource = PatientDAL.GetQueueForDoctor();

            var btnConfirm = new Button()
            {
                Text = "✅ Confirm Patient Done",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += (s, e) => ConfirmPatientDone(dgv);

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            pnlTable.Controls.Add(dgv);
            pnlTable.Controls.Add(lblQueue);

            pnlDash.Controls.Add(btnConfirm);
            pnlDash.Controls.Add(pnlTable);
            pnlDash.Controls.Add(pnlCards);
            pnlContent.Controls.Add(pnlDash);
        }

        // ═══════════════════════════════════════════
        //  PATIENT QUEUE
        // ═══════════════════════════════════════════
        private void ShowPatientQueue()
        {
            pnlContent.Controls.Clear();

            var dgv = CreateStyledDGV();
            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.Columns["patient_id"] != null)
                    dgv.Columns["patient_id"].Visible = false;
            };
            dgv.DataSource = PatientDAL.GetQueueForDoctor();

            var btnConfirm = new Button()
            {
                Text = "✅ Confirm Patient Done",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += (s, e) => ConfirmPatientDone(dgv);

            var btnViewDetails = new Button()
            {
                Text = "👁 View Patient Details",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.Click += (s, e) => ViewPatientDetails(dgv);

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            pnlTable.Controls.Add(dgv);

            pnlContent.Controls.Add(pnlTable);
            pnlContent.Controls.Add(btnViewDetails);
            pnlContent.Controls.Add(btnConfirm);
        }

        // ═══════════════════════════════════════════
        //  PATIENT HISTORY
        // ═══════════════════════════════════════════
        private void ShowPatientHistory()
        {
            pnlContent.Controls.Clear();

            var pnlSearch = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            var txtSearch = new TextBox()
            {
                PlaceholderText = "Search patient name...",
                Location = new Point(15, 12),
                Width = 280,
                Height = 28,
                Font = new Font("Segoe UI", 10)
            };

            var btnSearch = new Button()
            {
                Text = "🔍 Search",
                Location = new Point(305, 10),
                Width = 100,
                Height = 30,
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            var splitMain = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            var dgvPatients = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(26, 58, 92),
                    SelectionForeColor = Color.White
                }
            };

            var pnlRight = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            var lblHistory = new Label()
            {
                Text = "← Select a patient to view history",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 35
            };

            var dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(26, 58, 92),
                    SelectionForeColor = Color.White
                }
            };

            // ── Apply row colors AFTER binding completes ──
            dgvHistory.DataBindingComplete += (s, e) =>
            {
                if (dgvHistory.Columns["Notes"] != null)
                    dgvHistory.Columns["Notes"].Visible = false;

                foreach (DataGridViewRow row in dgvHistory.Rows)
                {
                    string status = row.Cells["Status"]?.Value?.ToString();
                    row.DefaultCellStyle.BackColor = status switch
                    {
                        "Done" => Color.FromArgb(220, 255, 220),
                        "Cancelled" => Color.FromArgb(255, 220, 220),
                        "Pending" => Color.FromArgb(255, 248, 220),
                        _ => Color.White
                    };
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(26, 58, 92);
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            };

            var btnViewNotes = new Button()
            {
                Text = "📄 View Full Notes",
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnViewNotes.FlatAppearance.BorderSize = 0;
            btnViewNotes.Click += (s, e) =>
            {
                if (dgvHistory.SelectedRows.Count == 0) return;
                string notes = dgvHistory.SelectedRows[0].Cells["Notes"].Value?.ToString() ?? "";
                string date = dgvHistory.SelectedRows[0].Cells["Date"].Value?.ToString() ?? "";
                MessageBox.Show(
                    string.IsNullOrWhiteSpace(notes) ? "No notes recorded for this visit." : notes,
                    $"Notes — {date}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            pnlRight.Controls.Add(dgvHistory);
            pnlRight.Controls.Add(lblHistory);
            pnlRight.Controls.Add(btnViewNotes);

            splitMain.Panel1.Controls.Add(dgvPatients);
            splitMain.Panel2.Controls.Add(pnlRight);

            void LoadPatients(string search = "")
            {
                try
                {
                    using var conn = DBHelper.GetConnection();
                    string sql = @"SELECT DISTINCT p.patient_id,
                                   CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                                   p.gender     AS 'Gender',
                                   p.contact_no AS 'Contact'
                                   FROM patients p
                                   JOIN appointments a ON p.patient_id = a.patient_id
                                   WHERE CONCAT(p.first_name,' ',p.last_name) LIKE @s
                                   ORDER BY p.last_name";
                    var adapter = new MySqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPatients.DataSource = dt;
                }
                catch { }
            }

            dgvPatients.DataBindingComplete += (s, e) =>
            {
                if (dgvPatients.Columns["patient_id"] != null)
                    dgvPatients.Columns["patient_id"].Visible = false;
            };

            dgvPatients.SelectionChanged += (s, e) =>
            {
                if (dgvPatients.SelectedRows.Count == 0) return;

                var pidCell = dgvPatients.SelectedRows[0].Cells["patient_id"];
                if (pidCell?.Value == null || pidCell.Value == DBNull.Value) return;

                int pid = Convert.ToInt32(pidCell.Value);

                string patName = dgvPatients.SelectedRows[0].Cells["Patient"].Value?.ToString() ?? "";
                lblHistory.Text = $"📋 History for: {patName}";

                try
                {
                    using var conn = DBHelper.GetConnection();
                    string sql = @"SELECT
                                   a.appt_date AS 'Date',
                                   a.appt_time AS 'Time',
                                   a.reason    AS 'Reason',
                                   a.status    AS 'Status',
                                   a.notes     AS 'Notes'
                                   FROM appointments a
                                   WHERE a.patient_id = @pid
                                   ORDER BY a.appt_date DESC, a.appt_time DESC";
                    var adapter = new MySqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@pid", pid);
                    var dt = new DataTable();
                    adapter.Fill(dt);

                    // Rebind so DataBindingComplete fires cleanly every time
                    dgvHistory.DataSource = null;
                    dgvHistory.DataSource = dt;
                }
                catch { }
            };

            btnSearch.Click += (s, e) => LoadPatients(txtSearch.Text);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadPatients(txtSearch.Text); };

            LoadPatients();

            splitMain.Resize += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.42); } catch { }
            };
            splitMain.VisibleChanged += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.42); } catch { }
            };

            pnlContent.Controls.Add(splitMain);
            pnlContent.Controls.Add(pnlSearch);
        }

        // ═══════════════════════════════════════════
        //  PRESCRIPTION PAD
        // ═══════════════════════════════════════════
        private void ShowPrescriptionPad()
        {
            pnlContent.Controls.Clear();

            var splitMain = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            var lblPickTitle = new Label()
            {
                Text = "Select Patient from Queue",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Dock = DockStyle.Top,
                Height = 35,
                Padding = new Padding(5, 8, 0, 0)
            };

            var dgvQueue = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(26, 58, 92),
                    SelectionForeColor = Color.White
                }
            };

            var pnlLeft = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            pnlLeft.Controls.Add(dgvQueue);
            pnlLeft.Controls.Add(lblPickTitle);

            var pnlRight = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var lblRxTitle = new Label()
            {
                Text = "💊 Prescription Pad",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Dock = DockStyle.Top,
                Height = 40
            };

            var lblPatientName = new Label()
            {
                Text = "Patient: —",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(52, 152, 219),
                Dock = DockStyle.Top,
                Height = 28
            };

            var lblDoctor = new Label()
            {
                Text = $"Doctor: {SessionHelper.FullName}   |   Date: {DateTime.Today:MMMM dd, yyyy}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 25
            };

            var sep = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(220, 220, 220)
            };

            var medicineTable = LoadMedicineNames();

            var pnlHeader = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 22,
                BackColor = Color.FromArgb(245, 247, 250)
            };
            new Label() { Text = "#", Location = new Point(0, 3), Size = new Size(22, 18), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }.Let(c => pnlHeader.Controls.Add(c));
            new Label() { Text = "Medicine", Location = new Point(25, 3), Size = new Size(180, 18), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }.Let(c => pnlHeader.Controls.Add(c));
            new Label() { Text = "Dosage", Location = new Point(212, 3), Size = new Size(140, 18), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }.Let(c => pnlHeader.Controls.Add(c));
            new Label() { Text = "Frequency", Location = new Point(359, 3), Size = new Size(150, 18), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }.Let(c => pnlHeader.Controls.Add(c));
            new Label() { Text = "Duration", Location = new Point(516, 3), Size = new Size(130, 18), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }.Let(c => pnlHeader.Controls.Add(c));

            var pnlMeds = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 280,
                AutoScroll = true,
                BackColor = Color.White
            };

            int medY = 5;
            int medCount = 0;

            void AddMedRow(string medName = "", string dosage = "", string freq = "", string duration = "")
            {
                medCount++;
                int rowY = medY;

                var lblNum = new Label()
                {
                    Text = $"{medCount}.",
                    Location = new Point(0, rowY + 6),
                    Size = new Size(22, 22),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 58, 92)
                };

                var cmbMed = new ComboBox()
                {
                    Location = new Point(25, rowY),
                    Size = new Size(180, 26),
                    Font = new Font("Segoe UI", 9),
                    DropDownStyle = ComboBoxStyle.DropDown,
                    AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                    AutoCompleteSource = AutoCompleteSource.ListItems
                };
                cmbMed.Items.Add("");
                foreach (DataRow row in medicineTable.Rows)
                    cmbMed.Items.Add(row["name"].ToString());
                if (!string.IsNullOrEmpty(medName))
                    cmbMed.Text = medName;

                var txtDose = new TextBox()
                {
                    PlaceholderText = "Dosage (e.g. 500mg)",
                    Location = new Point(212, rowY),
                    Size = new Size(140, 26),
                    Font = new Font("Segoe UI", 9),
                    Text = dosage
                };

                var txtFreq = new TextBox()
                {
                    PlaceholderText = "Frequency (e.g. 3x/day)",
                    Location = new Point(359, rowY),
                    Size = new Size(150, 26),
                    Font = new Font("Segoe UI", 9),
                    Text = freq
                };

                var txtDur = new TextBox()
                {
                    PlaceholderText = "Duration (e.g. 7 days)",
                    Location = new Point(516, rowY),
                    Size = new Size(130, 26),
                    Font = new Font("Segoe UI", 9),
                    Text = duration
                };

                cmbMed.SelectedIndexChanged += (s, e) =>
                {
                    string selected = cmbMed.SelectedItem?.ToString() ?? "";
                    if (string.IsNullOrEmpty(selected)) return;
                    foreach (DataRow row in medicineTable.Rows)
                    {
                        if (row["name"].ToString() == selected)
                        {
                            string desc = row["description"].ToString();
                            string firstWord = desc.Split(' ')[0];
                            if (firstWord.Any(char.IsDigit))
                                txtDose.Text = firstWord;
                            string unit = row["unit"].ToString();
                            txtFreq.PlaceholderText = $"Frequency (e.g. 3x/day) [{unit}]";
                            break;
                        }
                    }
                };

                pnlMeds.Controls.AddRange(new Control[] { lblNum, cmbMed, txtDose, txtFreq, txtDur });
                medY += 35;
                pnlMeds.AutoScrollMinSize = new Size(0, medY + 10);
            }

            AddMedRow(); AddMedRow(); AddMedRow();

            var btnAddRow = new Button()
            {
                Text = "➕ Add Medicine Row",
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(245, 247, 250),
                ForeColor = Color.FromArgb(26, 58, 92),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAddRow.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnAddRow.Click += (s, e) => AddMedRow();

            var lblInstr = new Label()
            {
                Text = "SPECIAL INSTRUCTIONS",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.Gray,
                Dock = DockStyle.Top,
                Height = 22
            };

            var txtInstructions = new TextBox()
            {
                Multiline = true,
                Dock = DockStyle.Top,
                Height = 70,
                Font = new Font("Segoe UI", 9),
                PlaceholderText = "e.g. Take after meals. Avoid alcohol. Rest for 3 days.",
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pnlButtons = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.White
            };

            int selPatientId = -1;
            int selAppointmentId = -1;

            var btnSave = new Button()
            {
                Text = "💾 Save Prescription",
                Location = new Point(0, 8),
                Size = new Size(180, 36),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            var btnClear = new Button()
            {
                Text = "🗑 Clear",
                Location = new Point(190, 8),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;

            pnlButtons.Controls.AddRange(new Control[] { btnSave, btnClear });

            btnSave.Click += (s, e) =>
            {
                if (selPatientId < 0)
                {
                    MessageBox.Show("Please select a patient from the queue first.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("PRESCRIPTION");
                sb.AppendLine($"Doctor: {SessionHelper.FullName}");
                sb.AppendLine($"Date:   {DateTime.Today:MMMM dd, yyyy}");
                sb.AppendLine($"Patient: {lblPatientName.Text.Replace("Patient: ", "")}");
                sb.AppendLine(new string('─', 55));
                sb.AppendLine($"{"#",-3} {"Medicine",-22} {"Dosage",-12} {"Frequency",-18} {"Duration"}");
                sb.AppendLine(new string('─', 55));

                int rowNum = 0;
                for (int i = 0; i < pnlMeds.Controls.Count; i += 5)
                {
                    if (i + 4 >= pnlMeds.Controls.Count) break;
                    var med = (pnlMeds.Controls[i + 1] as ComboBox)?.Text.Trim() ?? "";
                    var dose = (pnlMeds.Controls[i + 2] as TextBox)?.Text.Trim() ?? "";
                    var freq = (pnlMeds.Controls[i + 3] as TextBox)?.Text.Trim() ?? "";
                    var dur = (pnlMeds.Controls[i + 4] as TextBox)?.Text.Trim() ?? "";
                    if (string.IsNullOrWhiteSpace(med)) continue;
                    rowNum++;
                    sb.AppendLine($"{rowNum,-3} {med,-22} {dose,-12} {freq,-18} {dur}");
                }

                if (rowNum == 0)
                {
                    MessageBox.Show("Please enter at least one medicine.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(txtInstructions.Text))
                {
                    sb.AppendLine(new string('─', 55));
                    sb.AppendLine($"Instructions: {txtInstructions.Text.Trim()}");
                }

                string prescriptionText = sb.ToString();

                try
                {
                    using var conn = DBHelper.GetConnection();

                    string sqlRx = @"INSERT INTO prescriptions
                                     (patient_id, doctor_id, appointment_id, prescription, created_at)
                                     VALUES (@pid, @did, @aid, @rx, NOW())";
                    var cmdRx = new MySqlCommand(sqlRx, conn);
                    cmdRx.Parameters.AddWithValue("@pid", selPatientId);
                    cmdRx.Parameters.AddWithValue("@did", SessionHelper.UserId);
                    cmdRx.Parameters.AddWithValue("@aid", selAppointmentId > 0 ? (object)selAppointmentId : DBNull.Value);
                    cmdRx.Parameters.AddWithValue("@rx", prescriptionText);
                    cmdRx.ExecuteNonQuery();

                    string sqlAppt = @"UPDATE appointments
                                       SET notes = @notes
                                       WHERE patient_id = @pid
                                         AND status = 'Pending'
                                         AND appt_date >= CURDATE()
                                       ORDER BY appt_date ASC, appt_time ASC
                                       LIMIT 1";
                    var cmdAppt = new MySqlCommand(sqlAppt, conn);
                    cmdAppt.Parameters.AddWithValue("@notes", prescriptionText);
                    cmdAppt.Parameters.AddWithValue("@pid", selPatientId);
                    cmdAppt.ExecuteNonQuery();

                    MessageBox.Show("✅ Prescription saved successfully!", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnClear.Click += (s, e) =>
            {
                foreach (Control ctrl in pnlMeds.Controls)
                {
                    if (ctrl is ComboBox cmb) cmb.SelectedIndex = -1;
                    if (ctrl is TextBox tb) tb.Clear();
                }
                txtInstructions.Clear();
            };

            dgvQueue.SelectionChanged += (s, e) =>
            {
                if (dgvQueue.SelectedRows.Count == 0) return;
                var pidCell = dgvQueue.SelectedRows[0].Cells["patient_id"];
                if (pidCell?.Value == null || pidCell.Value == DBNull.Value) return;
                selPatientId = Convert.ToInt32(pidCell.Value);
                string name = dgvQueue.SelectedRows[0].Cells["Patient Name"]?.Value?.ToString() ?? "—";
                lblPatientName.Text = $"Patient: {name}";

                try
                {
                    using var conn = DBHelper.GetConnection();
                    string sql = @"SELECT appointment_id FROM appointments
                                   WHERE patient_id=@pid AND status='Pending'
                                   AND appt_date >= CURDATE()
                                   ORDER BY appt_date ASC LIMIT 1";
                    var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@pid", selPatientId);
                    var result = cmd.ExecuteScalar();
                    selAppointmentId = result != null ? Convert.ToInt32(result) : -1;
                }
                catch { selAppointmentId = -1; }
            };

            try
            {
                dgvQueue.DataBindingComplete += (s, e) =>
                {
                    if (dgvQueue.Columns["patient_id"] != null)
                        dgvQueue.Columns["patient_id"].Visible = false;
                };
                dgvQueue.DataSource = PatientDAL.GetQueueForDoctor();
            }
            catch { }

            pnlRight.Controls.Add(pnlButtons);
            pnlRight.Controls.Add(txtInstructions);
            pnlRight.Controls.Add(lblInstr);
            pnlRight.Controls.Add(btnAddRow);
            pnlRight.Controls.Add(pnlMeds);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Controls.Add(sep);
            pnlRight.Controls.Add(lblDoctor);
            pnlRight.Controls.Add(lblPatientName);
            pnlRight.Controls.Add(lblRxTitle);

            splitMain.Panel1.Controls.Add(pnlLeft);
            splitMain.Panel2.Controls.Add(pnlRight);

            splitMain.Resize += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.38); } catch { }
            };
            splitMain.VisibleChanged += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.38); } catch { }
            };

            pnlContent.Controls.Add(splitMain);
        }

        // ═══════════════════════════════════════════
        //  MY PRESCRIPTIONS
        // ═══════════════════════════════════════════
        private void ShowMyPrescriptions()
        {
            pnlContent.Controls.Clear();

            DataTable rxTable = new DataTable();

            var pnlFilter = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            var txtSearch = new TextBox()
            {
                PlaceholderText = "Search patient name...",
                Location = new Point(15, 13),
                Width = 220,
                Font = new Font("Segoe UI", 10)
            };

            string currentFilter = "Today";

            var btnToday = new Button()
            {
                Text = "Today",
                Location = new Point(250, 11),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnToday.FlatAppearance.BorderSize = 0;

            var btnWeek = new Button()
            {
                Text = "This Week",
                Location = new Point(338, 11),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnWeek.FlatAppearance.BorderSize = 0;

            var btnAll = new Button()
            {
                Text = "All",
                Location = new Point(436, 11),
                Size = new Size(60, 30),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAll.FlatAppearance.BorderSize = 0;

            var lblCount = new Label()
            {
                Text = "",
                Location = new Point(510, 15),
                Size = new Size(220, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            pnlFilter.Controls.AddRange(new Control[] { txtSearch, btnToday, btnWeek, btnAll, lblCount });

            var splitMain = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            var dgvRx = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                MultiSelect = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(26, 58, 92),
                    SelectionForeColor = Color.White
                }
            };

            var pnlLeftInner = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };
            pnlLeftInner.Controls.Add(dgvRx);

            var pnlRight = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var lblViewTitle = new Label()
            {
                Text = "← Select a prescription to view",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 58, 92),
                Dock = DockStyle.Top,
                Height = 35
            };

            var txtRxView = new RichTextBox()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Courier New", 10),
                BackColor = Color.FromArgb(250, 252, 255),
                BorderStyle = BorderStyle.None,
                ForeColor = Color.FromArgb(26, 58, 92),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            var pnlRxButtons = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.White
            };

            var btnPrint = new Button()
            {
                Text = "🖨 Print / Save as Text",
                Location = new Point(0, 8),
                Size = new Size(180, 36),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;

            var btnDelete = new Button()
            {
                Text = "🗑 Delete",
                Location = new Point(190, 8),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            pnlRxButtons.Controls.AddRange(new Control[] { btnPrint, btnDelete });

            pnlRight.Controls.Add(txtRxView);
            pnlRight.Controls.Add(lblViewTitle);
            pnlRight.Controls.Add(pnlRxButtons);

            splitMain.Panel1.Controls.Add(pnlLeftInner);
            splitMain.Panel2.Controls.Add(pnlRight);

            void LoadRx(string filter = "Today", string search = "")
            {
                try
                {
                    txtRxView.Text = "";
                    lblViewTitle.Text = "← Select a prescription to view";

                    using var conn = DBHelper.GetConnection();

                    string dateClause = filter switch
                    {
                        "Today" => "AND DATE(rx.created_at) = CURDATE()",
                        "ThisWeek" => "AND rx.created_at >= DATE_SUB(CURDATE(), INTERVAL 7 DAY)",
                        _ => ""
                    };

                    string sql = $@"SELECT
                               rx.prescription_id,
                               CONCAT(p.first_name,' ',p.last_name)       AS Patient,
                               DATE_FORMAT(rx.created_at,'%b %d, %Y')     AS Date,
                               TIME_FORMAT(rx.created_at,'%h:%i %p')      AS Time,
                               LEFT(rx.prescription, 60)                  AS Preview,
                               rx.prescription                            AS FullRx
                           FROM prescriptions rx
                           JOIN patients p ON rx.patient_id = p.patient_id
                           WHERE rx.doctor_id = @did
                             {dateClause}
                             AND CONCAT(p.first_name,' ',p.last_name) LIKE @s
                           ORDER BY rx.created_at DESC";

                    var adapter = new MySqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@did", SessionHelper.UserId);
                    adapter.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");

                    rxTable = new DataTable();
                    adapter.Fill(rxTable);

                    var displayTable = new DataTable();
                    displayTable.Columns.Add("Patient");
                    displayTable.Columns.Add("Date");
                    displayTable.Columns.Add("Time");
                    displayTable.Columns.Add("Preview");

                    foreach (DataRow row in rxTable.Rows)
                        displayTable.Rows.Add(row["Patient"], row["Date"], row["Time"], row["Preview"]);

                    dgvRx.DataSource = displayTable;
                    lblCount.Text = $"{rxTable.Rows.Count} prescription(s) found";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            dgvRx.SelectionChanged += (s, e) =>
            {
                if (dgvRx.SelectedRows.Count == 0) return;
                int idx = dgvRx.SelectedRows[0].Index;
                if (idx < 0 || idx >= rxTable.Rows.Count) return;

                string full = rxTable.Rows[idx]["FullRx"]?.ToString() ?? "";
                string patient = rxTable.Rows[idx]["Patient"]?.ToString() ?? "";
                string date = rxTable.Rows[idx]["Date"]?.ToString() ?? "";

                lblViewTitle.Text = $"📄 {patient} — {date}";
                txtRxView.Text = string.IsNullOrWhiteSpace(full)
                    ? "(No prescription text found)"
                    : full;
            };

            btnPrint.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtRxView.Text) || dgvRx.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a prescription first.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var sfd = new SaveFileDialog()
                {
                    Title = "Save Prescription",
                    Filter = "Text File (*.txt)|*.txt",
                    FileName = $"Prescription_{DateTime.Today:yyyyMMdd}.txt"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(sfd.FileName, txtRxView.Text);
                    MessageBox.Show($"✅ Saved to:\n{sfd.FileName}", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dgvRx.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a prescription first.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int idx = dgvRx.SelectedRows[0].Index;
                if (idx < 0 || idx >= rxTable.Rows.Count) return;

                int rxId = Convert.ToInt32(rxTable.Rows[idx]["prescription_id"]);
                string patient = rxTable.Rows[idx]["Patient"]?.ToString() ?? "";

                var confirm = MessageBox.Show(
                    $"Delete prescription for {patient}?\nThis cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = DBHelper.GetConnection();
                        var cmd = new MySqlCommand(
                            "DELETE FROM prescriptions WHERE prescription_id=@id", conn);
                        cmd.Parameters.AddWithValue("@id", rxId);
                        cmd.ExecuteNonQuery();
                        LoadRx(currentFilter, txtSearch.Text);
                        MessageBox.Show("Deleted successfully.", "Done",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            void SetFilter(string active)
            {
                currentFilter = active;
                btnToday.BackColor = active == "Today" ? Color.FromArgb(26, 58, 92) : Color.FromArgb(189, 195, 199);
                btnWeek.BackColor = active == "ThisWeek" ? Color.FromArgb(26, 58, 92) : Color.FromArgb(189, 195, 199);
                btnAll.BackColor = active == "All" ? Color.FromArgb(26, 58, 92) : Color.FromArgb(189, 195, 199);
                btnToday.Font = new Font("Segoe UI", 9, active == "Today" ? FontStyle.Bold : FontStyle.Regular);
                btnWeek.Font = new Font("Segoe UI", 9, active == "ThisWeek" ? FontStyle.Bold : FontStyle.Regular);
                btnAll.Font = new Font("Segoe UI", 9, active == "All" ? FontStyle.Bold : FontStyle.Regular);
                LoadRx(active, txtSearch.Text);
            }

            btnToday.Click += (s, e) => SetFilter("Today");
            btnWeek.Click += (s, e) => SetFilter("ThisWeek");
            btnAll.Click += (s, e) => SetFilter("All");
            txtSearch.TextChanged += (s, e) => LoadRx(currentFilter, txtSearch.Text);

            splitMain.Resize += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.45); } catch { }
            };
            splitMain.VisibleChanged += (s, e) =>
            {
                try { if (splitMain.Width > 400) splitMain.SplitterDistance = (int)(splitMain.Width * 0.45); } catch { }
            };

            pnlContent.Controls.Add(splitMain);
            pnlContent.Controls.Add(pnlFilter);

            LoadRx("Today");
        }

        // ═══════════════════════════════════════════
        //  ADD DIAGNOSIS
        // ═══════════════════════════════════════════
        private void ShowPatientQueueForDiagnosis()
        {
            pnlContent.Controls.Clear();

            var dgv = CreateStyledDGV();
            dgv.DataBindingComplete += (s, e) =>
            {
                if (dgv.Columns["patient_id"] != null)
                    dgv.Columns["patient_id"].Visible = false;
            };
            dgv.DataSource = PatientDAL.GetQueueForDoctor();

            var btnAddNotes = new Button()
            {
                Text = "📝 Add Diagnosis / Notes",
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAddNotes.FlatAppearance.BorderSize = 0;
            btnAddNotes.Click += (s, e) => AddDiagnosisNotes(dgv);

            var pnlTable = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            pnlTable.Controls.Add(dgv);

            pnlContent.Controls.Add(pnlTable);
            pnlContent.Controls.Add(btnAddNotes);
        }

        // ═══════════════════════════════════════════
        //  SHARED ACTIONS
        // ═══════════════════════════════════════════
        private void ConfirmPatientDone(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = Convert.ToInt32(dgv.SelectedRows[0].Cells["patient_id"].Value);
            string patientName = dgv.SelectedRows[0].Cells["Patient Name"].Value.ToString();

            var confirm = MessageBox.Show($"Confirm {patientName} is done?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DBHelper.GetConnection())
                    {
                        string sql = @"UPDATE appointments
                                       SET status = 'Done'
                                       WHERE patient_id = @pid
                                         AND status = 'Pending'
                                         AND appt_date >= CURDATE()
                                       ORDER BY appt_date ASC, appt_time ASC
                                       LIMIT 1";
                        var cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@pid", patientId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch { }

                NotificationHelper.AddNotification(
                    $"Patient {patientName} is done. Now available.", "PatientDone");
                MessageBox.Show("Patient marked as done! Admin/Receptionist notified.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowDashboard();
            }
        }

        private void ViewPatientDetails(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = Convert.ToInt32(dgv.SelectedRows[0].Cells["patient_id"].Value);
            var patient = PatientDAL.GetById(patientId);

            if (patient != null)
            {
                string details =
                    $"👤 PATIENT DETAILS\n" +
                    $"{"─".PadRight(40, '─')}\n" +
                    $"Name:      {patient.FirstName} {patient.LastName}\n" +
                    $"Birthdate: {(patient.Birthdate.HasValue ? patient.Birthdate.Value.ToString("MMM dd, yyyy") : "N/A")}\n" +
                    $"Gender:    {patient.Gender}\n" +
                    $"Contact:   {patient.ContactNo}\n" +
                    $"Email:     {patient.Email}\n" +
                    $"Address:   {patient.Address}";

                MessageBox.Show(details, "Patient Details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddDiagnosisNotes(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = Convert.ToInt32(dgv.SelectedRows[0].Cells["patient_id"].Value);
            string patientName = dgv.SelectedRows[0].Cells["Patient Name"].Value.ToString();

            Form notesForm = new Form()
            {
                Text = $"Diagnosis/Notes — {patientName}",
                Size = new Size(500, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            var lblDiag = new Label() { Text = "DIAGNOSIS", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 20), Size = new Size(440, 18) };
            var txtDiagnosis = new TextBox() { Location = new Point(20, 42), Size = new Size(440, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            var lblNotes = new Label() { Text = "NOTES / PRESCRIPTION", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(20, 85), Size = new Size(440, 18) };
            var txtNotes = new TextBox() { Location = new Point(20, 107), Size = new Size(440, 140), Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            var btnSave = new Button()
            {
                Text = "💾 Save Notes",
                Location = new Point(20, 265),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
                {
                    MessageBox.Show("Please enter a diagnosis!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"UPDATE appointments SET notes=@notes
                                     WHERE patient_id=@pid AND status='Pending'
                                     AND appt_date >= CURDATE()
                                     ORDER BY appt_date ASC LIMIT 1";
                    var cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@notes",
                        $"Diagnosis: {txtDiagnosis.Text}\n{txtNotes.Text}");
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Notes saved!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                notesForm.Close();
            };

            notesForm.Controls.AddRange(new Control[] { lblDiag, txtDiagnosis, lblNotes, txtNotes, btnSave });
            notesForm.ShowDialog();
        }

        // ═══════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════
        private DataTable LoadMedicineNames()
        {
            var dt = new DataTable();
            try
            {
                using var conn = DBHelper.GetConnection();
                string sql = "SELECT id, name, unit, description FROM medicines ORDER BY name";
                var adapter = new MySqlDataAdapter(sql, conn);
                adapter.Fill(dt);
            }
            catch { }
            return dt;
        }

        private void AddStatCard(Panel parent, ref int x, string title, string value, Color color)
        {
            var card = new Panel()
            {
                Location = new Point(x, 5),
                Size = new Size(185, 115),
                BackColor = Color.White
            };

            var accent = new Panel() { Dock = DockStyle.Top, Height = 5, BackColor = color };
            var lblValue = new Label() { Text = value, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = color, Location = new Point(15, 20), Size = new Size(155, 45), TextAlign = ContentAlignment.MiddleLeft };
            var lblTitle = new Label() { Text = title, Font = new Font("Segoe UI", 8), ForeColor = Color.FromArgb(127, 140, 141), Location = new Point(15, 68), Size = new Size(160, 30) };

            card.Controls.AddRange(new Control[] { accent, lblValue, lblTitle });
            parent.Controls.Add(card);
            x += 193;
        }
    }
}