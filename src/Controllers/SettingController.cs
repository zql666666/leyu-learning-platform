using LearnWebsiteHUNNU2024TX.Data;
using LearnWebsiteHUNNU2024TX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace LearnWebsiteHUNNU2024TX.Controllers
{
    public class SettingController : Controller
    {
        private readonly HunnuLearningDbContext _db;
        public SettingController(HunnuLearningDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetUserSettings()
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            var setting = await _db.UserSettings.FirstOrDefaultAsync(u => u.Username == userName);
            if (setting == null)
            {
                setting = new UserSettings
                {
                    Username = userName,
                    ReminderTime = new TimeSpan(22, 0, 0),
                    NavBarConfig = "11111111"
                };
                _db.UserSettings.Add(setting);
                await _db.SaveChangesAsync();
            }
            string reminderTimeStr = setting.ReminderTime.ToString(@"hh\:mm");
            if (string.IsNullOrEmpty(reminderTimeStr))
                reminderTimeStr = "22:00";
            var config = setting.NavBarConfig.PadRight(8, '1').Substring(0, 8);
            var navItems = new Dictionary<string, bool>
            {
                { "首页", config[0] == '1' },
                { "刷题专区", config[1] == '1' },
                { "学习笔记", config[2] == '1' },
                { "错题汇总", config[3] == '1' },
                //{ "一起自习", config[4] == '1' },
                { "学习计划", config[4] == '1' },
                //{ "一起运动", config[5] == '1' },
                { "用户社区", config[5] == '1' },
                { "设置", config[6] == '1' }
            };
            var data = new
            {
                NavBarItems = navItems,
                NightMode = setting.NightMode == 1,
                ClockInReminder = setting.ReminderSwitch == 1,
                ReminderTime = reminderTimeStr,
                QuestionOrder = setting.QuestionOrder == 0 ? "sequence" : "random",
                MusicPath = setting.MusicPath
            };

            return Json(new { success = true, data });
        }
        [HttpPost]
        public async Task<IActionResult> SaveSettings([FromBody] SaveSettingsRequest request)
        {
            try
            {
                var userName = HttpContext.Session.GetString("Username");
                if (string.IsNullOrEmpty(userName))
                    return Json(new { success = false, msg = "请先登录" });

                var setting = await _db.UserSettings.FirstOrDefaultAsync(u => u.Username == userName);
                if (setting == null)
                {
                    setting = new UserSettings { Username = userName, NavBarConfig = "11111111" };
                    _db.UserSettings.Add(setting);
                }
                setting.NightMode = request.NightMode ? 1 : 0;
                setting.ReminderSwitch = request.ClockInReminder ? 1 : 0;
                TimeSpan.TryParse(request.ReminderTime, out var time);
                setting.ReminderTime = time == TimeSpan.Zero ? new TimeSpan(22, 0, 0) : time;
                setting.QuestionOrder = request.QuestionOrder == "sequence" ? 0 : 1;
                var navItems = request.NavBarItems ?? new Dictionary<string, bool>();
                var navConfig = new List<char>
                {
                    GetNavBit(navItems, "首页"),
                    GetNavBit(navItems, "刷题专区"),
                    GetNavBit(navItems, "学习笔记"),
                    GetNavBit(navItems, "错题汇总"),
                    //GetNavBit(navItems, "一起自习"),
                    GetNavBit(navItems, "学习计划"),
                    //GetNavBit(navItems, "一起运动"),
                    GetNavBit(navItems, "用户社区"),
                    //GetNavBit(navItems, "设置")
                };

                var configStr = new string(navConfig.ToArray());
                if (setting.NavBarConfig != configStr)
                {
                    setting.NavBarConfig = configStr;
                    _db.Entry(setting).Property(s => s.NavBarConfig).IsModified = true;
                }

                await _db.SaveChangesAsync();
                HttpContext.Session.SetInt32("NightMode", setting.NightMode);
                return Json(new { success = true, msg = "保存成功！已同步到数据库" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = $"保存失败：{ex.Message}" });
            }
        }
        private char GetNavBit(Dictionary<string, bool> navItems, string key)
        {
            return navItems.TryGetValue(key, out bool isChecked) ? (isChecked ? '1' : '0') : '1';
        }
        public class SaveSettingsRequest
        {
            public bool NightMode { get; set; }
            public bool ClockInReminder { get; set; }
            public string ReminderTime { get; set; } = string.Empty;
            public string QuestionOrder { get; set; } = string.Empty;
            public Dictionary<string, bool> NavBarItems { get; set; } = new();
        }
        public async Task<IActionResult> ImportBackgroundMusic(IFormFile file)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });

            if (file == null || file.Length == 0)
                return Json(new { success = false, msg = "请选择音频文件" });
            var allowedExts = new[] { ".mp3", ".wav", ".ogg" };
            var fileExt = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExts.Contains(fileExt))
                return Json(new { success = false, msg = "仅支持 MP3/WAV/OGG 格式" });
            var fileName = $"music_{userName}_{DateTime.Now:yyyyMMddHHmmss}{fileExt}";
            var savePath = Path.Combine("wwwroot/music/user", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var musicPath = $"/music/user/{fileName}";
            var setting = await _db.UserSettings.FirstOrDefaultAsync(u => u.Username == userName);
            if (setting != null)
            {
                setting.MusicPath = musicPath;
                await _db.SaveChangesAsync();
            }
            return Json(new { success = true, msg = "背景音乐替换成功！刷新页面生效", path = musicPath });
        }
        [HttpGet]
        public async Task<IActionResult> GetUserInfo()
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user == null) return Json(new { success = false, msg = "用户不存在" });

            return Json(new
            {
                success = true,
                data = new { username = user.Username, avatar = user.AvatarUrl ?? "/images/0.png" }
            });
        }

        [HttpPost]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            if (file == null || file.Length == 0)
        return Json(new { success = false, msg = "请选择图片" });

            var exts = new[] { ".png", ".jpg", ".jpeg", ".gif" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!exts.Contains(ext))
                return Json(new { success = false, msg = "仅支持图片格式" });

            var fileName = $"avatar_{userName}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
            var path = Path.Combine("wwwroot/images", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            using (var stream = new FileStream(path, FileMode.Create))
                await file.CopyToAsync(stream);
            var avatarUrl = $"/images/{fileName}";
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user != null)
            {
                user.AvatarUrl = avatarUrl;
                await _db.SaveChangesAsync();
                HttpContext.Session.SetString("AvatarUrl", avatarUrl);
            }

            return Json(new { success = true, msg = "头像上传成功", url = avatarUrl });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUserInfo([FromBody] UpdateUserRequest req)
        {
            var userName = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(userName))
                return Json(new { success = false, msg = "请先登录" });
            if (string.IsNullOrEmpty(req.OldPassword))
                return Json(new { success = false, msg = "请输入原密码验证身份" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if (user == null) return Json(new { success = false, msg = "用户不存在" });
            if (user.Password != req.OldPassword)
                return Json(new { success = false, msg = "原密码错误，无法修改" });
            if (!string.IsNullOrEmpty(req.NewUsername) && req.NewUsername != user.Username)
            {
                var exists = await _db.Users.AnyAsync(u => u.Username == req.NewUsername);
                if (exists) return Json(new { success = false, msg = "用户名已被使用" });
                user.Username = req.NewUsername;
                HttpContext.Session.SetString("Username", req.NewUsername);
            }
            if (!string.IsNullOrEmpty(req.NewPassword))
                user.Password = YOUR_PASSWORD;

            await _db.SaveChangesAsync();
            return Json(new { success = true, msg = "个人信息保存成功！" });
        }

        public class UpdateUserRequest
        {
            public string OldPassword { get; set; } = string.Empty;
            public string NewUsername { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }
    }
}