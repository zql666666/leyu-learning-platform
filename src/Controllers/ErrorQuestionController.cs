using LearnWebsiteHUNNU2024TX.Controllers;
using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LearnWebsiteHUNNU204TX.Controllers
{
    public class ErrorQuestionController : BaseController
    {
        private new readonly HunnuLearningDbContext _context;
        public ErrorQuestionController(HunnuLearningDbContext context) : base(context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            bool isLogin = currentUserId.HasValue;
            List<ErrorQuestion> errorList = new List<ErrorQuestion>();

            if (isLogin)
            {
                errorList = _context.ErrorQuestions
                    .Where(e => e.UserId == currentUserId.Value)
                    .OrderByDescending(e => e.CreatedAt)
                    .AsEnumerable()
                    .GroupBy(q => new { q.Title, q.Category })
                    .Select(g => g.First())
                    .ToList();
            }

            ViewData["IsLogin"] = isLogin;
            ViewData["IsEmpty"] = !errorList.Any();
            return View(errorList);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] long id)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return Json(new { success = false, msg = "请先登录" });

            var errorQuestion = await _context.ErrorQuestions
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == currentUserId.Value);

            if (errorQuestion == null)
                return Json(new { success = false, msg = "错题不存在或无权限" });

            _context.ErrorQuestions.Remove(errorQuestion);
            await _context.SaveChangesAsync();
            return Json(new { success = true, msg = "删除成功！" });
        }

        [HttpPost]
        public async Task<IActionResult> CleanDuplicate()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return Json(new { success = false, msg = "请先登录" });

            var groups = _context.ErrorQuestions
                .Where(x => x.UserId == currentUserId.Value)
                .GroupBy(x => new {
                    Title = x.Title.Trim().Replace("\u200b", "").Replace("\u200c", "").Replace("\u200d", ""),
                    Category = (x.Category ?? "").Trim().Replace("\u200b", "").Replace("\u200c", "").Replace("\u200d", "")
                })
                .Where(g => g.Count() > 1);

            int count = 0;
            foreach (var g in groups)
            {
                var toDel = g.OrderByDescending(x => x.CreatedAt).Skip(1).ToList();
                _context.ErrorQuestions.RemoveRange(toDel);
                count += toDel.Count;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true, msg = $"清理重复 {count} 条" });
        }
    }
}