using Microsoft.AspNetCore.Mvc;
using SquadsMaster.Services;

public class ParticipantController(
    ResponseStore store,
    LobbyAliasStore aliasStore) : Controller
{
    [Route("join/{alias}")]
    public IActionResult Join(string alias)
    {
        var id = aliasStore.Resolve(alias);
        if (id is null) return View("NotFound");

        var bucket = store.GetById(id);
        if (bucket is null) return View("NotFound");
        if (bucket.IsExpired) return View("Expired");

        return View(bucket);
    }
}