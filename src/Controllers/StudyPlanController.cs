using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class StudyPlanController : Controller
    {
        private readonly HunnuLearningDbContext _context;
        public StudyPlanController(HunnuLearningDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue) return Redirect("/Account/Login");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPlan()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue) return Json(new { success = false });
            var plan = await _context.StudyPlan.FirstOrDefaultAsync(p => p.UserId == currentUserId.Value);
            if (plan == null) return Json(new { success = false });

            return Json(new
            {
                success = true,
                data = new
                {
                    dailyStudyMinutes = plan.DailyStudyMinutes,
                    dailyQuestionCount = plan.DailyQuestionCount
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> SavePlan(int minutes, int count)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue) return Json(new { success = false, msg = "请先登录" });
            var plan = await _context.StudyPlan.FirstOrDefaultAsync(p => p.UserId == currentUserId.Value);
            if (plan == null)
            {
                plan = new StudyPlan { UserId = currentUserId.Value };
                _context.StudyPlan.Add(plan);
            }
            plan.DailyStudyMinutes = minutes;
            plan.DailyQuestionCount = count;
            plan.UpdateTime = DateTime.Now;
            await _context.SaveChangesAsync();

            return Json(new { success = true, msg = "计划保存成功！" });
        }
        [HttpPost]
        public async Task<IActionResult> Clock()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return Json(new { success = false, msg = "请先登录系统" });

            var today = DateTime.Now.Date;
            var temp = await _context.StudyDailyTemp
                .FirstOrDefaultAsync(t => t.UserId == currentUserId.Value && t.Date == today);
            int actualMin = temp?.StudyMinutes ?? 0;
            int actualCount = temp?.QuestionCount ?? 0;

            var plan = await _context.StudyPlan
                .FirstOrDefaultAsync(p => p.UserId == currentUserId.Value);
            if (plan == null)
                return Json(new { success = false, msg = "请先设置学习计划！" });

            int isCompleted = (actualMin >= plan.DailyStudyMinutes && actualCount >= plan.DailyQuestionCount) ? 1 : 0;
            var clock = await _context.StudyClock
                .FirstOrDefaultAsync(c => c.UserId == currentUserId.Value && c.ClockDate == today);

            if (clock == null)
            {
                clock = new StudyClock
                {
                    UserId = currentUserId.Value,
                    ClockDate = today,
                    ActualStudyMinutes = actualMin,
                    ActualQuestionCount = actualCount,
                    IsCompleted = isCompleted,
                    ClockTime = DateTime.Now
                };
                _context.StudyClock.Add(clock);
            }
            else
            {
                clock.ActualStudyMinutes = actualMin;
                clock.ActualQuestionCount = actualCount;
                clock.IsCompleted = isCompleted;
                clock.ClockTime = DateTime.Now;
            }
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                msg = isCompleted == 1
                    ? $"打卡成功！目标完成✅\n学习时长：{actualMin}分钟 | 做题：{actualCount}题"
                    : $"打卡成功！目标未完成❌\n学习时长：{actualMin}分钟 | 做题：{actualCount}题"
            });
        }
        //[HttpPost]
        //public async Task<IActionResult> Clock()
        //{
        //    var currentUserId = HttpContext.Session.GetInt32("UserId");
        //    var loginTimeStr = HttpContext.Session.GetString("LoginTime");
        //    if (!currentUserId.HasValue || string.IsNullOrEmpty(loginTimeStr))
        //        return Json(new { success = false, msg = "请先登录系统" });
        //    DateTime loginTime = DateTime.Parse(loginTimeStr);
        //    DateTime now = DateTime.Now;
        //    int actualMin = (int)(now - loginTime).TotalMinutes;
        //    var today = DateTime.Now.Date;
        //    var temp = await _context.StudyDailyTemp
        //        .FirstOrDefaultAsync(t => t.UserId == currentUserId.Value && t.Date == today);
        //    int actualCount = temp?.QuestionCount ?? 0;
        //    var plan = await _context.StudyPlan
        //        .FirstOrDefaultAsync(p => p.UserId == currentUserId.Value);
        //    if (plan == null)
        //        return Json(new { success = false, msg = "请先设置学习计划！" });
        //    int isCompleted = (actualMin >= plan.DailyStudyMinutes && actualCount >= plan.DailyQuestionCount) ? 1 : 0;
        //    var clock = await _context.StudyClock
        //        .FirstOrDefaultAsync(c => c.UserId == currentUserId.Value && c.ClockDate == today);

        //    if (clock == null)
        //    {
        //        clock = new StudyClock
        //        {
        //            UserId = currentUserId.Value,
        //            ClockDate = today,
        //            ActualStudyMinutes = actualMin,
        //            ActualQuestionCount = actualCount,
        //            IsCompleted = isCompleted,
        //            ClockTime = now
        //        };
        //        _context.StudyClock.Add(clock);
        //    }
        //    else
        //    {
        //        clock.ActualStudyMinutes = actualMin;
        //        clock.ActualQuestionCount = actualCount;
        //        clock.IsCompleted = isCompleted;
        //        clock.ClockTime = now;
        //    }
        //    await _context.SaveChangesAsync();
        //    return Json(new
        //    {
        //        success = true,
        //        msg = isCompleted == 1
        //            ? $"打卡成功！目标完成✅\n登录时长：{actualMin}分钟 | 做题：{actualCount}题"
        //            : $"打卡成功！目标未完成❌\n登录时长：{actualMin}分钟 | 做题：{actualCount}题"
        //    });
        //}

        [HttpGet]
        public async Task<IActionResult> GetClockList()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue) return Json(new { success = false });
            var list = await _context.StudyClock
                .Where(c => c.UserId == currentUserId.Value)
                .OrderByDescending(c => c.ClockDate)
                .Select(c => new
                {
                    clockDate = c.ClockDate,
                    actualStudyMinutes = c.ActualStudyMinutes,
                    actualQuestionCount = c.ActualQuestionCount,
                    isCompleted = c.IsCompleted
                })
                .ToListAsync();

            return Json(new { success = true, data = list });
        }

        [HttpPost]
        public async Task<IActionResult> AddQuestion()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue) return Json(new { success = false, msg = "请先登录" });

            var today = DateTime.Now.Date;
            var temp = await _context.StudyDailyTemp.FirstOrDefaultAsync(t => t.UserId == currentUserId.Value && t.Date == today);
            if (temp == null)
            {
                temp = new StudyDailyTemp { UserId = currentUserId.Value, Date = today, QuestionCount = 1 };
                _context.StudyDailyTemp.Add(temp);
            }
            else
            {
                temp.QuestionCount += 1;
            }
            await _context.SaveChangesAsync();

            HttpContext.Session.SetInt32("TodayQuestionCount", temp.QuestionCount);
            return Json(new { success = true, count = temp.QuestionCount });
        }
        [HttpGet]
        public async Task<IActionResult> GetRealTimeData()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return Json(new { success = true, studyMinutes = 0, questionCount = 0 });
            }

            var today = DateTime.Now.Date;
            var temp = await _context.StudyDailyTemp
                .FirstOrDefaultAsync(t => t.UserId == userId.Value && t.Date == today);

            if (temp == null)
            {
                temp = new StudyDailyTemp { UserId = userId.Value, Date = today, StudyMinutes = 0, QuestionCount = 0 };
                _context.StudyDailyTemp.Add(temp);
                await _context.SaveChangesAsync();
            }
            var loginTimeStr = HttpContext.Session.GetString("LoginTime");
            if (!string.IsNullOrEmpty(loginTimeStr))
            {
                try
                {
                    DateTime lastTime = DateTime.ParseExact(loginTimeStr, "yyyy-MM-dd HH:mm:ss", null);
                    int addMinutes = (int)(DateTime.Now - lastTime).TotalMinutes;
                    if (addMinutes > 0)
                    {
                        temp.StudyMinutes += addMinutes;
                        await _context.SaveChangesAsync();
                        HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                }
                catch { }
            }
            return Json(new
            {
                success = true,
                studyMinutes = temp.StudyMinutes,
                questionCount = temp.QuestionCount
            });
        }
        //[HttpGet]
        //public async Task<IActionResult> GetRealTimeData()
        //{
        //    var currentUserId = HttpContext.Session.GetInt32("UserId");
        //    if (!currentUserId.HasValue) return Json(new { success = false });

        //    var today = DateTime.Now.Date;
        //    var temp = await _context.StudyDailyTemp.FirstOrDefaultAsync(t => t.UserId == currentUserId.Value && t.Date == today);
        //    if (temp == null)
        //    {
        //        return Json(new { success = true, studyMinutes = 0, questionCount = 0 });
        //    }

        //    var elapsed = (int)(DateTime.Now - temp.LastLoginTime).TotalMinutes;
        //    var totalMinutes = temp.StudyMinutes + elapsed;

        //    temp.LastLoginTime = DateTime.Now;
        //    temp.StudyMinutes = totalMinutes;
        //    await _context.SaveChangesAsync();

        //    HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        //    HttpContext.Session.SetInt32("TodayQuestionCount", temp.QuestionCount);

        //    return Json(new
        //    {
        //        success = true,
        //        studyMinutes = totalMinutes,
        //        questionCount = temp.QuestionCount
        //    });
        //}
        [HttpGet]
        public async Task<IActionResult> GetDailyQuestionStats(string date)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user == null)
                return Json(new { success = false, msg = "用户不存在" });
            if (!DateTime.TryParse(date, out var targetDate))
                return Json(new { success = false, msg = "日期格式错误" });
            var stats = await _context.QuestionStatistics
                .Where(s => s.UserId == user.Id && s.Date == targetDate.Date)
                .ToListAsync();

            if (!stats.Any())
                return Json(new { success = true, data = new List<object>() });
            var result = stats.Select(s => new
            {
                Category = s.Category,    
                Total = s.TotalQuestions,   
                Correct = s.CorrectCount, 
                Wrong = s.WrongCount,      
                ErrorRate = s.TotalQuestions > 0
                    ? Math.Round((double)s.WrongCount / s.TotalQuestions * 100, 2)
                    : 0                 
            }).ToList();

            return Json(new { success = true, data = result });
        }
        public class PredictResult
        {
            public int predict_num { get; set; }
        }
        [HttpGet]
        public async Task<IActionResult> PredictCategoryQuestions(string category)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user == null)
                return Json(new { success = false });
            var history = await _context.QuestionStatistics
                .Where(s => s.UserId == user.Id && s.Category == category)
                .OrderBy(s => s.Date)
                .Select(s => new
                {
                    total = s.TotalQuestions,
                    correct = s.CorrectCount,
                    wrong = s.WrongCount,
                    accuracy = s.TotalQuestions > 0 ? Math.Round((double)s.CorrectCount / s.TotalQuestions, 2) : 0
                })
                .ToListAsync();
            using var client = new HttpClient();
            var response = await client.PostAsJsonAsync("http://localhost:5006/predict", new { history = history });
            var result = await response.Content.ReadFromJsonAsync<PredictResult>();

            return Json(new { success = true, category = category, predict = result.predict_num });
        }
        [HttpGet]
        public async Task<IActionResult> GetUserCategories()
        {
            var userName = HttpContext.Session.GetString("Username");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user == null) return Json(new { success = false });

            var categories = await _context.QuestionStatistics
                .Where(s => s.UserId == user.Id)
                .Select(s => s.Category)
                .Distinct()
                .ToListAsync();

            return Json(new { success = true, data = categories });
        }
    }
}