using Lift_Assignment.Interfaces;
using Lift_Assignment.Models;

namespace Lift_Assignment.States
{
    public class EmergencyState : IElevatorState
    {
        private readonly IStateMachine _stateMachine;
        private readonly ElevatorState _elevatorState;

        public EmergencyState(IStateMachine stateMachine, ElevatorState elevatorState)
        {
            _stateMachine = stateMachine;
            _elevatorState = elevatorState;
        }

        public void EnterState()
        {
            Console.WriteLine("EMERGENCY STATE ACTIVATED - All operations stopped");
            _elevatorState.Status = ElevatorStatus.EmergencyStop;
        }

        public void ExitState()
        {
            Console.WriteLine("Exiting emergency state");
        }

        public void HandleMoveToFloor(int floor)
        {
            Console.WriteLine("Cannot move - emergency stop active");
        }

        public void HandleOpenDoors()
        {
            Console.WriteLine("Cannot open doors - emergency stop active");
        }

        public void HandleCloseDoors()
        {
            Console.WriteLine("Cannot close doors - emergency stop active");
        }

        public void HandleEmergencyStop()
        {
            Console.WriteLine("Emergency stop already active");
        }
    }
}