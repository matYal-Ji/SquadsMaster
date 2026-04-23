namespace SquadsMaster.Models
{
    public class MatchSlot
    {
        public int MatchNumber { get; set; }
        public string Game { get; set; } = string.Empty;
        public string TeamA { get; set; } = string.Empty;
        public string TeamB { get; set; } = string.Empty;
        public DateTime ScheduledAt { get; set; }
        public int Round { get; set; }  // knockout: round 1/2/final, round-robin: matchday
    }

    public class ScheduleRequest
    {
        public List<string> TeamNames { get; set; } = [];
        public List<string> Games { get; set; } = [];
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ScheduleAlgorithm Algorithm { get; set; }
        public int MatchesPerDay { get; set; } = 2;  // how many matches to fit per day
    }

    public enum ScheduleAlgorithm { RoundRobin, Knockout }
}
