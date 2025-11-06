using Lift_Assignment.Events;
using Lift_Assignment.Models;

namespace Lift_Assignment.Interfaces
{
    public interface IElevatorOperations
    {
        void MoveToFloor(int floor);
        void OpenDoors();
        void CloseDoors();
        void EmergencyStop();
        ElevatorState GetCurrentState();
        event EventHandler<ElevatorEventArgs> StateChanged;
    }
}