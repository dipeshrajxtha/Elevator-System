using Lift_Assignment.Models;
using Lift_Assignment.Interfaces;

namespace Lift_Assignment.Services
{
    public interface IElevatorService : IElevatorOperations
    {
        Task InitializeAsync();
        Task LogOperationAsync(string operationType);
        Task<bool> CanPerformOperationAsync();
        ElevatorConfig Config { get; }
    }
}