using ImageBasedBookDetection.Application.RunOCR;
using ImageBasedBookDetection.Application.CropImage;
using ImageBasedBookDetection.BusinessLogic.APIServices;
using ImageBasedBookDetection.Config.AppSettings;

namespace ImageBasedBookDetection;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.GetSection("AppSettings").Bind(new AppSettings());

        // Add services
        builder.Services.AddControllersWithViews();
        builder.Services.AddHttpClient();

        builder.Services.AddScoped<RunORCScript>();
        builder.Services.AddScoped<RunCropImageScript>();

        builder.Services.AddScoped<RoboflowApi>();
        builder.Services.AddScoped<ImgurUploadApi>();
        builder.Services.AddScoped<CloudVisionAPI>();
        builder.Services.AddScoped<OpenLibraryAPI>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}
