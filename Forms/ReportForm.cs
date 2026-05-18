using ClinicSystem.DAL;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class ReportForm : Form
    {
        private readonly string _mode; // "daily" or "revenue"
        private DataGridView dgv;
        private DateTimePicker dtpFrom, dtpTo;
        private Label lblSummary;
        private Button btnGenerate, btnPrint;

        public ReportForm(string mode)
        {
            _mode = mode;
            Text  = mode == "daily" ? "📋 Daily Appointments Report" : "📊 Revenue Summary Report";
            Size  = new System.Drawing.Size(950, 560);
            BuildUI();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = _mode == "daily" ? "Daily Appointments Report" : "Revenue Summary Report",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Top, Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 80 };

            int y = 10;
            if (_mode == "daily")
            {
                pnlTop.Controls.Add(new Label { Text = "Date:", Location = new System.Drawing.Point(5, y + 3), Width = 40 });
                dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new System.Drawing.Point(50, y), Width = 140, Value = DateTime.Today };
                pnlTop.Controls.Add(dtpFrom);
            }
            else
            {
                pnlTop.Controls.Add(new Label { Text = "From:", Location = new System.Drawing.Point(5, y + 3), Width = 40 });
                dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new System.Drawing.Point(50, y), Width = 130, Value = DateTime.Today.AddDays(-30) };
                pnlTop.Controls.Add(dtpFrom);
                pnlTop.Controls.Add(new Label { Text = "To:", Location = new System.Drawing.Point(190, y + 3), Width = 25 });
                dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Location = new System.Drawing.Point(218, y), Width = 130, Value = DateTime.Today };
                pnlTop.Controls.Add(dtpTo);
            }

            btnGenerate = new Button { Text = "▶ Generate", Location = new System.Drawing.Point(5, y + 35), Width = 110,
                                       BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White };
            btnPrint    = new Button { Text = "🖨️ Print",   Location = new System.Drawing.Point(125, y + 35), Width = 90 };
            btnGenerate.Click += (s, e) => Generate();
            btnPrint.Click    += (s, e) => PrintReport();
            pnlTop.Controls.AddRange(new Control[] { btnGenerate, btnPrint });

            lblSummary = new Label { Dock = DockStyle.Bottom, Height = 30, Font = new Font("Segoe UI", 11, FontStyle.Bold),
                                     ForeColor = Color.DarkGreen, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5, 0, 0, 0) };

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false,
                BackgroundColor = Color.White, RowHeadersVisible = false
            };

            Controls.Add(dgv);
            Controls.Add(lblSummary);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
        }

        private void Generate()
        {
            if (_mode == "daily")
            {
                var data = BillingDAL.GetDailyAppointments(dtpFrom.Value.Date);
                dgv.DataSource = data;
                lblSummary.Text = $"Total appointments for {dtpFrom.Value:MMM dd, yyyy}: {data.Count}";
            }
            else
            {
                var data = BillingDAL.GetAll();
                dgv.DataSource = data;
                var (total, paid, unpaid) = BillingDAL.GetRevenueSummary(dtpFrom.Value.Date, dtpTo.Value.Date);
                lblSummary.Text = $"Total Revenue: ₱{total:N2}  |  Paid: {paid}  |  Unpaid: {unpaid}";
            }
        }

        // Simple text print
        private void PrintReport()
        {
            var pd = new PrintDocument();
            pd.PrintPage += (s, e) =>
            {
                float x = 50, y = 50;
                var titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                var rowFont   = new Font("Segoe UI", 9);
                e.Graphics.DrawString(Text, titleFont, Brushes.Black, x, y); y += 30;
                e.Graphics.DrawString($"Generated: {DateTime.Now}", rowFont, Brushes.Gray, x, y); y += 25;
                e.Graphics.DrawLine(Pens.Black, x, y, 750, y); y += 10;

                // Headers
                int colW = (700) / Math.Max(dgv.Columns.Count, 1);
                float cx = x;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    e.Graphics.DrawString(col.HeaderText, new Font("Segoe UI", 9, FontStyle.Bold), Brushes.Black, cx, y);
                    cx += colW;
                }
                y += 20;

                // Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    cx = x;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        e.Graphics.DrawString(cell.FormattedValue?.ToString(), rowFont, Brushes.Black, cx, y);
                        cx += colW;
                    }
                    y += 18;
                    if (y > e.PageBounds.Height - 80) break;
                }

                // Summary
                e.Graphics.DrawLine(Pens.Black, x, y + 5, 750, y + 5);
                e.Graphics.DrawString(lblSummary.Text, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.DarkGreen, x, y + 10);
            };

            var ppd = new PrintPreviewDialog { Document = pd };
            ppd.ShowDialog();
        }
    }
}
