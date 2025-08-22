using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory
{
    public partial class SearchMedicineForm : Form
    {
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvResults;

        public SearchMedicineForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Search Medicines";
            this.Width = 600;
            this.Height = 400;

            Label lblSearch = new Label { Text = "Search by Name or Category:", Top = 20, Left = 20, Width = 180 };
            txtSearch = new TextBox { Top = 20, Left = 210, Width = 250 };

            btnSearch = new Button { Text = "Search", Top = 20, Left = 470, Width = 80, Height = 30 };
            btnSearch.Click += BtnSearch_Click;

            dgvResults = new DataGridView
            {
                Top = 60,
                Left = 20,
                Width = 540,
                Height = 280,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(dgvResults);
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Enter a search term.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();

                using var cmd = new SqlCommand("dbo.SearchMedicine", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", txtSearch.Text);

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                dgvResults.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:\n" + ex.Message);
            }
        }
    }
}
