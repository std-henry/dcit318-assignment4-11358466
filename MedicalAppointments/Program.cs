using System;
using System.Windows.Forms;

namespace MedicalAppointments;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // try
        // {
        //     var (doctors, patients) = Db.QuickCounts();
        //     MessageBox.Show(
        //         $"Connected to MedicalDB \nDoctors: {doctors}\nPatients: {patients}",
        //         "Database OK",
        //         MessageBoxButtons.OK,
        //         MessageBoxIcon.Information
        //     );
        // }
        // catch (Exception ex)
        // {
        //     MessageBox.Show(
        //         "Database connection failed:\n\n" + ex.Message,
        //         "Database Error",
        //         MessageBoxButtons.OK,
        //         MessageBoxIcon.Error
        //     );
        // }

        // Application.Run(new Form1());
        // Application.Run(new DoctorListForm());
        Application.Run(new MainForm());
    }
}
