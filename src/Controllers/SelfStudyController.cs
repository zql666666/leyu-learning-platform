using Microsoft.AspNetCore.Mvc;
namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class SelfStudyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult StartStudy(string mode)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            return Json(new { success = true, msg = $"已启动【{mode}】自习模式" });
        }
        [HttpPost]
        public IActionResult EndStudy(int duration)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            return Json(new { success = true, msg = $"自习结束，本次时长：{duration}分钟" });
        }
        [HttpGet]
        public IActionResult GetStudyStats()
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            var stats = new
            {
                TotalHours = 48.5,  
                ContinuousDays = 8,  
                TodayDuration = 3.2 
            };

            return Json(new { success = true, data = stats });
        }
    }
}