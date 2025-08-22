using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MedicalAppointments
{
    public partial class DoctorListForm : Form
    {
        private DataGridView dgvDoctors;

        public DoctorListForm()
        {
            InitializeComponent();
            LoadDoctors();
        }

        private void InitializeComponent()
        {
            this.Text = "Doctors List";
            this.Width = 600;
            this.Height = 400;

            dgvDoctors = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            this.Controls.Add(dgvDoctors);
        }

        private void LoadDoctors()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();

                var sql = "SELECT DoctorId, Name, Specialty FROM Doctors";
                using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);

                var table = new DataTable();
                adapter.Fill(table);

                dgvDoctors.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load doctors:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
