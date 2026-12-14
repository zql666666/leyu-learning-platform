//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.IO;

//namespace LearnHub.Controllers
//{
//    public class NoteController : Controller
//    {
//        private readonly IWebHostEnvironment _webHostEnvironment;
//        private readonly string _noteRootPath;

//        public NoteController(IWebHostEnvironment webHostEnvironment)
//        {
//            _webHostEnvironment = webHostEnvironment;
//            _noteRootPath = Path.Combine(_webHostEnvironment.WebRootPath, "note");
//            if (!Directory.Exists(_noteRootPath))
//                Directory.CreateDirectory(_noteRootPath);
//        }

//        public IActionResult Index() => View();
//        [HttpGet]
//        public IActionResult GetNoteFiles()
//        {
//            var tree = GetDirectoryTree(_noteRootPath, "");
//            return Json(tree);
//        }

//        private List<object> GetDirectoryTree(string dirPath, string relativePath)
//        {
//            var dirInfo = new DirectoryInfo(dirPath);
//            var items = new List<object>();
//            foreach (var subDir in dirInfo.GetDirectories())
//            {
//                if (subDir.Name.StartsWith(".") || subDir.Name == "temp") continue;

//                var subRelativePath = string.IsNullOrEmpty(relativePath)
//                    ? subDir.Name
//                    : $"{relativePath}/{subDir.Name}";

//                items.Add(new
//                {
//                    type = "folder",
//                    name = subDir.Name,
//                    path = subRelativePath,
//                    children = GetDirectoryTree(subDir.FullName, subRelativePath)
//                });
//            }
//            foreach (var file in dirInfo.GetFiles())
//            {
//                var ext = file.Extension.ToLower();
//                if (ext != ".pdf" && ext != ".docx") continue;

//                var fileRelativePath = string.IsNullOrEmpty(relativePath)
//                    ? file.Name
//                    : $"{relativePath}/{file.Name}";

//                items.Add(new
//                {
//                    type = "file",
//                    name = file.Name,
//                    path = fileRelativePath,
//                    fileType = ext == ".pdf" ? "pdf" : "word"
//                });
//            }

//            return items;
//        }
//        [HttpPost]
//        public async Task<IActionResult> UploadNoteFile(IFormFile file, string targetPath = "")
//        {
//            try
//            {
//                if (file == null || file.Length == 0)
//                    return Json(new { success = false, msg = "请选择文件" });

//                var ext = Path.GetExtension(file.FileName).ToLower();
//                if (ext != ".pdf" && ext != ".docx")
//                    return Json(new { success = false, msg = "仅支持 PDF/DOCX 格式" });

//                string saveDir = _noteRootPath;
//                if (!string.IsNullOrEmpty(targetPath))
//                {
//                    var targetDir = targetPath.Replace('/', Path.DirectorySeparatorChar);
//                    saveDir = Path.Combine(_noteRootPath, targetDir);
//                    if (!Directory.Exists(saveDir))
//                        Directory.CreateDirectory(saveDir);
//                }

//                var savePath = Path.Combine(saveDir, file.FileName);
//                var fullSavePath = Path.GetFullPath(savePath);
//                if (!fullSavePath.StartsWith(_noteRootPath))
//                    return Json(new { success = false, msg = "非法路径，禁止上传" });

//                using (var stream = new FileStream(fullSavePath, FileMode.Create))
//                {
//                    await file.CopyToAsync(stream);
//                }

//                return Json(new { success = true, msg = "上传成功" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, msg = "上传失败：" + ex.Message });
//            }
//        }
//        [HttpPost]
//        public IActionResult DeleteNoteFile(string filePath)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(filePath))
//                    return Json(new { success = false, msg = "路径不能为空" });

//                var targetPath = filePath.Replace('/', Path.DirectorySeparatorChar);
//                var fullPath = Path.Combine(_noteRootPath, targetPath);

//                if (!System.IO.File.Exists(fullPath))
//                    return Json(new { success = false, msg = "文件不存在" });

//                System.IO.File.Delete(fullPath);
//                return Json(new { success = true, msg = "删除成功" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, msg = "删除失败：" + ex.Message });
//            }
//        }
//        [HttpPost]
//        public IActionResult CreateFolder(string folderName, string parentPath = "")
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(folderName))
//                    return Json(new { success = false, msg = "文件夹名称不能为空" });

//                string parentDir = _noteRootPath;
//                if (!string.IsNullOrEmpty(parentPath))
//                {
//                    var parent = parentPath.Replace('/', Path.DirectorySeparatorChar);
//                    parentDir = Path.Combine(_noteRootPath, parent);
//                    if (!Directory.Exists(parentDir))
//                        return Json(new { success = false, msg = "父目录不存在" });
//                }

//                var newFolderPath = Path.Combine(parentDir, folderName);
//                if (Directory.Exists(newFolderPath))
//                    return Json(new { success = false, msg = "文件夹已存在" });

//                Directory.CreateDirectory(newFolderPath);
//                return Json(new { success = true, msg = "文件夹创建成功" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, msg = "创建失败：" + ex.Message });
//            }
//        }
//        [HttpPost]
//        public IActionResult DeleteFolder(string folderPath)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(folderPath))
//                    return Json(new { success = false, msg = "文件夹路径不能为空" });
//                if (folderPath == "")
//                    return Json(new { success = false, msg = "禁止删除根目录" });
//                var targetPath = folderPath.Replace('/', Path.DirectorySeparatorChar);
//                var fullFolderPath = Path.Combine(_noteRootPath, targetPath);
//                if (!fullFolderPath.StartsWith(_noteRootPath))
//                    return Json(new { success = false, msg = "非法路径，禁止删除" });
//                if (!Directory.Exists(fullFolderPath))
//                    return Json(new { success = false, msg = "文件夹不存在" });
//                DeleteDirectoryRecursively(fullFolderPath);

//                return Json(new { success = true, msg = "文件夹删除成功（含所有子内容）" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { success = false, msg = "删除失败：" + ex.Message });
//            }
//        }
//        private void DeleteDirectoryRecursively(string dirPath)
//        {
//            var dir = new DirectoryInfo(dirPath);
//            foreach (var file in dir.GetFiles())
//            {
//                file.Delete();
//            }
//            foreach (var subDir in dir.GetDirectories())
//            {
//                DeleteDirectoryRecursively(subDir.FullName);
//            }
//            dir.Delete();
//        }
//    }
//}
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;

namespace LearnHub.Controllers
{
    public class NoteController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _noteRootPath;

        public NoteController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _noteRootPath = Path.Combine(_webHostEnvironment.WebRootPath, "note");
            if (!Directory.Exists(_noteRootPath))
                Directory.CreateDirectory(_noteRootPath);
        }

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult GetNoteFiles()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return Json(new List<object>());

            var tree = GetDirectoryTree(_noteRootPath, "", currentUserId.Value);
            return Json(tree);
        }

        // 核心修改：分隔符从#改为$，解决URL锚点问题
        private List<object> GetDirectoryTree(string dirPath, string relativePath, int currentUserId)
        {
            var dirInfo = new DirectoryInfo(dirPath);
            var items = new List<object>();

            // 处理文件夹（过滤当前用户的$id$文件夹，显示时去掉后缀）
            foreach (var subDir in dirInfo.GetDirectories())
            {
                if (subDir.Name.StartsWith(".") || subDir.Name == "temp") continue;

                // 解析文件夹是否带$id$后缀
                var dirNameWithoutSuffix = subDir.Name;
                if (subDir.Name.Contains("$") && subDir.Name.Count(c => c == '$') >= 2)
                {
                    var parts = subDir.Name.Split('$');
                    if (parts.Length >= 3 && int.TryParse(parts[parts.Length - 2], out int dirUserId))
                    {
                        if (dirUserId != currentUserId) continue; // 只显示自己的文件夹
                        dirNameWithoutSuffix = string.Join("$", parts.Take(parts.Length - 2));
                    }
                }
                else
                {
                    continue; // 不带$id$的文件夹直接过滤
                }

                var subRelativePath = string.IsNullOrEmpty(relativePath)
                    ? subDir.Name
                    : $"{relativePath}/{subDir.Name}";

                items.Add(new
                {
                    type = "folder",
                    name = dirNameWithoutSuffix, // 前端显示干净名称
                    path = subRelativePath, // 真实路径带$id$
                    children = GetDirectoryTree(subDir.FullName, subRelativePath, currentUserId)
                });
            }

            // 处理文件（和之前逻辑一致，分隔符改为$）
            foreach (var file in dirInfo.GetFiles())
            {
                var ext = file.Extension.ToLower();
                if (ext != ".pdf" && ext != ".docx") continue;

                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.Name);
                if (!fileNameWithoutExt.Contains("$") || fileNameWithoutExt.Count(c => c == '$') < 2)
                    continue;

                var parts = fileNameWithoutExt.Split('$');
                if (parts.Length < 3) continue;
                if (!int.TryParse(parts[parts.Length - 2], out int fileUserId))
                    continue;
                if (fileUserId != currentUserId)
                    continue;

                var displayName = string.Join("$", parts.Take(parts.Length - 2)) + ext;
                var fileRelativePath = string.IsNullOrEmpty(relativePath)
                    ? file.Name
                    : $"{relativePath}/{file.Name}";

                items.Add(new
                {
                    type = "file",
                    name = displayName,
                    path = fileRelativePath,
                    fileType = ext == ".pdf" ? "pdf" : "word"
                });
            }

            return items;
        }

        // 上传文件：自动加$用户ID$后缀
        [HttpPost]
        public async Task<IActionResult> UploadNoteFile(IFormFile file, string targetPath = "")
        {
            try
            {
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (!currentUserId.HasValue)
                    return Json(new { success = false, msg = "请先登录" });

                if (file == null || file.Length == 0)
                    return Json(new { success = false, msg = "请选择文件" });

                var ext = Path.GetExtension(file.FileName).ToLower();
                if (ext != ".pdf" && ext != ".docx")
                    return Json(new { success = false, msg = "仅支持 PDF/DOCX 格式" });

                string saveDir = _noteRootPath;
                if (!string.IsNullOrEmpty(targetPath))
                {
                    var targetDir = targetPath.Replace('/', Path.DirectorySeparatorChar);
                    saveDir = Path.Combine(_noteRootPath, targetDir);
                    if (!Directory.Exists(saveDir))
                        Directory.CreateDirectory(saveDir);
                }

                var originalFileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
                var newFileName = $"{originalFileNameWithoutExt}${currentUserId.Value}${ext}";
                var savePath = Path.Combine(saveDir, newFileName);
                var fullSavePath = Path.GetFullPath(savePath);

                if (!fullSavePath.StartsWith(_noteRootPath))
                    return Json(new { success = false, msg = "非法路径" });

                using (var stream = new FileStream(fullSavePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Json(new { success = true, msg = "上传成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = "上传失败：" + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DeleteNoteFile(string filePath)
        {
            try
            {
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (!currentUserId.HasValue)
                    return Json(new { success = false, msg = "请先登录" });

                if (string.IsNullOrEmpty(filePath))
                    return Json(new { success = false, msg = "路径不能为空" });

                var targetPath = filePath.Replace('/', Path.DirectorySeparatorChar);
                var fullPath = Path.Combine(_noteRootPath, targetPath);

                if (!System.IO.File.Exists(fullPath))
                    return Json(new { success = false, msg = "文件不存在" });

                System.IO.File.Delete(fullPath);
                return Json(new { success = true, msg = "删除成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = "删除失败：" + ex.Message });
            }
        }

        // 创建文件夹：自动加$用户ID$后缀
        [HttpPost]
        public IActionResult CreateFolder(string folderName, string parentPath = "")
        {
            try
            {
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (!currentUserId.HasValue)
                    return Json(new { success = false, msg = "请先登录" });

                if (string.IsNullOrEmpty(folderName))
                    return Json(new { success = false, msg = "文件夹名称不能为空" });

                // 自动加$用户ID$后缀
                var newFolderName = $"{folderName}${currentUserId.Value}$";

                string parentDir = _noteRootPath;
                if (!string.IsNullOrEmpty(parentPath))
                {
                    var parent = parentPath.Replace('/', Path.DirectorySeparatorChar);
                    parentDir = Path.Combine(_noteRootPath, parent);
                    if (!Directory.Exists(parentDir))
                        return Json(new { success = false, msg = "父目录不存在" });
                }

                var newFolderPath = Path.Combine(parentDir, newFolderName);
                if (Directory.Exists(newFolderPath))
                    return Json(new { success = false, msg = "文件夹已存在" });

                Directory.CreateDirectory(newFolderPath);
                return Json(new { success = true, msg = "文件夹创建成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = "创建失败：" + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DeleteFolder(string folderPath)
        {
            try
            {
                var currentUserId = HttpContext.Session.GetInt32("UserId");
                if (!currentUserId.HasValue)
                    return Json(new { success = false, msg = "请先登录" });

                if (string.IsNullOrEmpty(folderPath))
                    return Json(new { success = false, msg = "文件夹路径不能为空" });
                if (folderPath == "")
                    return Json(new { success = false, msg = "禁止删除根目录" });

                var targetPath = folderPath.Replace('/', Path.DirectorySeparatorChar);
                var fullFolderPath = Path.Combine(_noteRootPath, targetPath);

                if (!fullFolderPath.StartsWith(_noteRootPath))
                    return Json(new { success = false, msg = "非法路径" });
                if (!Directory.Exists(fullFolderPath))
                    return Json(new { success = false, msg = "文件夹不存在" });

                DeleteDirectoryRecursively(fullFolderPath);
                return Json(new { success = true, msg = "文件夹删除成功" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = "删除失败：" });
            }
        }

        private void DeleteDirectoryRecursively(string dirPath)
        {
            var dir = new DirectoryInfo(dirPath);
            foreach (var file in dir.GetFiles()) file.Delete();
            foreach (var subDir in dir.GetDirectories()) DeleteDirectoryRecursively(subDir.FullName);
            dir.Delete();
        }
    }
}