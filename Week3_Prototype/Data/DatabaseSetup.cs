using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
namespace Week3_Prototype.Data;

public static class DatabaseSetup
{
    public static string ReadScript()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Database_Setup.sql")
            ?? throw new InvalidOperationException("The embedded database setup script is missing.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
    public static void Initialize()
    {
        try
        {
            using var connection = new SqlConnection(DatabaseSettings.MasterConnectionString);
            connection.Open();
            foreach (string batch in Regex.Split(ReadScript(), @"^\s*GO\s*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using var command = new SqlCommand(batch, connection);
                command.ExecuteNonQuery();
            }
        }
        catch (SqlException)
        {
            throw new BookDataException("Database setup could not finish. Install and start SQL Server Express LocalDB, then run Setup_Database.cmd again.");
        }
    }
}
