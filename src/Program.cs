using LearnWebsiteHUNNU2024TX.Data;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ExceptionServices;
AppDomain.CurrentDomain.UnhandledException += (s, e) =>
{
    Console.WriteLine($"[致命错误] {e.ExceptionObject}");
};

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
    {
        options.ValueLengthLimit = int.MaxValue;
        options.MultipartBodyLengthLimit = int.MaxValue;
    });
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(300);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });
    builder.WebHost.UseUrls("http://0.0.0.0:5000");
    builder.Services.AddHttpClient();
    builder.Services.AddControllersWithViews();
    builder.Services.AddMemoryCache();
    builder.Services.AddDbContext<HunnuLearningDbContext>(options =>
    {
        var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        options.UseMySQL(connStr);
    });

    var app = builder.Build();
    var contentTypeProvider = new FileExtensionContentTypeProvider();
    contentTypeProvider.Mappings[".flac"] = "audio/flac";
    app.UseStaticFiles(new StaticFileOptions
    {
        ContentTypeProvider = contentTypeProvider
    });
    app.UseSession();
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    app.UseHttpsRedirection();
    //app.UseStaticFiles();
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=3600");
        }
    });
    app.UseRouting();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch { }