using Lift_Assignment.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Lift_Assignment.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Tests database connection asynchronously
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(); // Async to avoid blocking UI
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Initializes database and LiftLogs table if they don't exist
        public async Task<bool> InitializeDatabaseAsync()
        {
            try
            {
                // Connect to master DB to create application DB if needed
                string masterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true;";
                using (var connection = new SqlConnection(masterConnectionString))
                {
                    await connection.OpenAsync();
                    string createDbQuery = @"
                        IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'LiftSystem01')
                        BEGIN
                            CREATE DATABASE LiftSystem01;
                        END";

                    using var command = new SqlCommand(createDbQuery, connection);
                    await command.ExecuteNonQueryAsync();
                }

                // Connect to application DB to create LiftLogs table if needed
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LiftLogs' AND xtype='U')
                        BEGIN
                            CREATE TABLE LiftLogs (
                                Id INT IDENTITY(1,1) PRIMARY KEY,
                                CurrentFloor INT NOT NULL,
                                TargetFloor INT NOT NULL,
                                Inbound BIT NOT NULL,
                                OperationType NVARCHAR(100) NOT NULL,
                                Timestamp DATETIME NOT NULL
                            )
                        END";

                    using var command = new SqlCommand(createTableQuery, connection);
                    await command.ExecuteNonQueryAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Database initialization failed: {ex.Message}");
                return false;
            }
        }

        // Logs elevator operations asynchronously
        public async Task LogOperationAsync(int currentFloor, int targetFloor, bool isMoving, string operationType)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(); // Async for non-blocking operation

                string query = @"
                    INSERT INTO LiftLogs (CurrentFloor, TargetFloor, Inbound, OperationType, Timestamp)
                    VALUES (@CurrentFloor, @TargetFloor, @Inbound, @OperationType, @Timestamp)";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CurrentFloor", currentFloor);
                command.Parameters.AddWithValue("@TargetFloor", targetFloor);
                command.Parameters.AddWithValue("@Inbound", isMoving);
                command.Parameters.AddWithValue("@OperationType", operationType);
                command.Parameters.AddWithValue("@Timestamp", DateTime.Now);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to log operation: {ex.Message}");
                throw;
            }
        }

        // Retrieves all elevator operation logs
        public async Task<DataTable> GetLiftLogsAsync()
        {
            var dataTable = new DataTable();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(); // Async for non-blocking operation

                string query = @"
                    SELECT
                        Id,
                        CurrentFloor,
                        TargetFloor,
                        CASE WHEN Inbound = 1 THEN 'Yes' ELSE 'No' END as IsMoving,
                        OperationType,
                        FORMAT(Timestamp, 'yyyy-MM-dd HH:mm:ss') as Timestamp
                    FROM LiftLogs
                    ORDER BY Timestamp DESC";

                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                adapter.Fill(dataTable); // DataAdapter.Fill is synchronous
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading logs: {ex.Message}");
                throw;
            }

            return dataTable;
        }
    }
}
