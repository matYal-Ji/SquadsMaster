using SquadsMaster.Services;

namespace SquadsMaster.Models
{
    public class RoundRobinScheduler : IScheduler
    {
        public List<MatchSlot> Generate(ScheduleRequest request)
        {
            var teams = request.TeamNames.ToList();
            if (teams.Count % 2 != 0) teams.Add("BYE");
            int total = teams.Count;

            var matches = new List<(string A, string B, int Round)>();

            for (int round = 0; round < total - 1; round++)
            {
                for (int i = 0; i < total / 2; i++)
                {
                    string a = teams[i], b = teams[total - 1 - i];
                    if (a != "BYE" && b != "BYE")
                        matches.Add((a, b, round + 1));
                }
                var last = teams[total - 1];
                teams.RemoveAt(total - 1);
                teams.Insert(1, last);
            }

            return AssignSlots(matches, request);
        }

        private static List<MatchSlot> AssignSlots(
            List<(string A, string B, int Round)> matches, ScheduleRequest request)
        {
            var slots = new List<MatchSlot>();
            var days = AvailableDays(request.StartDate, request.EndDate);
            int dayIdx = 0, perDay = 0, matchNum = 1, gameIdx = 0;

            foreach (var (a, b, round) in matches)
            {
                if (dayIdx >= days.Count) break;

                slots.Add(new MatchSlot
                {
                    MatchNumber = matchNum++,
                    Game = request.Games[gameIdx % request.Games.Count],
                    TeamA = a,
                    TeamB = b,
                    ScheduledAt = days[dayIdx],
                    Round = round
                });

                gameIdx++;
                if (++perDay >= request.MatchesPerDay) { dayIdx++; perDay = 0; }
            }

            return slots;
        }

        private static List<DateTime> AvailableDays(DateTime start, DateTime end)
        {
            var days = new List<DateTime>();
            for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
                days.Add(d);
            return days;
        }
    }
}