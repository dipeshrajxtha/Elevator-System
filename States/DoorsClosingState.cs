using Lift_Assignment.Interfaces;
using Lift_Assignment.Models;

namespace Lift_Assignment.States
{
    public class DoorsClosingState : IElevatorState
    {
        private readonly IStateMachine _stateMachine;
        private readonly ElevatorState _elevatorState;

        public DoorsClosingState(IStateMachine stateMachine, ElevatorState elevatorState)
        {
            _stateMachine = stateMachine;
            _elevatorState = elevatorState;
        }

        public void EnterState()
        {
            Console.WriteLine("Doors are closing");
            _elevatorState.Status = ElevatorStatus.DoorsClosing;
        }

        public void ExitState()
        {
            Console.WriteLine("Exiting doors closing state");
        }

        public void HandleMoveToFloor(int floor)
        {
            Console.WriteLine("Cannot move while doors are closing");
        }

        public void HandleOpenDoors()
        {
            Console.WriteLine("Interrupting door closing to open doors");
            _stateMachine.ChangeState(new DoorsOpeningState(_stateMachine, _elevatorState));
        }

        public void HandleCloseDoors()
        {
            Console.WriteLine("Doors are already closing");
        }

        public void HandleEmergencyStop()
        {
            Console.WriteLine("Emergency stop while doors closing");
            _stateMachine.ChangeState(new EmergencyState(_stateMachine, _elevatorState));
        }
    }
}