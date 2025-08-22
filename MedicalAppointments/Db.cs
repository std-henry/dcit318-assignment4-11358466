using System.Configuration;
using Microsoft.Data.SqlClient;

namespace MedicalAppointments;

public static class Db
{
    public static string ConnString =>
        ConfigurationManager.ConnectionStrings["MedicalDb"]!.ConnectionString;

    public static (int doctors, int patients) QuickCounts()
    {
        using var conn = new SqlConnection(ConnString);
        conn.Open();

        const string sql = @"
            SELECT
                (SELECT COUNT(*) FROM Doctors) AS Doctors,
                (SELECT COUNT(*) FROM Patients) AS Patients;";

        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetInt32(0), r.GetInt32(1));
    }
}
