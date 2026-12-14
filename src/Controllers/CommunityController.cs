using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class CommunityController : Controller
    {
        private readonly HunnuLearningDbContext _db;
        public CommunityController(HunnuLearningDbContext db) => _db = db;
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts(string filterDate = "", string filterUser = "")
        {
            IQueryable<CommunityPost> postsQuery = _db.CommunityPosts
                .Where(p => p.Type == 0)
                .OrderByDescending(p => p.PublishTime);

            if (!string.IsNullOrEmpty(filterDate) && DateTime.TryParse(filterDate, out var date))
            {
                postsQuery = postsQuery.Where(p => p.PublishTime.Date == date.Date);
            }
            if (!string.IsNullOrEmpty(filterUser))
            {
                postsQuery = postsQuery.Where(p => p.Author.Contains(filterUser));
            }
            var postsWithCommentCount = await postsQuery
                .Select(p => new
                {
                    id = p.Id,
                    type = p.Type,
                    title = p.Title,
                    content = p.Content,
                    author = p.Author,
                    publishTime = p.PublishTime,
                    likeCount = p.LikeCount,
                    commentCount = _db.CommunityPosts.Count(c => c.Type == p.Id)
                })
                .ToListAsync();

            return Json(new { success = true, data = postsWithCommentCount });
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] CommunityPost model)
        {
            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return Json(new { success = false, msg = "请先登录" });

            var post = new CommunityPost
            {
                Type = 0,       
                Title = model.Title,
                Content = model.Content,
                Author = user,
                PublishTime = DateTime.Now,
                LikeCount = 0
            };

            _db.CommunityPosts.Add(post);
            await _db.SaveChangesAsync();
            return Json(new { success = true, msg = "发布成功！" });
        }
        [HttpPost]
        public async Task<IActionResult> LikePost([FromBody] int postId)
        {
            var post = await _db.CommunityPosts.FindAsync(postId);
            if (post == null) return Json(new { success = false });

            post.LikeCount++;
            await _db.SaveChangesAsync();
            return Json(new { success = true, newLikeCount = post.LikeCount });
        }

        [HttpPost]
        public async Task<IActionResult> CommentPost([FromBody] CommentRequest model)
        {
            if (model == null || model.PostId <= 0 || string.IsNullOrWhiteSpace(model.Content))
                return Json(new { success = false, msg = "评论内容不能为空" });

            var user = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(user))
                return Json(new { success = false, msg = "请先登录" });
            var comment = new CommunityPost
            {
                Type = model.PostId,
                Content = model.Content,
                Author = user,
                PublishTime = DateTime.Now,
                LikeCount = 0
            };

            _db.CommunityPosts.Add(comment);
            await _db.SaveChangesAsync();
            return Json(new
            {
                success = true,
                data = new
                {
                    comment = new
                    {
                        id = comment.Id,
                        author = comment.Author,
                        content = comment.Content,
                        publishTime = comment.PublishTime
                    }
                }
            });
        }
        public class CommentRequest
        {
            public int PostId { get; set; }
            public string Content { get; set; } = string.Empty;
        }
        [HttpGet]
        public async Task<IActionResult> GetComments(int postId)
        {
            var comments = await _db.CommunityPosts
                .Where(c => c.Type == postId)
                .OrderBy(c => c.PublishTime)
                .ToListAsync();
            return Json(new { success = true, data = comments });
        }
    }
}