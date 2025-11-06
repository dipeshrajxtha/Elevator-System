using Lift_Assignment.Interfaces;
using Lift_Assignment.Models;

namespace Lift_Assignment.States
{
    public class DoorsOpeningState : IElevatorState
    {
        private readonly IStateMachine _stateMachine;
        private readonly ElevatorState _elevatorState;

        public DoorsOpeningState(IStateMachine stateMachine, ElevatorState elevatorState)
        {
            _stateMachine = stateMachine;
            _elevatorState = elevatorState;
        }

        public void EnterState()
        {
            Console.WriteLine("Doors are opening");
            _elevatorState.Status = ElevatorStatus.DoorsOpening;
        }

        public void ExitState()
        {
            Console.WriteLine("Exiting doors opening state");
        }

        public void HandleMoveToFloor(int floor)
        {
            Console.WriteLine("Cannot move while doors are opening");
        }

        public void HandleOpenDoors()
        {
            Console.WriteLine("Doors are already opening");
        }

        public void HandleCloseDoors()
        {
            Console.WriteLine("Interrupting door opening to close doors");
            _stateMachine.ChangeState(new DoorsClosingState(_stateMachine, _elevatorState));
        }

        public void HandleEmergencyStop()
        {
            Console.WriteLine("Emergency stop while doors opening");
            _stateMachine.ChangeState(new EmergencyState(_stateMachine, _elevatorState));
        }
    }
}