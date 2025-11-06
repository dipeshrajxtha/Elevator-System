namespace Lift_Assignment.States
{
    public interface IElevatorState
    {
        void HandleMoveToFloor(int floor);
        void HandleOpenDoors();
        void HandleCloseDoors();
        void HandleEmergencyStop();
        void EnterState();
        void ExitState();
    }
}