using ClinicSystem.DAL;
using ClinicSystem.Models;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class BillingForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;

        public BillingForm()
        {
            Text = "Billing Records";
            Size = new System.Drawing.Size(1000, 550);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "💰  Billing Records", Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold),
                                       Dock = DockStyle.Top, Height = 40, TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                                       Padding = new Padding(5, 0, 0, 0) };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtSearch = new TextBox { PlaceholderText = "Search patient...", Location = new System.Drawing.Point(5, 10), Width = 220 };
            var btnSearch = new Button { Text = "🔍 Search",     Location = new System.Drawing.Point(233, 9), Width = 85 };
            var btnAdd    = new Button { Text = "➕ Create Bill", Location = new System.Drawing.Point(326, 9), Width = 110 };
            var btnEdit   = new Button { Text = "✏️ Edit / Pay",  Location = new System.Drawing.Point(444, 9), Width = 110 };

            btnSearch.Click += (s, e) => LoadData(txtSearch.Text);
            btnAdd.Click    += BtnAdd_Click;
            btnEdit.Click   += BtnEdit_Click;

            pnlTop.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit });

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

        private void LoadData(string search = "") => dgv.DataSource = BillingDAL.GetAll(search);

        private void ColorRows(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.DataBoundItem is Billing b)
                    row.DefaultCellStyle.BackColor = b.PaymentStatus == "Paid"
                        ? System.Drawing.Color.FromArgb(220, 255, 220)
                        : System.Drawing.Color.FromArgb(255, 245, 200);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new BillingEditForm(null);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is Billing b)
            {
                using var f = new BillingEditForm(b);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
            else MessageBox.Show("Select a billing record first.");
        }
    }

    // ── Billing Add / Edit Dialog ──────────────────────────────
    public class BillingEditForm : Form
    {
        private Billing _bill;
        private ComboBox cboAppointment, cboStatus;
        private NumericUpDown nudConsult, nudOther, nudDiscount;
        private Label lblTotal;
        private TextBox txtRemarks;
        private Button btnSave, btnCancel;

        public BillingEditForm(Billing bill)
        {
            _bill           = bill;
            Text            = bill == null ? "Create Bill" : "Edit Bill";
            Size            = new System.Drawing.Size(440, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            BuildUI();
            if (bill != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 170, w = 220, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(lx, yy + 3), Width = 145 });
                ctrl.Location = new System.Drawing.Point(tx, yy); ctrl.Width = w;
                Controls.Add(ctrl);
                yy += 35;
            }

            // Load Done appointments without billing
            cboAppointment = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            if (_bill == null)
            {
                var appts = AppointmentDAL.GetAll("", "Done");
                cboAppointment.DataSource    = appts;
                cboAppointment.DisplayMember = "PatientName";
                cboAppointment.ValueMember   = "AppointmentId";
            }
            else
            {
                cboAppointment.Items.Add(_bill.PatientName + " – " + _bill.ApptDate.ToShortDateString());
                cboAppointment.SelectedIndex = 0;
                cboAppointment.Enabled = false;
            }

            nudConsult  = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Increment = 50 };
            nudOther    = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Increment = 10 };
            nudDiscount = new NumericUpDown { DecimalPlaces = 2, Maximum = 100000, Increment = 10 };
            lblTotal    = new Label { Text = "₱ 0.00", Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.DarkGreen };
            txtRemarks  = new TextBox();
            cboStatus   = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new[] { "Unpaid", "Paid" });
            cboStatus.SelectedIndex = 0;

            nudConsult.ValueChanged  += (s, e) => UpdateTotal();
            nudOther.ValueChanged    += (s, e) => UpdateTotal();
            nudDiscount.ValueChanged += (s, e) => UpdateTotal();

            AddRow("Appointment *",       cboAppointment, ref y);
            AddRow("Consultation Fee",    nudConsult,     ref y);
            AddRow("Other Charges",       nudOther,       ref y);
            AddRow("Discount",            nudDiscount,    ref y);
            AddRow("Total Amount",        lblTotal,       ref y);
            AddRow("Payment Status",      cboStatus,      ref y);
            AddRow("Remarks",             txtRemarks,     ref y);

            btnSave   = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new System.Drawing.Point(170, y), Width = 100,
                                     BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White };
            btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(280, y), Width = 90 };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void UpdateTotal()
        {
            decimal total = nudConsult.Value + nudOther.Value - nudDiscount.Value;
            lblTotal.Text = $"₱ {Math.Max(0, total):N2}";
        }

        private void PopulateFields()
        {
            nudConsult.Value  = _bill.ConsultationFee;
            nudOther.Value    = _bill.OtherCharges;
            nudDiscount.Value = _bill.Discount;
            cboStatus.SelectedItem = _bill.PaymentStatus;
            txtRemarks.Text   = _bill.Remarks;
            UpdateTotal();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            decimal total = Math.Max(0, nudConsult.Value + nudOther.Value - nudDiscount.Value);
            var b = _bill ?? new Billing();

            if (_bill == null)
            {
                if (cboAppointment.SelectedItem == null) { MessageBox.Show("Select an appointment.", "Validation"); DialogResult = DialogResult.None; return; }
                b.AppointmentId = (int)cboAppointment.SelectedValue;
            }

            b.ConsultationFee = nudConsult.Value;
            b.OtherCharges    = nudOther.Value;
            b.Discount        = nudDiscount.Value;
            b.TotalAmount     = total;
            b.PaymentStatus   = cboStatus.SelectedItem?.ToString() ?? "Unpaid";
            b.Remarks         = txtRemarks.Text.Trim();

            if (_bill == null) BillingDAL.Add(b);
            else               BillingDAL.Update(b);
        }
    }
}
