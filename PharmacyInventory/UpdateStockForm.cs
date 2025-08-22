using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory
{
    public partial class UpdateStockForm : Form
    {
        private ComboBox cmbMedicines;
        private TextBox txtQuantity;
        private Button btnUpdate;

        public UpdateStockForm()
        {
            InitializeComponent();
            LoadMedicines();
        }

        private void InitializeComponent()
        {
            this.Text = "Update Stock";
            this.Width = 400;
            this.Height = 250;

            Label lblMedicine = new Label { Text = "Select Medicine:", Top = 20, Left = 20, Width = 120 };
            cmbMedicines = new ComboBox { Top = 20, Left = 150, Width = 200 };

            Label lblQuantity = new Label { Text = "New Quantity:", Top = 60, Left = 20, Width = 120 };
            txtQuantity = new TextBox { Top = 60, Left = 150, Width = 200 };

            btnUpdate = new Button { Text = "Update Stock", Top = 100, Left = 150, Width = 200, Height = 35 };
            btnUpdate.Click += BtnUpdate_Click;

            this.Controls.Add(lblMedicine);
            this.Controls.Add(cmbMedicines);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantity);
            this.Controls.Add(btnUpdate);
        }

        private void LoadMedicines()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "SELECT MedicineId, Name FROM Medicines";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);

                cmbMedicines.DataSource = dt;
                cmbMedicines.DisplayMember = "Name";
                cmbMedicines.ValueMember = "MedicineId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load medicines:\n" + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (cmbMedicines.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select a medicine and enter quantity.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                // Updated to include dbo schema
                using var cmd = new SqlCommand("dbo.UpdateStock", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MedicineID", cmbMedicines.SelectedValue);
                cmd.Parameters.AddWithValue("@Quantity", qty);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Stock updated successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update stock:\n" + ex.Message);
            }
        }
    }
}
