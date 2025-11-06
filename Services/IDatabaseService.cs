using Lift_Assignment.Models;
using System.Data;

namespace Lift_Assignment.Services
{
    public interface IDatabaseService
    {
        Task<bool> InitializeDatabaseAsync();
        Task LogOperationAsync(int currentFloor, int targetFloor, bool isMoving, string operationType);
        Task<DataTable> GetLiftLogsAsync();
        Task<bool> TestConnectionAsync();
    }
}