using ClinicSystem.DAL;
using ClinicSystem.Helpers;
using ClinicSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class BillingForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private Label lblTotalRevenue;
        private Label lblUnpaidCount;
        private Label lblPaidCount;

        public BillingForm()
        {
            Text = "Billing Records";
            Size = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadData();
            LoadSummary();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "💰 Billing Records",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            // Summary Panel
            var pnlSummary = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(44, 62, 80)
            };

            lblTotalRevenue = new Label
            {
                Text = "💵 Total Revenue: ₱0.00",
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(20, 18),
                Size = new Size(280, 25)
            };

            lblPaidCount = new Label
            {
                Text = "✅ Paid: 0",
                ForeColor = Color.FromArgb(46, 204, 113),
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(320, 18),
                Size = new Size(150, 25)
            };

            lblUnpaidCount = new Label
            {
                Text = "⏳ Unpaid: 0",
                ForeColor = Color.FromArgb(241, 196, 15),
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(480, 18),
                Size = new Size(150, 25)
            };

            pnlSummary.Controls.AddRange(new Control[] {
                lblTotalRevenue, lblPaidCount, lblUnpaidCount
            });

            // Top buttons panel
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtSearch = new TextBox
            {
                PlaceholderText = "Search patient...",
                Location = new Point(5, 10),
                Width = 220
            };

            var btnSearch = new Button
            {
                Text = "🔍 Search",
                Location = new Point(233, 9),
                Width = 85
            };
            var btnAdd = new Button
            {
                Text = "➕ Create Bill",
                Location = new Point(326, 9),
                Width = 110,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var btnEdit = new Button
            {
                Text = "✏️ Edit / Pay",
                Location = new Point(444, 9),
                Width = 110,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var btnReceipt = new Button
            {
                Text = "🖨️ Print Receipt",
                Location = new Point(562, 9),
                Width = 120,
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var btnFilter = new ComboBox
            {
                Location = new Point(692, 10),
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            btnFilter.Items.AddRange(new[] { "All", "Paid", "Unpaid" });
            btnFilter.SelectedIndex = 0;

            btnSearch.Click += (s, e) => LoadData(txtSearch.Text);
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnReceipt.Click += BtnReceipt_Click;
            btnFilter.SelectedIndexChanged += (s, e) =>
                LoadData(txtSearch.Text, btnFilter.SelectedItem.ToString());
            txtSearch.TextChanged += (s, e) =>
                LoadData(txtSearch.Text, btnFilter.SelectedItem?.ToString() ?? "All");

            pnlTop.Controls.AddRange(new Control[] {
                txtSearch, btnSearch, btnAdd, btnEdit, btnReceipt, btnFilter
            });

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            dgv.DataBindingComplete += ColorRows;

            Controls.Add(dgv);
            Controls.Add(pnlTop);
            Controls.Add(pnlSummary);
            Controls.Add(lblTitle);
        }

        private void LoadData(string search = "", string filter = "All")
        {
            using (var conn = DBHelper.GetConnection())
            {
                string filterClause = filter == "All" ? "" :
                    $"AND b.payment_status = '{filter}'";

                string query = $@"SELECT 
                                b.bill_id AS 'ID',
                                CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                                CONCAT(d.first_name,' ',d.last_name) AS 'Doctor',
                                a.appt_date AS 'Date',
                                b.consultation_fee AS 'Consult Fee',
                                b.other_charges AS 'Other',
                                b.discount AS 'Discount',
                                b.total_amount AS 'Total (₱)',
                                b.payment_status AS 'Status',
                                b.remarks AS 'Remarks'
                                FROM billing b
                                JOIN appointments a ON b.appointment_id = a.appointment_id
                                JOIN patients p ON a.patient_id = p.patient_id
                                JOIN doctors d ON a.doctor_id = d.doctor_id
                                WHERE CONCAT(p.first_name,' ',p.last_name) LIKE @s
                                {filterClause}
                                ORDER BY b.created_at DESC";

                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;
            }
            LoadSummary();
        }

        private void LoadSummary()
        {
            using (var conn = DBHelper.GetConnection())
            {
                var cmd = new MySqlCommand(
                    "SELECT COALESCE(SUM(total_amount),0) FROM billing WHERE payment_status='Paid'", conn);
                decimal revenue = Convert.ToDecimal(cmd.ExecuteScalar());
                lblTotalRevenue.Text = $"💵 Total Revenue: ₱{revenue:N2}";

                cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM billing WHERE payment_status='Paid'", conn);
                int paid = Convert.ToInt32(cmd.ExecuteScalar());
                lblPaidCount.Text = $"✅ Paid: {paid}";

                cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM billing WHERE payment_status='Unpaid'", conn);
                int unpaid = Convert.ToInt32(cmd.ExecuteScalar());
                lblUnpaidCount.Text = $"⏳ Unpaid: {unpaid}";
            }
        }

        private void ColorRows(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["Status"].Value?.ToString() == "Paid")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                else
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 200);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new BillingEditForm(null);
            if (f.ShowDialog() == DialogResult.OK) { LoadData(); LoadSummary(); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a billing record first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int billId = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);
            var bill = BillingDAL.GetById(billId);
            if (bill != null)
            {
                using var f = new BillingEditForm(bill);
                if (f.ShowDialog() == DialogResult.OK) { LoadData(); LoadSummary(); }
            }
        }

        private void BtnReceipt_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a billing record first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgv.SelectedRows[0];
            string patient = row.Cells["Patient"].Value?.ToString();
            string doctor = row.Cells["Doctor"].Value?.ToString();
            string date = row.Cells["Date"].Value?.ToString();
            string consult = row.Cells["Consult Fee"].Value?.ToString();
            string other = row.Cells["Other"].Value?.ToString();
            string discount = row.Cells["Discount"].Value?.ToString();
            string total = row.Cells["Total (₱)"].Value?.ToString();
            string status = row.Cells["Status"].Value?.ToString();
            string remarks = row.Cells["Remarks"].Value?.ToString();

            Form receipt = new Form()
            {
                Text = "🖨️ Receipt",
                Size = new Size(400, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            string receiptText =
                $"{'─'.ToString().PadRight(45, '─')}\n" +
                $"        SIMPLE CLINIC SYSTEM\n" +
                $"           Official Receipt\n" +
                $"{'─'.ToString().PadRight(45, '─')}\n\n" +
                $"Date:      {date}\n" +
                $"Patient:   {patient}\n" +
                $"Doctor:    Dr. {doctor}\n\n" +
                $"{'─'.ToString().PadRight(45, '─')}\n" +
                $"Consultation Fee:    ₱{Convert.ToDecimal(consult):N2}\n" +
                $"Other Charges:       ₱{Convert.ToDecimal(other):N2}\n" +
                $"Discount:           -₱{Convert.ToDecimal(discount):N2}\n" +
                $"{'─'.ToString().PadRight(45, '─')}\n" +
                $"TOTAL:               ₱{Convert.ToDecimal(total):N2}\n" +
                $"Status:              {status}\n" +
                $"{'─'.ToString().PadRight(45, '─')}\n" +
                $"Remarks: {remarks}\n\n" +
                $"    Thank you for choosing our clinic!\n" +
                $"{'─'.ToString().PadRight(45, '─')}";

            var txtReceipt = new TextBox()
            {
                Text = receiptText,
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                Font = new Font("Courier New", 9),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                ScrollBars = ScrollBars.Vertical
            };

            var btnPrint = new Button()
            {
                Text = "🖨️ Print",
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnPrint.Click += (s2, e2) =>
            {
                var pd = new System.Drawing.Printing.PrintDocument();
                pd.PrintPage += (ps, pe) =>
                {
                    pe.Graphics.DrawString(receiptText,
                        new Font("Courier New", 9),
                        System.Drawing.Brushes.Black,
                        pe.MarginBounds);
                };
                var preview = new System.Windows.Forms.PrintPreviewDialog()
                {
                    Document = pd,
                    WindowState = FormWindowState.Maximized
                };
                preview.ShowDialog();
            };

            receipt.Controls.Add(txtReceipt);
            receipt.Controls.Add(btnPrint);
            receipt.ShowDialog();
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
            _bill = bill;
            Text = bill == null ? "Create Bill" : "Edit Bill";
            Size = new Size(520, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            BuildUI();
            if (bill != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 170, w = 310, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label
                {
                    Text = label,
                    Location = new Point(lx, yy + 3),
                    Width = 145
                });
                ctrl.Location = new Point(tx, yy);
                ctrl.Width = w;
                Controls.Add(ctrl);
                yy += 35;
            }

            cboAppointment = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 500
            };

            if (_bill == null)
            {
                // ── FIX: Load Done appointments into a DataTable so we can
                //         set DisplayMember to a plain string column.
                //         Using a DataTable avoids the [Browsable(false)] issue
                //         that caused "ClinicSystem.Models.Appointment" to appear.
                var dt = LoadDoneAppointmentsTable();
                cboAppointment.DataSource = dt;
                cboAppointment.DisplayMember = "Display";       // e.g. "05/16/2026  09:00  |  Emil Bryan Yordan  |  gi almoranas"
                cboAppointment.ValueMember = "AppointmentId"; // int FK used when saving
            }
            else
            {
                // Edit mode — show existing appointment info, not editable
                cboAppointment.Items.Add(
                    $"{_bill.ApptDate:MM/dd/yyyy}  |  {_bill.PatientName}");
                cboAppointment.SelectedIndex = 0;
                cboAppointment.Enabled = false;
            }

            nudConsult = new NumericUpDown
            { DecimalPlaces = 2, Maximum = 100000, Increment = 50 };
            nudOther = new NumericUpDown
            { DecimalPlaces = 2, Maximum = 100000, Increment = 10 };
            nudDiscount = new NumericUpDown
            { DecimalPlaces = 2, Maximum = 100000, Increment = 10 };

            lblTotal = new Label
            {
                Text = "₱ 0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            txtRemarks = new TextBox();

            cboStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new[] { "Unpaid", "Paid" });
            cboStatus.SelectedIndex = 0;

            nudConsult.ValueChanged += (s, e) => UpdateTotal();
            nudOther.ValueChanged += (s, e) => UpdateTotal();
            nudDiscount.ValueChanged += (s, e) => UpdateTotal();

            AddRow("Appointment *", cboAppointment, ref y);
            AddRow("Consultation Fee", nudConsult, ref y);
            AddRow("Other Charges", nudOther, ref y);
            AddRow("Discount", nudDiscount, ref y);
            AddRow("Total Amount", lblTotal, ref y);
            AddRow("Payment Status", cboStatus, ref y);
            AddRow("Remarks", txtRemarks, ref y);

            btnSave = new Button
            {
                Text = "💾 Save",
                DialogResult = DialogResult.OK,
                Location = new Point(170, y),
                Width = 100,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White
            };
            btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(280, y),
                Width = 90
            };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        // ── Loads Done appointments into a DataTable with a human-readable
        //    "Display" column so the ComboBox shows proper text.
        private DataTable LoadDoneAppointmentsTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("AppointmentId", typeof(int));
            dt.Columns.Add("Display", typeof(string));

            try
            {
                using var conn = DBHelper.GetConnection();
                string sql = @"
                    SELECT
                        a.appointment_id,
                        DATE_FORMAT(a.appt_date, '%m/%d/%Y') AS appt_date,
                        TIME_FORMAT(a.appt_time, '%h:%i %p') AS appt_time,
                        CONCAT(p.first_name, ' ', p.last_name) AS patient_name,
                        a.reason
                    FROM appointments a
                    JOIN patients p ON a.patient_id = p.patient_id
                    WHERE a.status = 'Done'
                    ORDER BY a.appt_date DESC, a.appt_time DESC";

                using var cmd = new MySqlCommand(sql, conn);
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    int id = rdr.GetInt32("appointment_id");
                    string date = rdr.GetString("appt_date");
                    string time = rdr.GetString("appt_time");
                    string patient = rdr.GetString("patient_name");
                    string reason = rdr.IsDBNull(rdr.GetOrdinal("reason"))
                                     ? "" : rdr.GetString("reason");

                    // e.g. "05/16/2026  09:00 AM  |  Emil Bryan Yordan  |  gi almoranas"
                    string display = $"{date}  {time}  |  {patient}  |  {reason}";
                    dt.Rows.Add(id, display);
                }
            }
            catch { }

            return dt;
        }

        private void UpdateTotal()
        {
            decimal total = nudConsult.Value + nudOther.Value - nudDiscount.Value;
            lblTotal.Text = $"₱ {Math.Max(0, total):N2}";
        }

        private void PopulateFields()
        {
            nudConsult.Value = _bill.ConsultationFee;
            nudOther.Value = _bill.OtherCharges;
            nudDiscount.Value = _bill.Discount;
            cboStatus.SelectedItem = _bill.PaymentStatus;
            txtRemarks.Text = _bill.Remarks;
            UpdateTotal();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            decimal total = Math.Max(0,
                nudConsult.Value + nudOther.Value - nudDiscount.Value);

            var b = _bill ?? new Billing();

            if (_bill == null)
            {
                if (cboAppointment.SelectedValue == null)
                {
                    MessageBox.Show("Select an appointment.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }
                b.AppointmentId = Convert.ToInt32(cboAppointment.SelectedValue);
            }

            b.ConsultationFee = nudConsult.Value;
            b.OtherCharges = nudOther.Value;
            b.Discount = nudDiscount.Value;
            b.TotalAmount = total;
            b.PaymentStatus = cboStatus.SelectedItem?.ToString() ?? "Unpaid";
            b.Remarks = txtRemarks.Text.Trim();

            if (_bill == null) BillingDAL.Add(b);
            else BillingDAL.Update(b);
        }
    }
}