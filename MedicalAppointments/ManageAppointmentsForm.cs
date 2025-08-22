using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MedicalAppointments
{
    public partial class ManageAppointmentsForm : Form
    {
        private DataGridView dgvAppointments;
        private Button btnUpdate;
        private Button btnDelete;
        private DateTimePicker dtpDate;

        private DataTable appointmentsTable;

        public ManageAppointmentsForm()
        {
            InitializeComponent();
            LoadAppointments();
        }

        private void InitializeComponent()
        {
            this.Text = "Manage Appointments";
            this.Width = 700;
            this.Height = 400;

            dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 250,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            Label lblDate = new Label { Text = "New Date & Time:", Top = 260, Left = 20, Width = 120 };
            dtpDate = new DateTimePicker { Top = 260, Left = 150, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            btnUpdate = new Button { Text = "Update", Top = 300, Left = 150, Width = 100, Height = 30 };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button { Text = "Delete", Top = 300, Left = 270, Width = 100, Height = 30 };
            btnDelete.Click += BtnDelete_Click;

            this.Controls.Add(dgvAppointments);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtpDate);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
        }

        private void LoadAppointments()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = @"
                    SELECT a.AppointmentId, d.Name AS Doctor, p.Name AS Patient, a.AppointmentDate
                    FROM Appointments a
                    JOIN Doctors d ON a.DoctorId = d.DoctorId
                    JOIN Patients p ON a.PatientId = p.PatientId";

                using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);

                appointmentsTable = new DataTable();
                adapter.Fill(appointmentsTable);

                dgvAppointments.DataSource = appointmentsTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load appointments:\n" + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an appointment first.");
                return;
            }

            int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["AppointmentId"].Value);

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "UPDATE Appointments SET AppointmentDate = @Date WHERE AppointmentId = @Id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value);
                cmd.Parameters.AddWithValue("@Id", appointmentId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment updated successfully.");
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update appointment:\n" + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an appointment first.");
                return;
            }

            int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["AppointmentId"].Value);

            var confirm = MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "DELETE FROM Appointments WHERE AppointmentId = @Id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", appointmentId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment deleted successfully.");
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete appointment:\n" + ex.Message);
            }
        }
    }
}
