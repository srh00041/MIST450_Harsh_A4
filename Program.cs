using A4_SongsMVC_MIST450.Data;
using A4_SongsMVC_MIST450.Services;
using Microsoft.EntityFrameworkCore;

namespace A4_SongsMVC_MIST450
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            
            builder.Services.AddDbContext<SongsDbContext>(options =>
                options.UseSqlServer(connectionString));

            //weather service registration
            builder.Services.AddHttpClient<INOAAWeatherService, NOAAWeatherService>();

            //register the song recommendation service
            builder.Services.AddScoped<ISongRecommendationService, SongRecommendationService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Song}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
