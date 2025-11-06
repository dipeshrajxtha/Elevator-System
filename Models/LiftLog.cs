namespace Lift_Assignment.Models
{
    public class LiftLog
    {
        public int Id { get; set; }
        public int CurrentFloor { get; set; }
        public int TargetFloor { get; set; }
        public bool IsMoving { get; set; }
        public string OperationType { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}