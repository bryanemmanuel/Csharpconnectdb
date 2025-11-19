using Microsoft.Data.SqlClient;

Console.WriteLine("Hello, World!");

string connectionString = @"Server=LAPTOP-KREL5TFF\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

try
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        Console.WriteLine("Attempting to connect to SQL Server...");
        connection.Open();
        Console.WriteLine("✓ Successfully connected to the database!");
        Console.WriteLine($"Database: {connection.Database}");
        Console.WriteLine($"Server: {connection.DataSource}");
    }
}
catch (SqlException ex)
{
    Console.WriteLine("✗ Connection failed!");
    Console.WriteLine($"Error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine("✗ An unexpected error occurred!");
    Console.WriteLine($"Error: {ex.Message}");
}
