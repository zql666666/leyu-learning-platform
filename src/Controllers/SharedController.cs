using Microsoft.AspNetCore.Mvc;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class SharedController : Controller
    {
        public IActionResult MusicPlayer()
        {
            return View();
        }
    }
}