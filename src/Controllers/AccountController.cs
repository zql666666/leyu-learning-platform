using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController(HunnuLearningDbContext context) : base(context) { }
        public IActionResult Login()
        {
            return View("~/Views/Account/Login.cshtml");
        }
        //[HttpPost]
        //public async Task<IActionResult> Login(string username, string password)
        //{
        //    var user = await _context.Users
        //        .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

        //    if (user != null)
        //    {
        //        HttpContext.Session.SetString("Username", user.Username ?? string.Empty);
        //        var today = DateTime.Now.Date;
        //        var temp = await _context.StudyDailyTemp.FirstOrDefaultAsync(t => t.Username == user.Username && t.Date == today);
        //        if (temp == null)
        //        {
        //            temp = new StudyDailyTemp { Username = user.Username ?? string.Empty, Date = today };
        //            _context.StudyDailyTemp.Add(temp);
        //        }
        //        else
        //        {
        //            temp.StudyMinutes += (int)(DateTime.Now - temp.LastLoginTime).TotalMinutes;
        //            temp.LastLoginTime = DateTime.Now;
        //        }
        //        await _context.SaveChangesAsync();
        //        HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        //        HttpContext.Session.SetInt32("TodayQuestionCount", 0);
        //        return RedirectToAction("Index", "Home");
        //    }

        //    ViewBag.Error = "账号或密码错误";
        //    return View();
        //}
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("Username", user.Username ?? string.Empty);
                HttpContext.Session.SetString("AvatarUrl", user.AvatarUrl ?? "/images/0.png");
                var today = DateTime.Now.Date;
                var temp = await _context.StudyDailyTemp.FirstOrDefaultAsync(t => t.Username == user.Username && t.Date == today);
                if (temp == null)
                {
                    temp = new StudyDailyTemp { Username = user.Username ?? string.Empty, Date = today };
                    _context.StudyDailyTemp.Add(temp);
                }
                else
                {
                    temp.StudyMinutes += (int)(DateTime.Now - temp.LastLoginTime).TotalMinutes;
                    temp.LastLoginTime = DateTime.Now;
                }
                await _context.SaveChangesAsync();

                HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                HttpContext.Session.SetInt32("TodayQuestionCount", temp.QuestionCount);
                HttpContext.Session.SetInt32("UserId", user.Id);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "账号或密码错误";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            bool exists = await _context.Users.AnyAsync(u => u.Username == user.Username);
            if (exists)
            {
                ViewBag.Error = "账号已存在";
                return View("Login");
            }

            user.AvatarUrl = "/images/0.png";
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("Login");
        }
        public async Task<JsonResult> CheckUsername(string username)
        {
            bool exists = await _context.Users.AnyAsync(u => u.Username == username);
            return Json(new { exists });
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}