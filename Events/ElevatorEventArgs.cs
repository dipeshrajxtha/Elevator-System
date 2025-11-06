namespace Lift_Assignment.Events
{
    public class ElevatorEventArgs : EventArgs
    {
        public string OperationType { get; }
        public int CurrentFloor { get; }
        public int TargetFloor { get; }
        public string State { get; }

        public ElevatorEventArgs(string operationType, int currentFloor, int targetFloor, string state)
        {
            OperationType = operationType;
            CurrentFloor = currentFloor;
            TargetFloor = targetFloor;
            State = state;
        }
    }
}