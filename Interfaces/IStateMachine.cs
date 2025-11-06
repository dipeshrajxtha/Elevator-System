using Lift_Assignment.States;

namespace Lift_Assignment.Interfaces
{
    public interface IStateMachine
    {
        IElevatorState CurrentState { get; }
        void ChangeState(IElevatorState newState);
        void HandleMoveToFloor(int floor);
        void HandleOpenDoors();
        void HandleCloseDoors();
        void HandleEmergencyStop();
    }
}