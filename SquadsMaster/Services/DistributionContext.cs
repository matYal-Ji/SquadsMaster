using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public class DistributionContext
    {
        public int TotalPlayers { get; }
        public int TeamCount { get; }
        public int PlayerQuota { get; }

        // skill → required count per team
        private readonly Dictionary<string, int> _skillQuotas;

        public DistributionContext(LobbyBase lobby, int teamCount)
        {
            TotalPlayers = lobby.Players.Count();
            TeamCount = teamCount;
            PlayerQuota = TotalPlayers / teamCount;

            _skillQuotas = lobby.LobbySkills.Skills
                .ToDictionary(
                    skill => skill,
                    skill => lobby.LobbySkills[skill] / teamCount
                );
        }

        public int SkillQuota(string skill) =>
            _skillQuotas.TryGetValue(skill, out var q) ? q : 0;
    }
}
