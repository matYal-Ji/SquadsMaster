using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public class TeamNormalizer
    {
        private readonly DistributionContext _ctx;

        public TeamNormalizer(DistributionContext ctx) => _ctx = ctx;

        public void Normalize(List<Team> teams)
        {
            for (int aIdx = 0; aIdx < teams.Count; aIdx++)
            {
                var teamA = teams[aIdx];

                foreach (var skill in teamA.LobbySkills.Skills)
                {
                    if (teamA.LobbySkills[skill] >= _ctx.SkillQuota(skill))
                        continue;

                    TryFillSkillFrom(skill, teamA, aIdx, teams);
                }
            }
        }

        private void TryFillSkillFrom(
            string skill, Team teamA, int aIdx, List<Team> teams)
        {
            for (int bIdx = 0; bIdx < teams.Count; bIdx++)
            {
                if (bIdx == aIdx) continue;

                var teamB = teams[bIdx];
                if (teamB.LobbySkills[skill] <= _ctx.SkillQuota(skill))
                    continue; // teamB has no surplus of this skill

                // Cache as lists so ElementAt doesn't re-enumerate
                var playersA = teamA.Players.ToList();
                var playersB = teamB.Players.ToList();

                foreach (var pA in playersA)
                {
                    if (pA.Skills.Contains(skill)) continue;

                    foreach (var pB in playersB)
                    {
                        if (!pB.Skills.Contains(skill)) continue;

                        if (SwapValidator.CanSwitch(teamA, pA, teamB, pB, _ctx))
                        {
                            teamA.ReplacePlayer(pA, pB);
                            teamB.ReplacePlayer(pB, pA);
                            return; // skill gap filled, move to next skill
                        }
                    }
                }
            }
        }
    }
}
