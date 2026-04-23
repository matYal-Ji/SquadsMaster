using SquadsMaster.Services;
using System.Diagnostics;

namespace SquadsMaster.Models
{
    public class Lobby : LobbyBase
    {
        private List<Team> _teams = [];

        public Lobby(IEnumerable<IPlayer> players) : base(players) { }

        public List<Team> Distribute(int numberOfTeams, List<string> skills = null!)
        {
            if (numberOfTeams <= 0) return _teams;

            Players ??= [];

            _teams = [.. Enumerable.Range(1, numberOfTeams)
                .Select(i => new Team
                {
                    Name = $"Team {i}",
                    LobbySkills = new LobbySkills(skills.ToDictionary(s => s, s => 0))
                })];

            var ctx = new DistributionContext(this, numberOfTeams);
            var players = Players.ToList(); // materialize once

            var sw = Stopwatch.StartNew();
            new InitialDistributor(ctx).Distribute(players, _teams);
            Debug.WriteLine($"Initial distribution: {sw.ElapsedMilliseconds}ms");

            sw.Restart();
            new TeamNormalizer(ctx).Normalize(_teams);
            Debug.WriteLine($"Normalization: {sw.ElapsedMilliseconds}ms");

            return _teams;
        }
    }
}