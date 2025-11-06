using Lift_Assignment.Interfaces;
using Lift_Assignment.States;
using Lift_Assignment.Models;

namespace Lift_Assignment.Services
{
    public class StateMachineService : IStateMachine
    {
        public IElevatorState CurrentState { get; private set; }
        private readonly ElevatorState _elevatorState;

        public StateMachineService()
        {
            _elevatorState = new ElevatorState();
            CurrentState = new IdleState(this, _elevatorState);
            CurrentState.EnterState();
        }

        public ElevatorState GetCurrentElevatorState() => _elevatorState;

        public void ChangeState(IElevatorState newState)
        {
            CurrentState?.ExitState();
            CurrentState = newState;
            CurrentState.EnterState();
        }

        public void HandleMoveToFloor(int floor)
        {
            CurrentState.HandleMoveToFloor(floor);
        }

        public void HandleOpenDoors()
        {
            CurrentState.HandleOpenDoors();
        }

        public void HandleCloseDoors()
        {
            CurrentState.HandleCloseDoors();
        }

        public void HandleEmergencyStop()
        {
            CurrentState.HandleEmergencyStop();
        }
    }
}