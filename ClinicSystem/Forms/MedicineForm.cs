using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClinicSystem.Helpers;

namespace ClinicSystem.Forms
{
    public class MedicineForm : Form
    {
        private DataGridView dgvMedicines;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Label lblLowStock;
        private Label lblTitle;

        public MedicineForm()
        {
            InitializeComponents();
            LoadMedicines();
            CheckLowStock();
        }

        private void InitializeComponents()
        {
            this.Text = "Medicine / Inventory Management";
            this.Size = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = new Label()
            {
                Text = "💊 Medicine Inventory",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(400, 35),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            Label lblSearch = new Label()
            {
                Text = "Search:",
                Location = new Point(20, 65),
                Size = new Size(55, 25),
                Font = new Font("Arial", 9),
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtSearch = new TextBox()
            {
                Location = new Point(78, 63),
                Size = new Size(250, 25),
                Font = new Font("Arial", 10)
            };
            txtSearch.TextChanged += (s, e) => LoadMedicines(txtSearch.Text);

            lblLowStock = new Label()
            {
                Text = "",
                Location = new Point(500, 63),
                Size = new Size(360, 25),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleRight
            };

            dgvMedicines = new DataGridView()
            {
                Location = new Point(20, 100),
                Size = new Size(840, 380),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle()
                {
                    BackColor = Color.FromArgb(245, 245, 245)
                }
            };

            btnAdd = new Button()
            {
                Text = "➕ Add",
                Location = new Point(20, 495),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button()
            {
                Text = "✏️ Edit",
                Location = new Point(130, 495),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button()
            {
                Text = "🗑️ Delete",
                Location = new Point(240, 495),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button()
            {
                Text = "🔄 Refresh",
                Location = new Point(350, 495),
                Size = new Size(100, 38),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9)
            };
            btnRefresh.Click += (s, e) => { LoadMedicines(); CheckLowStock(); };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblSearch, txtSearch, lblLowStock,
                dgvMedicines, btnAdd, btnEdit, btnDelete, btnRefresh
            });
        }

        private void LoadMedicines(string search = "")
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = @"SELECT id, name AS 'Medicine Name', 
                                description AS 'Description',
                                quantity AS 'Qty',
                                unit AS 'Unit',
                                price AS 'Price (₱)',
                                low_stock_alert AS 'Low Stock At',
                                CASE WHEN quantity <= low_stock_alert 
                                     THEN '⚠️ LOW' ELSE '✅ OK' 
                                END AS 'Stock Status'
                                FROM medicines
                                WHERE name LIKE @s
                                ORDER BY name";
                var adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvMedicines.DataSource = dt;

                // Hide id column
                if (dgvMedicines.Columns["id"] != null)
                    dgvMedicines.Columns["id"].Visible = false;

                // Color low stock rows red
                foreach (DataGridViewRow row in dgvMedicines.Rows)
                {
                    if (row.Cells["Stock Status"].Value?.ToString().Contains("LOW") == true)
                        row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void CheckLowStock()
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM medicines WHERE quantity <= low_stock_alert";
                var cmd = new MySqlCommand(query, conn);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                lblLowStock.Text = count > 0 ? $"⚠️ {count} medicine(s) LOW on stock!" : "";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ShowMedicineDialog();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medicine first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvMedicines.SelectedRows[0].Cells["id"].Value);
            ShowMedicineDialog(id);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a medicine first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = dgvMedicines.SelectedRows[0].Cells["Medicine Name"].Value.ToString();
            int id = Convert.ToInt32(dgvMedicines.SelectedRows[0].Cells["id"].Value);

            var confirm = MessageBox.Show($"Delete '{name}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "DELETE FROM medicines WHERE id = @id";
                    var cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadMedicines();
                CheckLowStock();
                MessageBox.Show("Medicine deleted!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowMedicineDialog(int id = 0)
        {
            bool isEdit = id > 0;
            DataRow existing = null;

            if (isEdit)
            {
                using (var conn = DBHelper.GetConnection())
                {
                    var adapter = new MySqlDataAdapter(
                        "SELECT * FROM medicines WHERE id = @id", conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0) existing = dt.Rows[0];
                }
            }

            Form dialog = new Form()
            {
                Text = isEdit ? "Edit Medicine" : "Add Medicine",
                Size = new Size(420, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.WhiteSmoke
            };

            // Fields
            string[] labels = { "Medicine Name:", "Description:", "Quantity:", "Unit:", "Price (₱):", "Low Stock Alert:" };
            TextBox[] fields = new TextBox[6];
            int y = 20;

            for (int i = 0; i < labels.Length; i++)
            {
                new Label() { Text = labels[i], Location = new Point(15, y + 3), Size = new Size(130, 22), Font = new Font("Arial", 9) }.Let(dialog.Controls.Add);
                fields[i] = new TextBox() { Location = new Point(150, y), Size = new Size(240, 25), Font = new Font("Arial", 10) };
                dialog.Controls.Add(fields[i]);
                y += 40;
            }

            // Fill existing data
            if (isEdit && existing != null)
            {
                fields[0].Text = existing["name"].ToString();
                fields[1].Text = existing["description"].ToString();
                fields[2].Text = existing["quantity"].ToString();
                fields[3].Text = existing["unit"].ToString();
                fields[4].Text = existing["price"].ToString();
                fields[5].Text = existing["low_stock_alert"].ToString();
            }
            else
            {
                fields[5].Text = "10"; // default low stock alert
            }

            Button btnSave = new Button()
            {
                Text = "💾 Save",
                Location = new Point(150, y + 10),
                Size = new Size(120, 38),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(fields[0].Text))
                {
                    MessageBox.Show("Medicine name is required!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var conn = DBHelper.GetConnection())
                    {
                        string query = isEdit
                            ? @"UPDATE medicines SET name=@n, description=@d, quantity=@q, 
                               unit=@u, price=@p, low_stock_alert=@l WHERE id=@id"
                            : @"INSERT INTO medicines(name,description,quantity,unit,price,low_stock_alert)
                               VALUES(@n,@d,@q,@u,@p,@l)";

                        var cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@n", fields[0].Text);
                        cmd.Parameters.AddWithValue("@d", fields[1].Text);
                        cmd.Parameters.AddWithValue("@q", int.TryParse(fields[2].Text, out int qty) ? qty : 0);
                        cmd.Parameters.AddWithValue("@u", fields[3].Text);
                        cmd.Parameters.AddWithValue("@p", decimal.TryParse(fields[4].Text, out decimal price) ? price : 0);
                        cmd.Parameters.AddWithValue("@l", int.TryParse(fields[5].Text, out int low) ? low : 10);
                        if (isEdit) cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(isEdit ? "Medicine updated!" : "Medicine added!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadMedicines();
                    CheckLowStock();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dialog.Controls.Add(btnSave);
            dialog.ShowDialog();
        }
    }

    // Extension helper
    public static class ControlExtensions
    {
        public static void Let(this Control c, Action<Control> action) => action(c);
    }
}