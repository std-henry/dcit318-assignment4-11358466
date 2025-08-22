using System.Configuration;
using Microsoft.Data.SqlClient;

namespace PharmacyInventory;

public static class Db
{
    public static string ConnString =>
        ConfigurationManager.ConnectionStrings["PharmacyDb"]!.ConnectionString;

    // quick test: count medicines and suppliers
    public static int QuickMedicines()
    {
        using var conn = new SqlConnection(ConnString);
        conn.Open();
        const string sql = "SELECT COUNT(*) FROM Medicines";
        using var cmd = new SqlCommand(sql, conn);
        return (int)cmd.ExecuteScalar();
    }
}
