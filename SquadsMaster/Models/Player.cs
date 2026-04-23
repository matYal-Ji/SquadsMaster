using SquadsMaster.Enum;
using System.Text.Json.Serialization;

namespace SquadsMaster.Models
{
    class Player : IPlayer
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public Gender Gender { get; set; }

        [JsonPropertyName("Phone number")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("Types of games they can participate in")]
        public string Games { get; set; }

        IEnumerable<string> _skills;
        public IEnumerable<string> Skills
        {
            get
            {
                _skills ??= Games.Split(',').Select(item => item.Trim());
                return _skills;
            }
        }
    }
}
