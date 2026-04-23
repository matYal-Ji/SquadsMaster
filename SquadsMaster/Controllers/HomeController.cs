using Microsoft.AspNetCore.Mvc;

namespace SquadsMaster.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Setup() => View();
        public IActionResult Share() => View();
        public IActionResult Responses() => View();
        public IActionResult Distribute() => View();
        public IActionResult Schedule() => View();
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}