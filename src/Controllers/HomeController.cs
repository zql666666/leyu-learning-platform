using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, HunnuLearningDbContext context) : base(context)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            _logger.LogInformation("访问首页");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public string? CoverImg { get; set; }
    }
}
