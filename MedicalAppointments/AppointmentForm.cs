using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MedicalAppointments
{
    public partial class AppointmentForm : Form
    {
        private ComboBox cmbDoctors;
        private ComboBox cmbPatients;
        private DateTimePicker dtpDate;
        private Button btnBook;

        public AppointmentForm()
        {
            InitializeComponent();
            LoadDoctors();
            LoadPatients();
        }

        private void InitializeComponent()
        {
            this.Text = "Book Appointment";
            this.Width = 400;
            this.Height = 300;

            Label lblDoctor = new Label { Text = "Doctor:", Top = 20, Left = 30, Width = 100 };
            cmbDoctors = new ComboBox { Top = 20, Left = 140, Width = 200 };

            Label lblPatient = new Label { Text = "Patient:", Top = 60, Left = 30, Width = 100 };
            cmbPatients = new ComboBox { Top = 60, Left = 140, Width = 200 };

            Label lblDate = new Label { Text = "Date & Time:", Top = 100, Left = 30, Width = 100 };
            dtpDate = new DateTimePicker { Top = 100, Left = 140, Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            btnBook = new Button { Text = "Book Appointment", Top = 150, Left = 140, Width = 200, Height = 40 };
            btnBook.Click += BtnBook_Click;

            this.Controls.Add(lblDoctor);
            this.Controls.Add(cmbDoctors);
            this.Controls.Add(lblPatient);
            this.Controls.Add(cmbPatients);
            this.Controls.Add(lblDate);
            this.Controls.Add(dtpDate);
            this.Controls.Add(btnBook);
        }

        private void LoadDoctors()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "SELECT DoctorId, Name FROM Doctors";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);
                cmbDoctors.DataSource = dt;
                cmbDoctors.DisplayMember = "Name";
                cmbDoctors.ValueMember = "DoctorId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors:\n" + ex.Message);
            }
        }

        private void LoadPatients()
        {
            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "SELECT PatientId, Name FROM Patients";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                var dt = new DataTable();
                dt.Load(reader);
                cmbPatients.DataSource = dt;
                cmbPatients.DisplayMember = "Name";
                cmbPatients.ValueMember = "PatientId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patients:\n" + ex.Message);
            }
        }

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (cmbDoctors.SelectedValue == null || cmbPatients.SelectedValue == null)
            {
                MessageBox.Show("Please select both doctor and patient.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(Db.ConnString);
                conn.Open();
                var sql = "INSERT INTO Appointments (DoctorId, PatientId, AppointmentDate) VALUES (@DoctorId, @PatientId, @Date)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@DoctorId", cmbDoctors.SelectedValue);
                cmd.Parameters.AddWithValue("@PatientId", cmbPatients.SelectedValue);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Appointment booked successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to book appointment:\n" + ex.Message);
            }
        }
    }
}
