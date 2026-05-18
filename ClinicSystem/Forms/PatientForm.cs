using ClinicSystem.DAL;
using ClinicSystem.Models;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class PatientForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private Label lblTitle;

        public PatientForm()
        {
            Text = "Patient Records";
            Size = new System.Drawing.Size(900, 550);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            lblTitle = new Label
            {
                Text = "👤  Patient Records",
                Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtSearch = new TextBox { PlaceholderText = "Search patient name...", Location = new System.Drawing.Point(5, 10), Width = 250 };
            btnRefresh = new Button { Text = "🔍 Search", Location = new System.Drawing.Point(262, 9), Width = 85 };
            btnAdd = new Button { Text = "➕ Add", Location = new System.Drawing.Point(365, 9), Width = 70 };
            btnEdit = new Button { Text = "✏️ Edit", Location = new System.Drawing.Point(443, 9), Width = 70 };
            btnDelete = new Button { Text = "🗑️ Delete", Location = new System.Drawing.Point(521, 9), Width = 80 };

            btnRefresh.Click += (s, e) => LoadData(txtSearch.Text);
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadData(txtSearch.Text); };

            pnlTop.Controls.AddRange(new Control[] { txtSearch, btnRefresh, btnAdd, btnEdit, btnDelete });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.White,
                RowHeadersVisible = false
            };

            Controls.Add(dgv);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
        }

        private void LoadData(string search = "")
        {
            dgv.DataSource = PatientDAL.GetAll(search);

            // ── Fix column header names ──
            if (dgv.Columns.Contains("PatientId")) dgv.Columns["PatientId"].HeaderText = "ID";
            if (dgv.Columns.Contains("FirstName")) dgv.Columns["FirstName"].HeaderText = "First Name";
            if (dgv.Columns.Contains("LastName")) dgv.Columns["LastName"].HeaderText = "Last Name";
            if (dgv.Columns.Contains("Birthdate")) dgv.Columns["Birthdate"].HeaderText = "Birth Date";
            if (dgv.Columns.Contains("Gender")) dgv.Columns["Gender"].HeaderText = "Gender";
            if (dgv.Columns.Contains("Address")) dgv.Columns["Address"].HeaderText = "Address";
            if (dgv.Columns.Contains("ContactNo")) dgv.Columns["ContactNo"].HeaderText = "Contact No";
            if (dgv.Columns.Contains("Email")) dgv.Columns["Email"].HeaderText = "Email";
            if (dgv.Columns.Contains("FullName")) dgv.Columns["FullName"].HeaderText = "Full Name";

            // ── Fix Birthdate display format ──
            if (dgv.Columns.Contains("Birthdate") || dgv.Columns.Contains("Birth Date"))
            {
                string bdCol = dgv.Columns.Contains("Birthdate") ? "Birthdate" : "Birth Date";
                dgv.Columns[bdCol].DefaultCellStyle.Format = "MM/dd/yyyy";
            }

            // ── Reorder columns: ID first, Full Name last ──
            if (dgv.Columns.Contains("PatientId")) dgv.Columns["PatientId"].DisplayIndex = 0;
            if (dgv.Columns.Contains("FirstName")) dgv.Columns["FirstName"].DisplayIndex = 1;
            if (dgv.Columns.Contains("LastName")) dgv.Columns["LastName"].DisplayIndex = 2;
            if (dgv.Columns.Contains("Birthdate")) dgv.Columns["Birthdate"].DisplayIndex = 3;
            if (dgv.Columns.Contains("Gender")) dgv.Columns["Gender"].DisplayIndex = 4;
            if (dgv.Columns.Contains("Address")) dgv.Columns["Address"].DisplayIndex = 5;
            if (dgv.Columns.Contains("ContactNo")) dgv.Columns["ContactNo"].DisplayIndex = 6;
            if (dgv.Columns.Contains("Email")) dgv.Columns["Email"].DisplayIndex = 7;
            if (dgv.Columns.Contains("FullName")) dgv.Columns["FullName"].DisplayIndex = 8;

            // ── Hide PatientId column (optional — remove these 2 lines to show it) ──
            // if (dgv.Columns.Contains("PatientId"))  dgv.Columns["PatientId"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new PatientEditForm(null);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is Patient p)
            {
                using var f = new PatientEditForm(p);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
            else MessageBox.Show("Please select a patient.", "Info");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is Patient p)
            {
                if (MessageBox.Show($"Delete {p.FullName}?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try { PatientDAL.Delete(p.PatientId); LoadData(); }
                    catch
                    {
                        MessageBox.Show("Cannot delete – patient has existing records.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else MessageBox.Show("Please select a patient.", "Info");
        }
    }

    // ── Patient Add / Edit Dialog ──────────────────────────────
    public class PatientEditForm : Form
    {
        private Patient _patient;
        private TextBox txtFirst, txtLast, txtContact, txtEmail, txtAddress;
        private DateTimePicker dtpBirthdate;
        private ComboBox cboGender;
        private Button btnSave, btnCancel;

        public PatientEditForm(Patient patient)
        {
            _patient = patient;
            Text = patient == null ? "Add Patient" : "Edit Patient";
            Size = new System.Drawing.Size(420, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            BuildUI();
            if (patient != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 140, w = 230, row = 30, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(lx, yy + 3), Width = 115 });
                ctrl.Location = new System.Drawing.Point(tx, yy);
                ctrl.Width = w;
                Controls.Add(ctrl);
                yy += row + 5;
            }

            txtFirst = new TextBox();
            txtLast = new TextBox();
            dtpBirthdate = new DateTimePicker { Format = DateTimePickerFormat.Short };
            cboGender = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboGender.Items.AddRange(new[] { "Male", "Female", "Other" });
            txtContact = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();

            AddRow("First Name *", txtFirst, ref y);
            AddRow("Last Name *", txtLast, ref y);
            AddRow("Birth Date", dtpBirthdate, ref y);
            AddRow("Gender", cboGender, ref y);
            AddRow("Contact No", txtContact, ref y);
            AddRow("Email", txtEmail, ref y);
            AddRow("Address", txtAddress, ref y);

            btnSave = new Button
            {
                Text = "Save",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(140, y),
                Width = 100,
                BackColor = System.Drawing.Color.SteelBlue,
                ForeColor = System.Drawing.Color.White
            };
            btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new System.Drawing.Point(250, y),
                Width = 100
            };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void PopulateFields()
        {
            txtFirst.Text = _patient.FirstName;
            txtLast.Text = _patient.LastName;
            if (_patient.Birthdate.HasValue) dtpBirthdate.Value = _patient.Birthdate.Value;
            cboGender.SelectedItem = _patient.Gender;
            txtContact.Text = _patient.ContactNo;
            txtEmail.Text = _patient.Email;
            txtAddress.Text = _patient.Address;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtLast.Text))
            {
                MessageBox.Show("First and Last name are required.", "Validation");
                DialogResult = DialogResult.None;
                return;
            }

            var p = _patient ?? new Patient();
            p.FirstName = txtFirst.Text.Trim();
            p.LastName = txtLast.Text.Trim();
            p.Birthdate = dtpBirthdate.Value.Date;
            p.Gender = cboGender.SelectedItem?.ToString() ?? "";
            p.ContactNo = txtContact.Text.Trim();
            p.Email = txtEmail.Text.Trim();
            p.Address = txtAddress.Text.Trim();

            if (_patient == null) PatientDAL.Add(p);
            else PatientDAL.Update(p);
        }
    }
}