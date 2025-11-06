using Lift_Assignment.Interfaces;
using Lift_Assignment.Models;

namespace Lift_Assignment.States
{
    public class IdleState : IElevatorState
    {
        private readonly IStateMachine _stateMachine;
        private readonly ElevatorState _elevatorState;

        public IdleState(IStateMachine stateMachine, ElevatorState elevatorState)
        {
            _stateMachine = stateMachine;
            _elevatorState = elevatorState;
        }

        public void EnterState()
        {
            Console.WriteLine("Elevator is now idle");
            _elevatorState.Status = ElevatorStatus.Idle;
        }

        public void ExitState()
        {
            Console.WriteLine("Exiting idle state");
        }

        public void HandleMoveToFloor(int floor)
        {
            Console.WriteLine($"Moving from idle to floor {floor}");
            _elevatorState.TargetFloor = floor;
            _stateMachine.ChangeState(new MovingState(_stateMachine, _elevatorState));
        }

        public void HandleOpenDoors()
        {
            Console.WriteLine("Opening doors from idle state");
            _stateMachine.ChangeState(new DoorsOpeningState(_stateMachine, _elevatorState));
        }

        public void HandleCloseDoors()
        {
            Console.WriteLine("Doors already closed in idle state");
        }

        public void HandleEmergencyStop()
        {
            Console.WriteLine("Emergency stop from idle state");
            _stateMachine.ChangeState(new EmergencyState(_stateMachine, _elevatorState));
        }
    }
}