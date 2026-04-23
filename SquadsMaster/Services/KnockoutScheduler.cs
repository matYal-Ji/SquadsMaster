using SquadsMaster.Services;

namespace SquadsMaster.Models
{
    public class KnockoutScheduler : IScheduler
    {
        public List<MatchSlot> Generate(ScheduleRequest request)
        {
            var bracket = request.TeamNames.ToList();
            int size = NextPowerOfTwo(bracket.Count);
            while (bracket.Count < size) bracket.Add("BYE");

            var matches = new List<(string A, string B, int Round)>();
            var current = bracket.ToList();
            int roundNumber = 1;

            while (current.Count > 1)
            {
                var next = new List<string>();
                for (int i = 0; i < current.Count; i += 2)
                {
                    string a = current[i], b = current[i + 1];
                    if (a == "BYE") { next.Add(b); }
                    else if (b == "BYE") { next.Add(a); }
                    else
                    {
                        matches.Add((a, b, roundNumber));
                        next.Add($"W:{a}/{b}");
                    }
                }
                roundNumber++;
                current = next;
            }

            return AssignSlots(matches, request);
        }

        private static List<MatchSlot> AssignSlots(
            List<(string A, string B, int Round)> matches, ScheduleRequest request)
        {
            var slots = new List<MatchSlot>();
            var days = AvailableDays(request.StartDate, request.EndDate);
            var grouped = matches.GroupBy(m => m.Round).OrderBy(g => g.Key);

            int dayIdx = 0, perDay = 0, matchNum = 1, gameIdx = 0;

            foreach (var roundGroup in grouped)
            {
                // Each knockout round starts on a fresh day
                if (perDay > 0) { dayIdx++; perDay = 0; }

                foreach (var (a, b, round) in roundGroup)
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

        private static int NextPowerOfTwo(int n)
        {
            int p = 1;
            while (p < n) p <<= 1;
            return p;
        }
    }
}