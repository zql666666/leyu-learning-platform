using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class QuestionController : BaseController
    {
        private readonly IMemoryCache _cache;
        public QuestionController(HunnuLearningDbContext context, IMemoryCache cache) : base(context)
        {
            _cache = cache;
        }

        public IActionResult Index()
        {
            try
            {
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                Console.WriteLine(currentUserId);
                const int publicUserId = 5;
                string cacheKey = $"QuestionTree_{currentUserId}";
                if (_cache.TryGetValue(cacheKey, out TreeNode cachedTree))
                {
                    return View(cachedTree);
                }
                var allQuestions = _context.Questions
                    .AsNoTracking()
                    .Where(q => q.UserId == currentUserId || q.UserId == publicUserId)
                    .ToList();

                var rootNode = new TreeNode();

                foreach (var question in allQuestions)
                {
                    if (string.IsNullOrWhiteSpace(question.Category)) continue;
                    var levels = question.Category.Split('|', System.StringSplitOptions.RemoveEmptyEntries);
                    if (levels.Length == 0) continue;

                    var currentNode = rootNode;
                    foreach (var level in levels)
                    {
                        var levelName = level.Trim();
                        if (!currentNode.Children.ContainsKey(levelName))
                        {
                            currentNode.Children[levelName] = new TreeNode { Name = levelName };
                        }
                        currentNode = currentNode.Children[levelName];
                    }
                    currentNode.Questions.Add(question);
                }
                _cache.Set(cacheKey, rootNode, TimeSpan.FromMinutes(10));
                return View(rootNode);
            }
            catch
            {
                return View(new TreeNode());
            }
        }

        [HttpPost]
        public IActionResult LogConsole([FromBody] object logMsg)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(logMsg.ToString());
            Console.WriteLine("=====================================\n");
            return Ok();
        }

        [HttpPost]
        public IActionResult AddQuestions([FromBody] List<Question> questions)
        {
            try
            {
                if (questions == null || questions.Count == 0)
                    return Json(new { success = false, msg = "无数据" });
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (currentUserId == null)
                {
                    return Json(new { success = false, msg = "请登入" });
                }
                foreach (var q in questions)
                {
                    q.UserId = currentUserId.Value;
                }
                _context.Questions.AddRange(questions);
                _context.SaveChanges();
                var cacheKey = $"QuestionTree_{currentUserId}";
                _cache.Remove(cacheKey);
                return Json(new { success = true, msg = "导入成功" });
            }
            catch
            {
                return Json(new { success = false, msg = "导入失败" });
            }
        }

        [HttpPost]
        public IActionResult AddQuestionsSafe([FromBody] FileContentModel model)
        {
            try
            {
                var lines = model.content.Split('\n').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                var questions = new List<Question>();
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (currentUserId == null)
                {
                    return Json(new { success = false, msg = "请登入" });
                }
                foreach (var line in lines)
                {
                    questions.Add(new Question
                    {
                        Title = line.Trim(),
                        Category = "默认分类",
                        UserId = currentUserId.Value
                    });
                }
                _context.Questions.AddRange(questions);
                _context.SaveChanges();

                return Json(new { success = true, msg = "文件读取成功，已导入数据库！" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public class FileContentModel
        {
            public string? content { get; set; }
        }

        [HttpPost]
        public IActionResult DeleteQuestions([FromBody] DeleteCategoryModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.category))
                    return Json(new { success = false, msg = "分类不能为空" });
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                const int publicUserId = 5;
                var questions = _context.Questions
                    .Where(q => q.Category == model.category && (q.UserId == currentUserId || q.UserId == publicUserId))
                    .ToList();

                if (questions.Count == 0)
                    return Json(new { success = false, msg = "该分类下没有题目" });

                _context.Questions.RemoveRange(questions);
                _context.SaveChanges();
                var cacheKey = $"QuestionTree_{currentUserId}";
                _cache.Remove(cacheKey);
                return Json(new { success = true, msg = "删除成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = ex.Message });
            }
        }

        public class DeleteCategoryModel
        {
            public string? category { get; set; }
        }

        public class FinalSubmitModel
        {
            public string? Title { get; set; }
            public string? Answer { get; set; }
            public string? userAnswer { get; set; }
            public string? Analysis { get; set; }
            public string? Type { get; set; }
            public string? Category { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitAnswer([FromBody] FinalSubmitModel model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, msg = "参数不能为空" });
                if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.userAnswer))
                    return Json(new { success = false, msg = "题目/答案不能为空" });
                bool isCorrect = string.Equals(
                    model.Answer?.Trim() ?? "",
                    model.userAnswer?.Trim() ?? "",
                    StringComparison.OrdinalIgnoreCase
                );
                var userName = HttpContext.Session.GetString("Username");
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId.HasValue && !string.IsNullOrEmpty(model.Category))
                {
                    await UpdateUserStatistic(userId.Value, model.Category, isCorrect);
                }
                if (!isCorrect && !string.IsNullOrEmpty(userName) && userId.HasValue)
                {
                    bool isExists = await _context.ErrorQuestions
                        .AnyAsync(e =>
                            e.UserId == userId.Value &&
                            e.Title.Trim() == model.Title.Trim()
                        );

                    if (!isExists)
                    {
                        var errorQuestion = new ErrorQuestion
                        {
                            Title = CleanString(model.Title.Trim()),
                            Answer = CleanString(model.Answer.Trim()),
                            Analysis = CleanString(model.Analysis ?? ""),
                            Type = CleanString(model.Type ?? ""),
                            Category = CleanString(model.Category ?? ""),
                            ImagePath = "",
                            AudioPath = "",
                            UserId = userId.Value,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };

                        _context.ErrorQuestions.Add(errorQuestion);
                        await _context.SaveChangesAsync();
                    }
                }
                return Json(new
                {
                    success = true,
                    isCorrect,
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = "操作失败：" + ex.Message });
            }
        }
        private string CleanString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";
            input = input.Replace("\r\n", "<br>")
                         .Replace("\n", "<br>")
                         .Replace("\r", "<br>");
            input = input.Replace("'", "’")
                         .Replace("\"", "”");
            return input.Trim();
        }
        private async Task UpdateUserStatistic(int userId, string category, bool isCorrect)
        {
            var today = DateTime.Now.Date;
            var stat = await _context.QuestionStatistics
           .FirstOrDefaultAsync(s =>
               s.UserId == userId &&
               s.Category == category &&
               s.Date == today);
            Console.WriteLine(today);
            if (stat == null)
            {
                Console.WriteLine(stat);
                stat = new QuestionStatistic
                {
                    UserId = userId,
                    Category = category,
                    TotalQuestions = 1,
                    CorrectCount = isCorrect ? 1 : 0,
                    WrongCount = isCorrect ? 0 : 1,
                    UpdateTime = DateTime.Now,
                    Date = today
                };
                _context.QuestionStatistics.Add(stat);
            }
            else
            {
                stat.TotalQuestions++;
                if (isCorrect) stat.CorrectCount++;
                else stat.WrongCount++;
                stat.UpdateTime = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }

        [HttpGet]
        public async Task<IActionResult> GetUserStatistic()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return Json(new { success = false, data = new List<object>() });

            var list = await _context.QuestionStatistics
                .Where(s => s.UserId == userId.Value)
                .OrderByDescending(s => s.UpdateTime)
                .Select(s => new
                {
                    s.Category,
                    s.TotalQuestions,
                    s.CorrectCount,
                    s.WrongCount,
                    Accuracy = s.TotalQuestions == 0 ? "0%" : $"{(s.CorrectCount * 100.0 / s.TotalQuestions):F1}%"
                })
                .ToListAsync();

            return Json(new { success = true, data = list });
        }
    }
}