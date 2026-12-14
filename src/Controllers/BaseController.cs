using LearnWebsiteHUNNU2024TX.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class BaseController : Controller
    {
        protected readonly HunnuLearningDbContext _context;

        public BaseController(HunnuLearningDbContext context)
        {
            _context = context;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            try
            {
                var loginUsername = HttpContext.Session.GetString("Username");
                if (!string.IsNullOrEmpty(loginUsername))
                {
                    var user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Username == loginUsername)
                        .ConfigureAwait(false);

                    if (user != null)
                    {
                        ViewBag.UserName = user.Username;
                        ViewBag.AvatarUrl = user.AvatarUrl;
                    }
                    else
                    {
                        ViewBag.UserName = "游客";
                        ViewBag.AvatarUrl = "/images/0.png";
                    }
                }
                else
                {
                    ViewBag.UserName = "游客";
                    ViewBag.AvatarUrl = "/images/0.png";
                }
            }
            catch
            {
                ViewBag.UserName = "游客";
                ViewBag.AvatarUrl = "/images/0.png";
            }

            await next();
        }
    }
}