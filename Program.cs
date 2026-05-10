using BewerbungsHelfer.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsHelfer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<BewerbungContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("MyConnection")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<BewerbungContext>();
                //context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Bewerbungs}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
