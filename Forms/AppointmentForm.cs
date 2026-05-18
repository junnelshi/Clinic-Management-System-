using ClinicSystem.DAL;
using ClinicSystem.Models;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class AppointmentForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private ComboBox cboStatus;
        private Button btnAdd, btnEdit, btnDelete, btnMarkDone, btnMarkCancelled;

        public AppointmentForm()
        {
            Text = "Appointment Management";
            Size = new System.Drawing.Size(1000, 550);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "📅  Appointments", Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold),
                                       Dock = DockStyle.Top, Height = 40, TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                                       Padding = new Padding(5, 0, 0, 0) };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 80 };

            txtSearch = new TextBox { PlaceholderText = "Search patient...", Location = new System.Drawing.Point(5, 10), Width = 200 };
            cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new System.Drawing.Point(215, 10), Width = 120 };
            cboStatus.Items.AddRange(new[] { "All", "Pending", "Done", "Cancelled" });
            cboStatus.SelectedIndex = 0;

            var btnSearch = new Button { Text = "🔍 Search", Location = new System.Drawing.Point(345, 9), Width = 85 };
            btnAdd           = new Button { Text = "➕ Add",         Location = new System.Drawing.Point(5,   45), Width = 100 };
            btnEdit          = new Button { Text = "✏️ Edit",        Location = new System.Drawing.Point(113, 45), Width = 100 };
            btnDelete        = new Button { Text = "🗑️ Delete",      Location = new System.Drawing.Point(221, 45), Width = 100 };
            btnMarkDone      = new Button { Text = "✅ Mark Done",   Location = new System.Drawing.Point(329, 45), Width = 115, BackColor = System.Drawing.Color.MediumSeaGreen, ForeColor = System.Drawing.Color.White };
            btnMarkCancelled = new Button { Text = "❌ Mark Cancel", Location = new System.Drawing.Point(452, 45), Width = 120, BackColor = System.Drawing.Color.Tomato,        ForeColor = System.Drawing.Color.White };

            btnSearch.Click        += (s, e) => LoadData();
            btnAdd.Click           += BtnAdd_Click;
            btnEdit.Click          += BtnEdit_Click;
            btnDelete.Click        += BtnDelete_Click;
            btnMarkDone.Click      += (s, e) => ChangeStatus("Done");
            btnMarkCancelled.Click += (s, e) => ChangeStatus("Cancelled");

            pnlTop.Controls.AddRange(new Control[] { txtSearch, cboStatus, btnSearch, btnAdd, btnEdit, btnDelete, btnMarkDone, btnMarkCancelled });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.White, RowHeadersVisible = false
            };
            dgv.DataBindingComplete += ColorRows;

            Controls.Add(dgv);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
        }

        private void LoadData()
        {
            string status = cboStatus.SelectedItem?.ToString() == "All" ? "" : cboStatus.SelectedItem?.ToString() ?? "";
            dgv.DataSource = AppointmentDAL.GetAll(txtSearch.Text, status);
        }

        private void ColorRows(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.DataBoundItem is Appointment a)
                {
                    row.DefaultCellStyle.BackColor = a.Status switch
                    {
                        "Done"      => System.Drawing.Color.FromArgb(220, 255, 220),
                        "Cancelled" => System.Drawing.Color.FromArgb(255, 220, 220),
                        _           => System.Drawing.Color.White
                    };
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new AppointmentEditForm(null);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is Appointment a)
            {
                using var f = new AppointmentEditForm(a);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
            else MessageBox.Show("Select an appointment first.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is Appointment a &&
                MessageBox.Show("Delete this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { AppointmentDAL.Delete(a.AppointmentId); LoadData(); }
                catch { MessageBox.Show("Cannot delete – billing record exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void ChangeStatus(string status)
        {
            if (dgv.CurrentRow?.DataBoundItem is Appointment a)
            {
                AppointmentDAL.UpdateStatus(a.AppointmentId, status);
                LoadData();
            }
            else MessageBox.Show("Select an appointment first.");
        }
    }

    // ── Appointment Add / Edit Dialog ─────────────────────────
    public class AppointmentEditForm : Form
    {
        private Appointment _appt;
        private ComboBox cboPatient, cboDoctor, cboStatus;
        private DateTimePicker dtpDate, dtpTime;
        private TextBox txtReason, txtNotes;
        private Button btnSave, btnCancel;

        public AppointmentEditForm(Appointment appt)
        {
            _appt           = appt;
            Text            = appt == null ? "Add Appointment" : "Edit Appointment";
            Size            = new System.Drawing.Size(450, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            BuildUI();
            if (appt != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 150, w = 250, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(lx, yy + 3), Width = 125 });
                ctrl.Location = new System.Drawing.Point(tx, yy); ctrl.Width = w;
                Controls.Add(ctrl);
                yy += 35;
            }

            cboPatient = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboPatient.DataSource    = PatientDAL.GetAll();
            cboPatient.DisplayMember = "FullName";
            cboPatient.ValueMember   = "PatientId";

            cboDoctor = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboDoctor.DataSource    = DoctorDAL.GetActive();
            cboDoctor.DisplayMember = "FullName";
            cboDoctor.ValueMember   = "DoctorId";

            dtpDate   = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            dtpTime   = new DateTimePicker { Format = DateTimePickerFormat.Time,  ShowUpDown = true, Value = DateTime.Today.AddHours(9) };
            txtReason = new TextBox();
            txtNotes  = new TextBox { Multiline = true, Height = 55 };

            cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new[] { "Pending", "Done", "Cancelled" });
            cboStatus.SelectedIndex = 0;

            AddRow("Patient *",    cboPatient, ref y);
            AddRow("Doctor *",     cboDoctor,  ref y);
            AddRow("Date *",       dtpDate,    ref y);
            AddRow("Time *",       dtpTime,    ref y);
            AddRow("Reason",       txtReason,  ref y);
            AddRow("Status",       cboStatus,  ref y);

            Controls.Add(new Label { Text = "Notes", Location = new System.Drawing.Point(lx, y + 3), Width = 125 });
            txtNotes.Location = new System.Drawing.Point(tx, y); txtNotes.Width = w;
            Controls.Add(txtNotes);
            y += 65;

            btnSave   = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new System.Drawing.Point(150, y), Width = 100,
                                     BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White };
            btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(260, y), Width = 90 };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void PopulateFields()
        {
            cboPatient.SelectedValue = _appt.PatientId;
            cboDoctor.SelectedValue  = _appt.DoctorId;
            dtpDate.Value            = _appt.ApptDate;
            dtpTime.Value            = DateTime.Today.Add(_appt.ApptTime);
            txtReason.Text           = _appt.Reason;
            cboStatus.SelectedItem   = _appt.Status;
            txtNotes.Text            = _appt.Notes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cboPatient.SelectedItem == null || cboDoctor.SelectedItem == null)
            {
                MessageBox.Show("Patient and Doctor are required.", "Validation");
                DialogResult = DialogResult.None;
                return;
            }

            var a = _appt ?? new Appointment();
            a.PatientId = (int)cboPatient.SelectedValue;
            a.DoctorId  = (int)cboDoctor.SelectedValue;
            a.ApptDate  = dtpDate.Value.Date;
            a.ApptTime  = dtpTime.Value.TimeOfDay;
            a.Reason    = txtReason.Text.Trim();
            a.Status    = cboStatus.SelectedItem?.ToString() ?? "Pending";
            a.Notes     = txtNotes.Text.Trim();

            if (_appt == null) AppointmentDAL.Add(a);
            else               AppointmentDAL.Update(a);
        }
    }
}
