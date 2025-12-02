namespace Domain.Entities
{
    public class Availability
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
