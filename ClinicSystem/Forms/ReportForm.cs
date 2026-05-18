using ClinicSystem.DAL;
using ClinicSystem.Helpers;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace ClinicSystem.Forms
{
    public class ReportForm : Form
    {
        private string _reportType;
        private DataGridView dgv;
        private Label lblTitle;
        private Label lblSummary;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Panel pnlSummaryCards;

        public ReportForm(string reportType)
        {
            _reportType = reportType;
            Text = reportType == "daily" ? "Daily Appointments Report"
                                         : "Revenue Summary Report";
            Size = new System.Drawing.Size(1200, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadReport();
        }

        private void BuildUI()
        {
            lblTitle = new Label()
            {
                Text = _reportType == "daily"
                    ? "Daily Appointments Report"
                    : "Revenue Summary Report",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                ForeColor = System.Drawing.Color.FromArgb(44, 62, 80)
            };

            pnlSummaryCards = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = System.Drawing.Color.FromArgb(44, 62, 80)
            };

            lblSummary = new Label()
            {
                Text = "",
                ForeColor = System.Drawing.Color.White,
                Font = new Font("Arial", 10),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSummaryCards.Controls.Add(lblSummary);

            var pnlFilter = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = System.Drawing.Color.WhiteSmoke,
                Padding = new Padding(10, 10, 0, 0)
            };

            var lblFrom = new Label()
            {
                Text = "From:",
                Location = new System.Drawing.Point(10, 15),
                Size = new System.Drawing.Size(45, 22),
                Font = new Font("Arial", 9)
            };

            dtpFrom = new DateTimePicker()
            {
                Location = new System.Drawing.Point(55, 12),
                Size = new System.Drawing.Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            };

            var lblTo = new Label()
            {
                Text = "To:",
                Location = new System.Drawing.Point(215, 15),
                Size = new System.Drawing.Size(30, 22),
                Font = new Font("Arial", 9)
            };

            dtpTo = new DateTimePicker()
            {
                Location = new System.Drawing.Point(245, 12),
                Size = new System.Drawing.Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                    DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month))
            };

            var btnGenerate = new Button()
            {
                Text = "Generate",
                Location = new System.Drawing.Point(405, 10),
                Size = new System.Drawing.Size(100, 30),
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnGenerate.Click += (s, e) => LoadReport();

            var btnToday = new Button()
            {
                Text = "Today",
                Location = new System.Drawing.Point(515, 10),
                Size = new System.Drawing.Size(70, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnToday.Click += (s, e) =>
            {
                dtpFrom.Value = DateTime.Today;
                dtpTo.Value = DateTime.Today;
                LoadReport();
            };

            var btnThisMonth = new Button()
            {
                Text = "This Month",
                Location = new System.Drawing.Point(595, 10),
                Size = new System.Drawing.Size(90, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnThisMonth.Click += (s, e) =>
            {
                dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpTo.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month,
                    DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
                LoadReport();
            };

            var btnAllTime = new Button()
            {
                Text = "All Time",
                Location = new System.Drawing.Point(695, 10),
                Size = new System.Drawing.Size(80, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnAllTime.Click += (s, e) =>
            {
                dtpFrom.Value = new DateTime(2000, 1, 1);
                dtpTo.Value = new DateTime(2099, 12, 31);
                LoadReport();
            };

            // ── Export CSV ──
            var btnExportCsv = new Button()
            {
                Text = "Export CSV",
                Location = new System.Drawing.Point(785, 10),
                Size = new System.Drawing.Size(105, 30),
                BackColor = System.Drawing.Color.FromArgb(52, 73, 94),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnExportCsv.Click += BtnExportCsv_Click;

            // ── Export Excel ──
            var btnExportExcel = new Button()
            {
                Text = "Export Excel",
                Location = new System.Drawing.Point(900, 10),
                Size = new System.Drawing.Size(110, 30),
                BackColor = System.Drawing.Color.FromArgb(39, 174, 96),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnExportExcel.Click += BtnExportExcel_Click;

            // ── Export PDF ──
            var btnExportPdf = new Button()
            {
                Text = "Export PDF",
                Location = new System.Drawing.Point(1020, 10),
                Size = new System.Drawing.Size(105, 30),
                BackColor = System.Drawing.Color.FromArgb(192, 57, 43),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnExportPdf.Click += BtnExportPdf_Click;

            pnlFilter.Controls.AddRange(new Control[] {
                lblFrom, dtpFrom, lblTo, dtpTo,
                btnGenerate, btnToday, btnThisMonth, btnAllTime,
                btnExportCsv, btnExportExcel, btnExportPdf
            });

            dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = System.Drawing.Color.White,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle()
                {
                    BackColor = System.Drawing.Color.FromArgb(245, 248, 250)
                }
            };

            Controls.Add(dgv);
            Controls.Add(pnlFilter);
            Controls.Add(pnlSummaryCards);
            Controls.Add(lblTitle);
        }

        // ══════════════════════════════════════════
        //  LOAD REPORTS
        // ══════════════════════════════════════════

        private void LoadReport()
        {
            if (_reportType == "daily")
                LoadDailyReport();
            else
                LoadRevenueReport();
        }

        private void LoadDailyReport()
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = @"SELECT 
                                a.appointment_id AS 'ID',
                                a.appt_date AS 'Date',
                                a.appt_time AS 'Time',
                                CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                                CONCAT(d.first_name,' ',d.last_name) AS 'Doctor',
                                d.specialization AS 'Specialization',
                                a.reason AS 'Reason',
                                a.status AS 'Status'
                                FROM appointments a
                                JOIN patients p ON a.patient_id = p.patient_id
                                JOIN doctors d ON a.doctor_id = d.doctor_id
                                WHERE a.appt_date BETWEEN @f AND @t
                                ORDER BY a.appt_date, a.appt_time";

                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@f",
                    dtpFrom.Value.ToString("yyyy-MM-dd"));
                adapter.SelectCommand.Parameters.AddWithValue("@t",
                    dtpTo.Value.ToString("yyyy-MM-dd"));
                var dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;

                int total = dt.Rows.Count;
                int done = 0, pending = 0, cancelled = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Status"].ToString();
                    if (status == "Done") done++;
                    else if (status == "Pending") pending++;
                    else if (status == "Cancelled") cancelled++;
                }

                lblSummary.Text =
                    $"Total: {total}     " +
                    $"Done: {done}     " +
                    $"Pending: {pending}     " +
                    $"Cancelled: {cancelled}     " +
                    $"Period: {dtpFrom.Value:MMM dd} - {dtpTo.Value:MMM dd, yyyy}";

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    if (status == "Done")
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
                    else if (status == "Cancelled")
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 220, 220);
                }
            }
        }

        private void LoadRevenueReport()
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = @"SELECT 
                                b.bill_id AS 'ID',
                                a.appt_date AS 'Date',
                                CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                                CONCAT(d.first_name,' ',d.last_name) AS 'Doctor',
                                b.consultation_fee AS 'Consult (P)',
                                b.other_charges AS 'Other (P)',
                                b.discount AS 'Discount (P)',
                                b.total_amount AS 'Total (P)',
                                b.payment_status AS 'Status',
                                b.payment_date AS 'Paid On'
                                FROM billing b
                                JOIN appointments a ON b.appointment_id = a.appointment_id
                                JOIN patients p ON a.patient_id = p.patient_id
                                JOIN doctors d ON a.doctor_id = d.doctor_id
                                WHERE a.appt_date BETWEEN @f AND @t
                                ORDER BY a.appt_date DESC";

                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@f",
                    dtpFrom.Value.ToString("yyyy-MM-dd"));
                adapter.SelectCommand.Parameters.AddWithValue("@t",
                    dtpTo.Value.ToString("yyyy-MM-dd"));
                var dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;

                var (revenue, paid, unpaid) = BillingDAL.GetRevenueSummary(
                    dtpFrom.Value, dtpTo.Value);

                lblSummary.Text =
                    $"Total Revenue: P{revenue:N2}     " +
                    $"Paid: {paid}     " +
                    $"Unpaid: {unpaid}     " +
                    $"Period: {dtpFrom.Value:MMM dd} - {dtpTo.Value:MMM dd, yyyy}";

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString();
                    if (status == "Paid")
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
                    else
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 245, 200);
                }
            }
        }

        // ══════════════════════════════════════════
        //  EXPORT — CSV
        // ══════════════════════════════════════════

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"report_{_reportType}_{DateTime.Today:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var sw = new StreamWriter(sfd.FileName))
                {
                    // Headers
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sw.Write(dgv.Columns[i].HeaderText);
                        if (i < dgv.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();

                    // Rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            var val = row.Cells[i].Value;
                            string text = "";

                            if (val is DateTime dt)
                                text = dt.ToString("MM/dd/yyyy");
                            else if (val is TimeSpan ts)
                                text = ts.ToString(@"hh\:mm\:ss");
                            else
                                text = val?.ToString() ?? "";

                            sw.Write($"\"{text}\"");
                            if (i < dgv.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show("CSV exported successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════
        //  EXPORT — EXCEL (.xlsx) via ClosedXML
        //  NuGet: Install-Package ClosedXML
        // ══════════════════════════════════════════

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"report_{_reportType}_{DateTime.Today:yyyyMMdd}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Report");

                    // ── Header row ──
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        var cell = ws.Cell(1, i + 1);
                        cell.Value = dgv.Columns[i].HeaderText;
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 11;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(44, 62, 80);
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
                        cell.Style.Border.BottomBorderColor = XLColor.FromArgb(52, 152, 219);
                    }

                    // ── Data rows ──
                    for (int r = 0; r < dgv.Rows.Count; r++)
                    {
                        for (int c = 0; c < dgv.Columns.Count; c++)
                        {
                            var raw = dgv.Rows[r].Cells[c].Value;
                            var cell = ws.Cell(r + 2, c + 1);

                            if (raw is DateTime dt)
                            {
                                cell.Value = dt;
                                cell.Style.DateFormat.Format = "MM/dd/yyyy";
                            }
                            else if (raw is TimeSpan ts)
                            {
                                cell.Value = ts.ToString(@"hh\:mm\:ss");
                            }
                            else
                            {
                                cell.Value = raw?.ToString() ?? "";
                            }

                            // Zebra striping
                            if (r % 2 == 1)
                                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(245, 248, 250);

                            // Cell border
                            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(220, 220, 220);
                        }

                        // Status color coding
                        string status = dgv.Rows[r].Cells["Status"].Value?.ToString();
                        if (status == "Done" || status == "Paid")
                        {
                            var sc = ws.Cell(r + 2, dgv.Columns["Status"].Index + 1);
                            sc.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 255, 220);
                            sc.Style.Font.FontColor = XLColor.FromArgb(39, 174, 96);
                            sc.Style.Font.Bold = true;
                        }
                        else if (status == "Cancelled")
                        {
                            var sc = ws.Cell(r + 2, dgv.Columns["Status"].Index + 1);
                            sc.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 220, 220);
                            sc.Style.Font.FontColor = XLColor.FromArgb(192, 57, 43);
                            sc.Style.Font.Bold = true;
                        }
                        else if (status == "Pending" || status == "Unpaid")
                        {
                            var sc = ws.Cell(r + 2, dgv.Columns["Status"].Index + 1);
                            sc.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 245, 200);
                            sc.Style.Font.FontColor = XLColor.FromArgb(211, 84, 0);
                            sc.Style.Font.Bold = true;
                        }
                    }

                    // ── Summary row at bottom ──
                    int summaryRow = dgv.Rows.Count + 3;
                    var summaryCell = ws.Cell(summaryRow, 1);
                    summaryCell.Value = lblSummary.Text;
                    summaryCell.Style.Font.Italic = true;
                    summaryCell.Style.Font.FontColor = XLColor.FromArgb(44, 62, 80);
                    ws.Range(summaryRow, 1, summaryRow, dgv.Columns.Count).Merge();

                    // ── FIX: Auto-fit all columns (eliminates ###### issue) ──
                    ws.Columns().AdjustToContents();

                    // ── Freeze header row ──
                    ws.SheetView.FreezeRows(1);

                    workbook.SaveAs(sfd.FileName);
                }

                var result = MessageBox.Show(
                    "Excel exported successfully! Do you want to open it now?",
                    "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════
        //  EXPORT — PDF via iTextSharp
        //  NuGet: Install-Package iTextSharp
        // ══════════════════════════════════════════

        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog()
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = $"report_{_reportType}_{DateTime.Today:yyyyMMdd}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // A4 Landscape for wide tables
                var pageSize = new iTextSharp.text.Rectangle(
                    PageSize.A4.Height, PageSize.A4.Width);

                var doc = new Document(pageSize, 20f, 20f, 35f, 25f);
                var writer = PdfWriter.GetInstance(
                    doc, new FileStream(sfd.FileName, FileMode.Create));

                // Running header + page numbers on every page
                var reportTitle = _reportType == "daily"
                    ? "Daily Appointments Report"
                    : "Revenue Summary Report";

                writer.PageEvent = new PdfPageEvent(
                    reportTitle,
                    $"Period: {dtpFrom.Value:MMM dd, yyyy} - {dtpTo.Value:MMM dd, yyyy}");

                doc.Open();

                // ── Fonts ──
                var fontTitle = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 16f,
                    iTextSharp.text.Font.BOLD,
                    new BaseColor(44, 62, 80));

                var fontSubtitle = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 9f,
                    iTextSharp.text.Font.NORMAL,
                    new BaseColor(100, 100, 100));

                var fontHeader = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 9f,
                    iTextSharp.text.Font.BOLD,
                    BaseColor.WHITE);

                var fontCell = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 8f,
                    iTextSharp.text.Font.NORMAL,
                    BaseColor.BLACK);

                var fontCellBold = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 8f,
                    iTextSharp.text.Font.BOLD,
                    BaseColor.BLACK);

                var fontFooter = new iTextSharp.text.Font(
                    iTextSharp.text.Font.FontFamily.HELVETICA, 8f,
                    iTextSharp.text.Font.ITALIC,
                    new BaseColor(127, 140, 141));

                // ── Title ──
                doc.Add(new Paragraph(reportTitle, fontTitle)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 4f
                });

                doc.Add(new Paragraph(lblSummary.Text, fontSubtitle)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 14f
                });

                // ── PDF Table ──
                var pdfTable = new PdfPTable(dgv.Columns.Count)
                {
                    WidthPercentage = 100f,
                    SpacingBefore = 5f
                };

                // Proportional column widths
                float[] colWidths = new float[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    string hdr = dgv.Columns[i].HeaderText;
                    if (hdr == "Patient" || hdr == "Doctor") colWidths[i] = 1.8f;
                    else if (hdr == "Specialization" || hdr == "Reason") colWidths[i] = 1.6f;
                    else if (hdr == "ID") colWidths[i] = 0.4f;
                    else if (hdr == "Time") colWidths[i] = 0.8f;
                    else if (hdr == "Date" || hdr == "Paid On") colWidths[i] = 1.1f;
                    else if (hdr == "Status") colWidths[i] = 0.9f;
                    else colWidths[i] = 1.0f;
                }
                pdfTable.SetWidths(colWidths);

                // Header cells
                var headerBg = new BaseColor(44, 62, 80);
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    var cell = new PdfPCell(new Phrase(dgv.Columns[i].HeaderText, fontHeader))
                    {
                        BackgroundColor = headerBg,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        VerticalAlignment = Element.ALIGN_MIDDLE,
                        Padding = 6f,
                        Border = iTextSharp.text.Rectangle.NO_BORDER
                    };
                    pdfTable.AddCell(cell);
                }

                // Data cells
                var bgWhite = BaseColor.WHITE;
                var bgStripe = new BaseColor(245, 248, 250);
                var bgDone = new BaseColor(220, 255, 220);
                var bgCancelled = new BaseColor(255, 220, 220);
                var bgPending = new BaseColor(255, 245, 200);
                var borderColor = new BaseColor(220, 220, 220);

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    string rowStatus = dgv.Rows[r].Cells["Status"].Value?.ToString() ?? "";
                    BaseColor rowBg = r % 2 == 0 ? bgWhite : bgStripe;

                    for (int c = 0; c < dgv.Columns.Count; c++)
                    {
                        var raw = dgv.Rows[r].Cells[c].Value;
                        string text = "";

                        if (raw is DateTime dt)
                            text = dt.ToString("MM/dd/yyyy");
                        else if (raw is TimeSpan ts)
                            text = ts.ToString(@"hh\:mm\:ss");
                        else
                            text = raw?.ToString() ?? "";

                        string colName = dgv.Columns[c].HeaderText;
                        BaseColor cellBg = rowBg;
                        iTextSharp.text.Font cellFont = fontCell;

                        // Status column highlight
                        if (colName == "Status")
                        {
                            if (rowStatus == "Done" || rowStatus == "Paid")
                            {
                                cellBg = bgDone;
                                cellFont = fontCellBold;
                            }
                            else if (rowStatus == "Cancelled")
                            {
                                cellBg = bgCancelled;
                                cellFont = fontCellBold;
                            }
                            else if (rowStatus == "Pending" || rowStatus == "Unpaid")
                            {
                                cellBg = bgPending;
                                cellFont = fontCellBold;
                            }
                        }

                        var cell = new PdfPCell(new Phrase(text, cellFont))
                        {
                            BackgroundColor = cellBg,
                            HorizontalAlignment = (colName == "ID" || colName == "Time")
                                ? Element.ALIGN_CENTER : Element.ALIGN_LEFT,
                            VerticalAlignment = Element.ALIGN_MIDDLE,
                            Padding = 5f,
                            BorderColor = borderColor,
                            BorderWidth = 0.5f
                        };
                        pdfTable.AddCell(cell);
                    }
                }

                doc.Add(pdfTable);

                // ── Generated timestamp ──
                doc.Add(new Paragraph(
                    $"\nGenerated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}  |     Ranz Junnel Lapis",
                    fontFooter)
                {
                    Alignment = Element.ALIGN_RIGHT,
                    SpacingBefore = 10f
                });

                doc.Close();

                var result = MessageBox.Show(
                    "PDF exported successfully! Do you want to open it now?",
                    "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ══════════════════════════════════════════════════════
    //  PDF PAGE EVENT — running header + page numbers
    // ══════════════════════════════════════════════════════

    public class PdfPageEvent : PdfPageEventHelper
    {
        private readonly string _title;
        private readonly string _subtitle;
        private PdfTemplate _totalPages;

        public PdfPageEvent(string title, string subtitle)
        {
            _title = title;
            _subtitle = subtitle;
        }

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            _totalPages = writer.DirectContent.CreateTemplate(30, 12);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            var cb = writer.DirectContent;
            float pageWidth = document.PageSize.Width;
            float pageHeight = document.PageSize.Height;
            float leftMargin = document.LeftMargin;

            var bfBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, false);
            var bfNormal = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);

            // ── Dark top header bar ──
            cb.SetColorFill(new BaseColor(44, 62, 80));
            cb.Rectangle(0, pageHeight - 22, pageWidth, 22);
            cb.Fill();

            // Title on left
            cb.BeginText();
            cb.SetFontAndSize(bfBold, 9f);
            cb.SetColorFill(BaseColor.WHITE);
            cb.SetTextMatrix(leftMargin, pageHeight - 15);
            cb.ShowText(_title);

            // Subtitle on right
            cb.SetFontAndSize(bfNormal, 8f);
            cb.SetTextMatrix(pageWidth - leftMargin - 200, pageHeight - 15);
            cb.ShowText(_subtitle);
            cb.EndText();

            // ── Bottom: Page X of Y ──
            string pageNum = $"Page {writer.PageNumber} of ";
            cb.BeginText();
            cb.SetFontAndSize(bfNormal, 8f);
            cb.SetColorFill(new BaseColor(127, 140, 141));
            cb.SetTextMatrix(pageWidth / 2f - 25, 10);
            cb.ShowText(pageNum);
            cb.EndText();

            // Placeholder for total (filled on close)
            cb.AddTemplate(_totalPages, pageWidth / 2f + 15, 10);
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            var bfNormal = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            _totalPages.BeginText();
            _totalPages.SetFontAndSize(bfNormal, 8f);
            _totalPages.SetColorFill(new BaseColor(127, 140, 141));
            _totalPages.SetTextMatrix(0, 0);
            _totalPages.ShowText((writer.PageNumber - 1).ToString());
            _totalPages.EndText();
        }
    }
}