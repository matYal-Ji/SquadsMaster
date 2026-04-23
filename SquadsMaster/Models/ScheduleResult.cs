namespace SquadsMaster.Models
{
    public class ScheduleResult
    {
        public List<MatchSlot> Slots { get; set; }
        public int UnscheduledCount { get; set; }
        public bool IsTruncated { get; set; }
        public string WarningMessage { get; set; }
    }
}
