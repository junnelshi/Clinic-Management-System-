using ClinicSystem.Helpers;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class MainForm : Form
    {
        private MenuStrip menuStrip;

        public MainForm()
        {
            Text            = $"Clinic Management System  |  {SessionHelper.FullName} ({SessionHelper.Role})";
            Size            = new System.Drawing.Size(1100, 700);
            StartPosition   = FormStartPosition.CenterScreen;
            IsMdiContainer  = true;
            WindowState     = FormWindowState.Maximized;

            BuildMenu();
            FormClosed += (s, e) => Application.Exit();
        }

        private void BuildMenu()
        {
            menuStrip = new MenuStrip();

            // ── PATIENTS
            var mnuPatients = new ToolStripMenuItem("👤  Patients");
            mnuPatients.DropDownItems.Add("Manage Patients", null, (s, e) => OpenChild(new PatientForm()));

            // ── DOCTORS (Admin only)
            var mnuDoctors = new ToolStripMenuItem("🩺  Doctors");
            mnuDoctors.DropDownItems.Add("Manage Doctors", null, (s, e) => OpenChild(new DoctorForm()));
            mnuDoctors.Visible = SessionHelper.IsAdmin;

            // ── APPOINTMENTS
            var mnuAppt = new ToolStripMenuItem("📅  Appointments");
            mnuAppt.DropDownItems.Add("Manage Appointments", null, (s, e) => OpenChild(new AppointmentForm()));

            // ── BILLING
            var mnuBilling = new ToolStripMenuItem("💰  Billing");
            mnuBilling.DropDownItems.Add("Billing Records",  null, (s, e) => OpenChild(new BillingForm()));

            // ── REPORTS
            var mnuReports = new ToolStripMenuItem("📊  Reports");
            mnuReports.DropDownItems.Add("Daily Appointments", null, (s, e) => OpenChild(new ReportForm("daily")));
            mnuReports.DropDownItems.Add("Revenue Summary",    null, (s, e) => OpenChild(new ReportForm("revenue")));

            // ── USER MANAGEMENT (Admin only)
            var mnuUsers = new ToolStripMenuItem("⚙️  Users");
            mnuUsers.DropDownItems.Add("Manage Users", null, (s, e) => OpenChild(new UserForm()));
            mnuUsers.Visible = SessionHelper.IsAdmin;

            // ── LOGOUT
            var mnuLogout = new ToolStripMenuItem("🚪  Logout");
            mnuLogout.Click += (s, e) =>
            {
                SessionHelper.Clear();
                new LoginForm().Show();
                Close();
            };

            menuStrip.Items.AddRange(new ToolStripItem[]
            { mnuPatients, mnuDoctors, mnuAppt, mnuBilling, mnuReports, mnuUsers, mnuLogout });

            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
        }

        private void OpenChild(Form child)
        {
            child.MdiParent = this;
            child.Show();
        }
    }
}
