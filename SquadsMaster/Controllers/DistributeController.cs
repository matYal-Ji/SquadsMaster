using Microsoft.AspNetCore.Mvc;
using SquadsMaster.Models;

namespace SquadsMaster.Controllers
{
    [ApiController]
    [Route("api/distribute")]
    public class DistributeController : ControllerBase
    {
        [HttpPost]
        public IActionResult Distribute([FromBody] DistributeRequest req)
        {
            if (req.NumberOfTeams <= 0)
                return BadRequest(new { error = "numberOfTeams must be greater than 0." });

            if (req.Participants is null || req.Participants.Count == 0)
                return BadRequest(new { error = "No participants provided." });

            var players = req.Participants
                .Select(p => new ParticipantDto(p, req.Skills))
                .ToList<IPlayer>();

            var lobby = new Lobby(players);
            var teams = lobby.Distribute(req.NumberOfTeams, req.Skills);

            return Ok(teams.Select(t => new
            {
                name = t.Name,
                players = t.Players.Select(p => ((ParticipantDto)p).Raw)
            }));
        }
    }

    public class DistributeRequest
    {
        public List<Dictionary<string, string>> Participants { get; set; } = [];
        public int NumberOfTeams { get; set; }
        public List<string> Skills { get; set; } = [];
    }
}