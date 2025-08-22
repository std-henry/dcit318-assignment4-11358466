using System;
using System.Windows.Forms;

namespace MedicalAppointments
{
    public partial class MainForm : Form
    {
        private Button btnDoctors;
        private Button btnAppointments;
        private Button btnManageAppointments;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Medical Appointment System";
            this.Width = 400;
            this.Height = 250;

            btnDoctors = new Button
            {
                Text = "View Doctors",
                Width = 200,
                Height = 40,
                Top = 20,
                Left = 90
            };
            btnDoctors.Click += BtnDoctors_Click;

            btnAppointments = new Button
            {
                Text = "Book Appointment",
                Width = 200,
                Height = 40,
                Top = 80,
                Left = 90
            };
            btnAppointments.Click += BtnAppointments_Click;

            btnManageAppointments = new Button
            {
                Text = "Manage Appointments",
                Width = 200,
                Height = 40,
                Top = 140,
                Left = 90
            };
            btnManageAppointments.Click += BtnManageAppointments_Click;

            this.Controls.Add(btnDoctors);
            this.Controls.Add(btnAppointments);
            this.Controls.Add(btnManageAppointments);
        }

        private void BtnDoctors_Click(object? sender, EventArgs e)
        {
            var form = new DoctorListForm();
            form.ShowDialog();
        }

        private void BtnAppointments_Click(object? sender, EventArgs e)
        {
            var form = new AppointmentForm();
            form.ShowDialog();
        }

        private void BtnManageAppointments_Click(object? sender, EventArgs e)
        {
            var form = new ManageAppointmentsForm();
            form.ShowDialog();
        }
    }
}
