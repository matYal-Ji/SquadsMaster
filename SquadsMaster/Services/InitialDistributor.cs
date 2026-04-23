using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public class InitialDistributor
    {
        private readonly DistributionContext _ctx;

        public InitialDistributor(DistributionContext ctx) => _ctx = ctx;

        public void Distribute(IReadOnlyList<IPlayer> players, List<Team> teams)
        {
            foreach (var player in players)
            {
                var team = FindTeamFor(player, teams)
                        ?? TeamWithFewestPlayers(teams);
                team.AddPlayer(player);
            }
        }

        private Team? FindTeamFor(IPlayer player, List<Team> teams)
        {
            foreach (var team in teams)
            {
                if (team.Players.Count() >= _ctx.PlayerQuota) continue;

                bool overflows = team.LobbySkills.Skills.Any(skill =>
                    team.LobbySkills[skill] > _ctx.SkillQuota(skill));

                if (!overflows) return team;
            }
            return null;
        }

        private static Team TeamWithFewestPlayers(List<Team> teams) =>
            teams.MinBy(t => t.Players.Count())!;
    }
}
