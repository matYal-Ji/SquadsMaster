using SquadsMaster.Models;

namespace SquadsMaster.Services
{
    public static class SwapValidator
    {
        public static bool CanSwitch(
            Team teamA, IPlayer playerA,
            Team teamB, IPlayer playerB,
            DistributionContext ctx)
        {
            return CanRemove(teamA, playerA, playerB, ctx)
                && CanRemove(teamB, playerB, playerA, ctx);
        }

        private static bool CanRemove(
            Team team, IPlayer leaving, IPlayer arriving,
            DistributionContext ctx)
        {
            foreach (var skill in leaving.Skills)
            {
                if (arriving.Skills.Contains(skill)) continue;
                if (!team.LobbySkills.Skills.Contains(skill)) continue;
                if (team.LobbySkills[skill] - 1 < ctx.SkillQuota(skill))
                    return false;
            }
            return true;
        }
    }
}
