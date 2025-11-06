using Lift_Assignment.Models;
using Lift_Assignment.Interfaces;
using Lift_Assignment.Services;
using Lift_Assignment.Events;

namespace Lift_Assignment.Services
{
    public class ElevatorService : IElevatorService
    {
        private readonly IStateMachine _stateMachine;
        private readonly IDatabaseService _databaseService;
        private readonly ElevatorState _state;
        private DateTime _lastOperationTime = DateTime.Now;

        public ElevatorConfig Config { get; } = new ElevatorConfig();

        public event EventHandler<ElevatorEventArgs>? StateChanged;

        public ElevatorService(IStateMachine stateMachine, IDatabaseService databaseService)
        {
            _stateMachine = stateMachine;
            _databaseService = databaseService;
            _state = ((StateMachineService)stateMachine).GetCurrentElevatorState();
        }

        public async Task InitializeAsync()
        {
            await _databaseService.InitializeDatabaseAsync();
        }

        public void MoveToFloor(int floor)
        {
            if (floor < 1 || floor > 2) return;

            _state.TargetFloor = floor;
            _stateMachine.HandleMoveToFloor(floor);
            OnStateChanged("MoveToFloor");
        }

        public void OpenDoors()
        {
            _stateMachine.HandleOpenDoors();
            OnStateChanged("OpenDoors");
        }

        public void CloseDoors()
        {
            _stateMachine.HandleCloseDoors();
            OnStateChanged("CloseDoors");
        }

        public void EmergencyStop()
        {
            _stateMachine.HandleEmergencyStop();
            OnStateChanged("EmergencyStop");
        }

        public ElevatorState GetCurrentState() => _state;

        public async Task<bool> CanPerformOperationAsync()
        {
            if (DateTime.Now - _lastOperationTime < Config.MinOperationInterval)
                return false;

            _lastOperationTime = DateTime.Now;
            return true;
        }

        public async Task LogOperationAsync(string operationType)
        {
            // Use the actual moving state from the elevator state
            bool isMoving = _state.IsMoving;

            await _databaseService.LogOperationAsync(
                _state.CurrentFloor,
                _state.TargetFloor,
                isMoving,  // This now reflects the actual moving state
                operationType
            );
        }

        protected virtual void OnStateChanged(string operationType)
        {
            StateChanged?.Invoke(this, new ElevatorEventArgs(
                operationType,
                _state.CurrentFloor,
                _state.TargetFloor,
                _state.Status.ToString()
            ));
        }
    }
}