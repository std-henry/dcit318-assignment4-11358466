using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory
{
    public partial class RecordSaleForm : Form
    {
        private ComboBox cmbMedicines;
        private TextBox txtQuantitySold;
        private Button btnRecord;

        public RecordSaleForm()
        {
            InitializeComponent();
            LoadMedicines();
        }

        private void InitializeComponent()
        {
            this.Text = "Record Sale";
            this.Width = 400;
            this.Height = 250;

            Label lblMedicine = new Label { Text = "Select Medicine:", Top = 20, Left = 20, Width = 120 };
            cmbMedicines = new ComboBox { Top = 20, Left = 150, Width = 200 };

            Label lblQuantity = new Label { Text = "Quantity Sold:", Top = 60, Left = 20, Width = 120 };
            txtQuantitySold = new TextBox { Top = 60, Left = 150, Width = 200 };

            btnRecord = new Button { Text = "Record Sale", Top = 100, Left = 150, Width = 200, Height = 35 };
            btnRecord.Click += BtnRecord_Click;

            this.Controls.Add(lblMedicine);
            this.Controls.Add(cmbMedicines);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantitySold);
            this.Controls.Add(btnRecord);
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

        private void BtnRecord_Click(object? sender, EventArgs e)
        {
            if (cmbMedicines.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantitySold.Text))
            {
                MessageBox.Show("Please select a medicine and enter quantity sold.");
                return;
            }

            if (!int.TryParse(txtQuantitySold.Text, out int qtySold))
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();

                // Updated to include dbo schema
                using var cmd = new SqlCommand("dbo.RecordSale", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MedicineID", cmbMedicines.SelectedValue);
                cmd.Parameters.AddWithValue("@QuantitySold", qtySold);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sale recorded successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to record sale:\n" + ex.Message);
            }
        }
    }
}
