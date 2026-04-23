using Microsoft.AspNetCore.Mvc;
using SquadsMaster.Models;
using SquadsMaster.Services;

[ApiController]
[Route("api/response")]
public class ResponseController(
    ResponseStore store,
    LobbyAliasStore aliasStore,
    ParticipantFileService fileService) : ControllerBase
{
    // POST /api/response/create
    [HttpPost("create")]
    public IActionResult Create([FromBody] CreateLobbyRequest req)
    {
        var bucket = store.Create(req.Fields, req.ExpiresAt);
        var alias = aliasStore.CreateAlias(bucket.Id);
        return Ok(new { id = bucket.Id, alias, expiresAt = bucket.ExpiresAt });
    }

    // POST /api/response/{id}  — participant submits
    [HttpPost("{id}")]
    public IActionResult Submit(string id, [FromBody] Dictionary<string, string> response)
    {
        var bucket = store.GetById(id);
        if (bucket is null)
            return NotFound(new { error = "Session not found or expired." });
        if (bucket.IsExpired)
            return Gone(new { error = "This survey has expired." });

        store.Add(id, response);
        return Ok(new { submitted = true });
    }

    // GET /api/response/{id}  — admin fetches + clears server copy
    [HttpGet("{id}")]
    public IActionResult Fetch(string id)
    {
        var result = store.FetchAndClear(id);
        if (result is null)
            return NotFound(new { error = "Session not found or expired." });

        var (bucket, responses) = result.Value;
        return Ok(new
        {
            id = bucket.Id,
            fields = bucket.Fields,
            responses,                   // snapshot at time of fetch — now cleared from server
            createdAt = bucket.CreatedAt,
            expiresAt = bucket.ExpiresAt,
            status = bucket.Status.ToString()
        });
    }

    // DELETE /api/response/{id}  — admin deletes lobby entirely
    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        aliasStore.RemoveByLobbyId(id);
        store.Delete(id);
        return Ok(new { deleted = true });
    }

    // PATCH /api/response/{id}/renew  — admin renews expiry
    [HttpPatch("{id}/renew")]
    public IActionResult Renew(string id, [FromBody] RenewRequest req)
    {
        if (req.ExpiresAt <= DateTime.UtcNow)
            return BadRequest(new { error = "New expiry must be in the future." });

        if (!store.Renew(id, req.ExpiresAt))
            return NotFound(new { error = "Lobby not found." });

        return Ok(new { renewed = true, expiresAt = req.ExpiresAt });
    }

    // POST /api/response/{id}/upload
    [HttpPost("{id}/upload")]
    public async Task<IActionResult> Upload(string id, IFormFile file)
    {
        var bucket = store.GetById(id);
        if (bucket is null)
            return NotFound(new { error = "Session not found." });
        if (bucket.IsExpired)
            return Gone(new { error = "This survey has expired." });

        List<Dictionary<string, string>> rows;
        try { rows = await fileService.ParseAsync(file, bucket.Fields); }
        catch (NotSupportedException ex) { return BadRequest(new { error = ex.Message }); }

        foreach (var row in rows)
            store.Add(id, row);

        return Ok(new { imported = rows.Count });
    }

    // 410 Gone helper — semantically correct for expired resources
    private ObjectResult Gone(object value) =>
        new ObjectResult(value) { StatusCode = 410 };
}

public class CreateLobbyRequest
{
    public List<ParticipantField> Fields { get; set; } = [];
    public DateTime? ExpiresAt { get; set; }  // null = server default (7 days)
}

public class RenewRequest
{
    public DateTime ExpiresAt { get; set; }
}