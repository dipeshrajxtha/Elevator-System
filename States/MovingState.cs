using Lift_Assignment.Interfaces;
using Lift_Assignment.Models;

namespace Lift_Assignment.States
{
    public class MovingState : IElevatorState
    {
        private readonly IStateMachine _stateMachine;
        private readonly ElevatorState _elevatorState;

        public MovingState(IStateMachine stateMachine, ElevatorState elevatorState)
        {
            _stateMachine = stateMachine;
            _elevatorState = elevatorState;
        }

        public void EnterState()
        {
            Console.WriteLine("Elevator is now moving");
            _elevatorState.Status = ElevatorStatus.Moving;
        }

        public void ExitState()
        {
            Console.WriteLine("Exiting moving state");
        }

        public void HandleMoveToFloor(int floor)
        {
            Console.WriteLine("Already moving, cannot change floor until stopped");
        }

        public void HandleOpenDoors()
        {
            Console.WriteLine("Cannot open doors while moving");
        }

        public void HandleCloseDoors()
        {
            Console.WriteLine("Doors already closed while moving");
        }

        public void HandleEmergencyStop()
        {
            Console.WriteLine("Emergency stop while moving");
            _stateMachine.ChangeState(new EmergencyState(_stateMachine, _elevatorState));
        }
    }
}