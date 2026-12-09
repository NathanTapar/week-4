using Microsoft.Data.SqlClient;
namespace Week3_Prototype.Data;

public static class DatabaseSettings
{
    // Local Windows authentication: no username or password is stored in source.
    public const string DefaultConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Week4Library;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5";
    public static string ConnectionString => DefaultConnectionString;
    public static string MasterConnectionString => new SqlConnectionStringBuilder(ConnectionString)
        { InitialCatalog = "master" }.ConnectionString;
}
