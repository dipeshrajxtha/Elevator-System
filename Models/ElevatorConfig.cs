namespace Lift_Assignment.Models
{
    public class ElevatorConfig
    {
        public int FirstFloorPosition { get; set; } = 326;
        public int SecondFloorPosition { get; set; } = 70;
        public int DoorAnimationSpeed { get; set; } = 5;
        public int ElevatorAnimationSpeed { get; set; } = 5;
        public int DoorWidth { get; set; } = 60;
        public TimeSpan MinOperationInterval { get; set; } = TimeSpan.FromSeconds(1);
    }
}