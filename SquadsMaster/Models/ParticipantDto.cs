using SquadsMaster.Enum;

namespace SquadsMaster.Models
{
    /// <summary>
    /// Adapts a flat survey response dictionary to the IPlayer interface
    /// expected by Lobby.Distribute(). Skills are derived from whichever
    /// keys the admin chose as distribution categories.
    /// </summary>
    public class ParticipantDto : IPlayer
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public Gender Gender { get; set; }

        // Raw survey data — kept for serialising results back to the browser
        public Dictionary<string, string> Raw { get; }

        private readonly IEnumerable<string> _skills;
        public IEnumerable<string> Skills => _skills;

        public ParticipantDto(Dictionary<string, string> raw, List<string> skillKeys)
        {
            Raw = raw;

            Name = raw.TryGetValue("name", out var n) ? n : string.Empty;

            if (raw.TryGetValue("age", out var ageStr) && int.TryParse(ageStr, out var age))
                Age = age;

            if (raw.TryGetValue("gender", out var genderStr))
                Gender = genderStr.ToLower() switch
                {
                    "female" => Gender.Female,
                    _ => Gender.Male
                };

            // Skills = all values from the chosen skill keys, split by comma
            // e.g. sport_preference = "Badminton,Chess" → ["Badminton", "Chess"]
            _skills = skillKeys
                .Where(raw.ContainsKey)
                .SelectMany(k => raw[k].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                .Distinct()
                .ToList();
        }
    }
}