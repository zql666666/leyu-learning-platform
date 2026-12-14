using Microsoft.AspNetCore.Mvc;

// 🔧 替换为你项目的实际命名空间（如 HUNNUStudy.Controllers）
namespace LearnSite.Controllers
{
    public class SportController : Controller
    {
        // 🎯 一起运动主页（对应 Views/Sport/Index.cshtml）
        public IActionResult Index()
        {
            return View();
        }

        // 📊 获取运动统计数据（前端AJAX调用）
        [HttpGet]
        public IActionResult GetSportStats()
        {
            //var userName = HttpContext.Session.GetString("Username");
            //if (string.IsNullOrEmpty(userName))
            //    return Json(new { success = false, msg = "请先登录" });

            // 模拟运动统计数据（可替换为数据库查询结果）
            var stats = new
            {
                TodayRunKm = 5.2,          // 今日已跑步里程(km)
                WeekTotalKm = 28.5,        // 本周累积里程(km)
                // 本周每日里程（用于柱状图）
                WeekDailyKm = new[] { 3.0, 4.2, 5.2, 6.8, 2.1, 5.5, 3.8 },
                // 相较上周数据对比
                CompareLastWeek = new
                {
                    SpeedUp = true,    // 速度提升
                    KmDown = false,   // 里程下降（false=上升）
                    StabilityUp = true // 平稳性提升
                },
                // 推荐运动项目
                RecommendItems = new[] { "引体向上", "仰卧起坐", "平板支撑", "慢跑训练" }
            };

            return Json(new { success = true, data = stats });
        }

        // 📝 记录运动（可选，用于用户手动添加运动记录）
        [HttpPost]
        public IActionResult AddSportRecord(string sportType, double km, int duration)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });

            // 可扩展：将运动记录存入数据库
            return Json(new { success = true, msg = $"已记录{sportType}运动，里程{km}km，时长{duration}分钟" });
        }
    }
}