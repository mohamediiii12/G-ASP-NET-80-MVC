using G_ASP_NET_80_MVC.Middleware;

namespace G_ASP_NET_80_MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();




            //app.Use(
            //    async(context, next)=>{
            //    Console.WriteLine("Request incoming");
            //    await next.Invoke(context);
            //    Console.WriteLine("Response outgoing");
            //}
            //    );

            //app.UseMiddleware(typeof(RequestTimingMiddleware));
            app.UseMiddleware<RequestTimingMiddleware>();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();



            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "shop/{id?}",
            //    defaults: new { controller = "Product", action = "Index" }

            //    );



            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "{controller=Home}/{action=Index}/test{id?}")
            //    .WithStaticAssets();

            app.Run();
        }
    }
}
