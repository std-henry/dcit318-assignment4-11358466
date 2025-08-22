using System;
using System.Windows.Forms;

namespace PharmacyInventory;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // try
        // {
        //     var meds = Db.QuickMedicines();
        //     MessageBox.Show($"Connected to PharmacyDB \nMedicines: {meds}");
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
        Application.Run(new MainForm());
    }
}
