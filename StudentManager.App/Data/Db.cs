using Microsoft.Data.SqlClient;

namespace StudentManager.App.Data;

/// <summary>
/// Centralizes SQL Server connection configuration for StudentDb.
/// </summary>
public static class Db
{
    // Assignment sheet uses (localdb)\MSSQLLocalDB; configured for .\SQLEXPRESS installed on this machine.
    public const string ConnectionString =
        @"Server=.\SQLEXPRESS;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection(string? connectionString = null)
        => new(connectionString ?? ConnectionString);
}
