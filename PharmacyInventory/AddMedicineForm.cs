using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory
{
    public partial class AddMedicineForm : Form
    {
        private TextBox txtName, txtCategory, txtPrice, txtQuantity;
        private Button btnAdd;

        public AddMedicineForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Add New Medicine";
            this.Width = 400;
            this.Height = 300;

            Label lblName = new Label { Text = "Name:", Top = 20, Left = 30, Width = 100 };
            txtName = new TextBox { Top = 20, Left = 150, Width = 200 };

            Label lblCategory = new Label { Text = "Category:", Top = 60, Left = 30, Width = 100 };
            txtCategory = new TextBox { Top = 60, Left = 150, Width = 200 };

            Label lblPrice = new Label { Text = "Price:", Top = 100, Left = 30, Width = 100 };
            txtPrice = new TextBox { Top = 100, Left = 150, Width = 200 };

            Label lblQuantity = new Label { Text = "Quantity:", Top = 140, Left = 30, Width = 100 };
            txtQuantity = new TextBox { Top = 140, Left = 150, Width = 200 };

            btnAdd = new Button { Text = "Add Medicine", Top = 190, Left = 150, Width = 200, Height = 35 };
            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblCategory);
            this.Controls.Add(txtCategory);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantity);
            this.Controls.Add(btnAdd);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Invalid price or quantity.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();

                // Fixed: add dbo schema
                using var cmd = new SqlCommand("dbo.AddMedicine", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", qty);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Medicine added successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add medicine:\n" + ex.Message);
            }
        }
    }
}
