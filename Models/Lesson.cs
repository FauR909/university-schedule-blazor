namespace MENM_12_SCHEDULE.Models
{
    public class Lesson
    {
        public string? time { get; set; }

        public string? subject { get; set; } 

        public string? teacher { get; set; }

        public string? location { get; set; }

        public string? type { get; set; }

        public string? weekType { get; set; }
    }

    public class DaySchedule 
    {
        public string? dayName { get; set; }

        public List<Lesson>? lessons { get; set; }
    }

    public class RootSchedule 
    {
        public string? groupName { get; set; }
        public List<DaySchedule>? days { get; set; } 
    }
}
