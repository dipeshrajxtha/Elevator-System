namespace Lift_Assignment.Models
{
    public enum ElevatorStatus
    {
        Idle,
        Moving,
        DoorsOpening,
        DoorsClosing,
        EmergencyStop
    }

    public class ElevatorState
    {
        public int CurrentFloor { get; set; } = 1;
        public int TargetFloor { get; set; } = 1;
        public ElevatorStatus Status { get; set; } = ElevatorStatus.Idle;
        public bool AreDoorsOpen { get; set; } = false;
        public DateTime LastOperationTime { get; set; } = DateTime.Now;

        // Helper property to check if moving
        public bool IsMoving => Status == ElevatorStatus.Moving;
    }
}