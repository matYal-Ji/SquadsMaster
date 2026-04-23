using Microsoft.AspNetCore.Mvc;
using SquadsMaster.Models;
using SquadsMaster.Services;

namespace SquadsMaster.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    public class ScheduleController : ControllerBase
    {
        [HttpPost]
        public IActionResult Generate([FromBody] ScheduleRequest req)
        {
            if (req.TeamNames.Count < 2)
                return BadRequest(new { error = "At least 2 teams are required." });

            if (req.Games.Count == 0)
                return BadRequest(new { error = "At least 1 game is required." });

            if (req.EndDate < req.StartDate)
                return BadRequest(new { error = "End date must be after start date." });

            if (req.MatchesPerDay < 1)
                return BadRequest(new { error = "matchesPerDay must be at least 1." });

            var scheduler = SchedulerFactory.Create(req.Algorithm);
            var slots = scheduler.Generate(req);

            // Build ScheduleResult with truncation warning
            int totalMatchups = req.Algorithm == ScheduleAlgorithm.RoundRobin
                ? RoundRobinMatchCount(req.TeamNames.Count)
                : KnockoutMatchCount(req.TeamNames.Count);

            var result = new ScheduleResult
            {
                Slots = slots,
                UnscheduledCount = Math.Max(0, totalMatchups - slots.Count),
            };

            if (result.IsTruncated)
                result.WarningMessage =
                    $"{result.UnscheduledCount} match(es) could not be scheduled within the given date range. " +
                    "Consider increasing the date range or matches per day.";

            return Ok(result);
        }

        private static int RoundRobinMatchCount(int n)
        {
            if (n % 2 != 0) n++;
            return (n - 1) * (n / 2);
        }

        private static int KnockoutMatchCount(int n) => n - 1;
    }
}