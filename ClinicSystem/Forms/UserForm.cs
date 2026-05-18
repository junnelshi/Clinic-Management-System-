using ClinicSystem.DAL;
using ClinicSystem.Models;
using System;
using System.Windows.Forms;

namespace ClinicSystem.Forms
{
    public class UserForm : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDeactivate;

        public UserForm()
        {
            Text = "User Management (Admin Only)";
            Size = new System.Drawing.Size(750, 450);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "⚙️  User Accounts", Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold),
                                       Dock = DockStyle.Top, Height = 40, TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                                       Padding = new Padding(5, 0, 0, 0) };

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 45 };
            btnAdd        = new Button { Text = "➕ Add User",    Location = new System.Drawing.Point(5, 9),   Width = 100 };
            btnEdit       = new Button { Text = "✏️ Edit",        Location = new System.Drawing.Point(113, 9), Width = 80 };
            btnDeactivate = new Button { Text = "🚫 Deactivate",  Location = new System.Drawing.Point(201, 9), Width = 100,
                                         BackColor = System.Drawing.Color.Tomato, ForeColor = System.Drawing.Color.White };

            btnAdd.Click        += (s, e) => { using var f = new UserEditForm(null); if (f.ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click       += (s, e) => { if (dgv.CurrentRow?.DataBoundItem is User u) { using var f = new UserEditForm(u); if (f.ShowDialog() == DialogResult.OK) LoadData(); } };
            btnDeactivate.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.DataBoundItem is User u &&
                    MessageBox.Show($"Deactivate {u.FullName}?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { UserDAL.Delete(u.UserId); LoadData(); }
            };

            pnlTop.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeactivate });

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

        private void LoadData() => dgv.DataSource = UserDAL.GetAll();
    }

    public class UserEditForm : Form
    {
        private User _user;
        private TextBox txtUsername, txtPassword, txtFullName;
        private ComboBox cboRole;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public UserEditForm(User user)
        {
            _user           = user;
            Text            = user == null ? "Add User" : "Edit User";
            Size            = new System.Drawing.Size(380, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition   = FormStartPosition.CenterParent;
            MaximizeBox     = false;
            BuildUI();
            if (user != null) PopulateFields();
        }

        private void BuildUI()
        {
            int lx = 20, tx = 140, w = 200, y = 20;

            void AddRow(string label, Control ctrl, ref int yy)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(lx, yy + 3), Width = 115 });
                ctrl.Location = new System.Drawing.Point(tx, yy); ctrl.Width = w;
                Controls.Add(ctrl);
                yy += 35;
            }

            txtUsername = new TextBox();
            txtPassword = new TextBox { PasswordChar = '*' };
            txtFullName = new TextBox();
            cboRole     = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cboRole.Items.AddRange(new[] { "Admin", "Receptionist", "Doctor" });
            cboRole.SelectedIndex = 1;
            chkActive = new CheckBox { Text = "Active", Checked = true };

            AddRow("Username *",  txtUsername, ref y);
            AddRow("Password *",  txtPassword, ref y);
            AddRow("Full Name *", txtFullName, ref y);
            AddRow("Role",        cboRole,     ref y);
            chkActive.Location = new System.Drawing.Point(tx, y); y += 35;
            Controls.Add(chkActive);

            btnSave   = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new System.Drawing.Point(140, y), Width = 90,
                                     BackColor = System.Drawing.Color.SteelBlue, ForeColor = System.Drawing.Color.White };
            btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(240, y), Width = 80 };
            btnSave.Click += BtnSave_Click;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void PopulateFields()
        {
            txtUsername.Text       = _user.Username;
            txtUsername.Enabled    = false; // can't change username
            txtFullName.Text       = _user.FullName;
            cboRole.SelectedItem   = _user.Role;
            chkActive.Checked      = _user.IsActive;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("All fields are required.", "Validation");
                DialogResult = DialogResult.None;
                return;
            }

            var u = _user ?? new User();
            u.Username = txtUsername.Text.Trim();
            u.Password = txtPassword.Text.Trim();
            u.FullName = txtFullName.Text.Trim();
            u.Role     = cboRole.SelectedItem?.ToString() ?? "Receptionist";
            u.IsActive = chkActive.Checked;

            if (_user == null) UserDAL.Add(u);
            else               UserDAL.Update(u);
        }
    }
}
