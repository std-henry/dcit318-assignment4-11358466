using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory
{
    public partial class MedicineListForm : Form
    {
        private DataGridView dgvMedicines;

        public MedicineListForm()
        {
            InitializeComponent();
            LoadMedicines();
        }

        private void InitializeComponent()
        {
            this.Text = "Medicines List";
            this.Width = 600;
            this.Height = 400;

            dgvMedicines = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            this.Controls.Add(dgvMedicines);
        }

        private void LoadMedicines()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();

                var sql = "SELECT MedicineId, Name, Category, Price, Quantity FROM Medicines";
                using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);

                var table = new DataTable();
                adapter.Fill(table);

                dgvMedicines.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load medicines:\n" + ex.Message);
            }
        }
    }
}
