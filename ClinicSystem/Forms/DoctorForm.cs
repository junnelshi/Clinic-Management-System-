using ClinicSystem.DAL;
using ClinicSystem.Models;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class DoctorForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete;

        public DoctorForm()
        {
            Text = "Doctor Management";
            Size = new System.Drawing.Size(900, 500);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "🩺  Doctor Records", Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold),
                                       Dock = DockStyle.Top, Height = 40, TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                                       Padding = new Padding(5, 0, 0, 0) };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtSearch = new TextBox { PlaceholderText = "Search doctor...", Location = new System.Drawing.Point(5, 10), Width = 220 };
            var btnSearch = new Button { Text = "🔍 Search", Location = new System.Drawing.Point(232, 9), Width = 80 };
            btnAdd    = new Button { Text = "➕ Add",    Location = new System.Drawing.Point(325, 9), Width = 70 };
            btnEdit   = new Button { Text = "✏️ Edit",   Location = new System.Drawing.Point(403, 9), Width = 70 };
            btnDelete = new Button { Text = "🗑️ Delete", Location = new System.Drawing.Point(481, 9), Width = 80 };

            btnSearch.Click += (s, e) => LoadData(txtSearch.Text);
            btnAdd.Click    += (s, e) => { using var f = new DoctorEditForm(null); if (f.ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click   += (s, e) => { if (dgv.CurrentRow?.DataBoundItem is Doctor d) { using var f = new DoctorEditForm(d); if (f.ShowDialog() == DialogResult.OK) LoadData(); } };
            btnDelete.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is Doctor d &&
                    MessageBox.Show($"Deactivate {d.FullName}?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { DoctorDAL.Delete(d.DoctorId); LoadData(); }
            };

            pnlTop.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.White, RowHeadersVisible = false
            };

            Controls.Add(dgv);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
        }

        private void LoadData(string search = "") => dgv.DataSource = DoctorDAL.GetAll(search);
    }

    public class DoctorEditForm : Form
    {
        private Doctor _doctor;
        private TextBox txtFirst, txtLast, txtSpec, txtContact, txtEmail, txtSchedule;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public DoctorEditForm(Doctor doctor)
        {
            _doctor         = doctor;
            Text            = doctor == null ? "Add Doctor" : "Edit Doctor";
            Size            = new System.Drawing.Size(420, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            BuildUI();
            if (doctor != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 150, w = 220, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(lx, yy + 3), Width = 125 });
                ctrl.Location = new System.Drawing.Point(tx, yy); ctrl.Width = w;
                Controls.Add(ctrl);
                yy += 35;
            }

            txtFirst    = new TextBox();
            txtLast     = new TextBox();
            txtSpec     = new TextBox();
            txtContact  = new TextBox();
            txtEmail    = new TextBox();
            txtSchedule = new TextBox();
            chkActive   = new CheckBox { Text = "Active", Checked = true };

            AddRow("First Name *",    txtFirst,    ref y);
            AddRow("Last Name *",     txtLast,     ref y);
            AddRow("Specialization",  txtSpec,     ref y);
            AddRow("Contact No",      txtContact,  ref y);
            AddRow("Email",           txtEmail,    ref y);
            AddRow("Schedule",        txtSchedule, ref y);

            chkActive.Location = new System.Drawing.Point(tx, y); y += 35;
            Controls.Add(chkActive);

            btnSave   = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new System.Drawing.Point(150, y), Width = 100,
                                     BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White };
            btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(260, y), Width = 80 };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void PopulateFields()
        {
            txtFirst.Text    = _doctor.FirstName;
            txtLast.Text     = _doctor.LastName;
            txtSpec.Text     = _doctor.Specialization;
            txtContact.Text  = _doctor.ContactNo;
            txtEmail.Text    = _doctor.Email;
            txtSchedule.Text = _doctor.Schedule;
            chkActive.Checked = _doctor.IsActive;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtLast.Text))
            {
                MessageBox.Show("First and Last name are required.", "Validation");
                DialogResult = DialogResult.None;
                return;
            }
            var d = _doctor ?? new Doctor();
            d.FirstName      = txtFirst.Text.Trim();
            d.LastName       = txtLast.Text.Trim();
            d.Specialization = txtSpec.Text.Trim();
            d.ContactNo      = txtContact.Text.Trim();
            d.Email          = txtEmail.Text.Trim();
            d.Schedule       = txtSchedule.Text.Trim();
            d.IsActive       = chkActive.Checked;

            if (_doctor == null) DoctorDAL.Add(d);
            else                 DoctorDAL.Update(d);
        }
    }
}
