namespace ASP.NETCoreD07
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container. IOC // Dependency Injection
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddControllersWithViews(options=>
            //{
            //    options.Filters.Add<LogActionFilter>(); // Global Filter
            //});
            //builder.Services.AddExceptionHandler();
            //builder.Services.AddSession(op =>
            //{

            //});
            #endregion

            var app = builder.Build();

            #region PipeLine
            //app.Use(async (httpContext, next) =>
            //{
            //    // Do something before the next middleware
            //    await httpContext.Response.WriteAsync("1) Hello from Middleware 1\n");
            //    await next.Invoke();
            //    // Do something after the next middleware
            //    await httpContext.Response.WriteAsync("3) Hello from Middleware 1\n");
            //});

            //app.Use(async (httpContext, next) =>
            //{
            //    // Do something before the next middleware
            //    await httpContext.Response.WriteAsync("2) Hello from Middleware 2\n");
            //    await next.Invoke();
            //    // Do something after the next middleware
            //    await httpContext.Response.WriteAsync("4) Hello from Middleware 2\n");
            //});

            //app.Run(async (httpContext) =>
            //{
            //    await httpContext.Response.WriteAsync("5) Hello from Middleware 3\n");
            //});

            //app.Use(async (httpContext, next) =>
            //{
            //    // Do something before the next middleware
            //    await httpContext.Response.WriteAsync("6) Hello from Middleware 2\n");
            //    await next.Invoke();
            //    // Do something after the next middleware
            //    await httpContext.Response.WriteAsync("7) Hello from Middleware 2\n");
            //});

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            //app.UseSession();
            app.UseAuthorization(); // Hint: This is not for Authentication, but for Authorization. It will check if the user is authenticated and has the required permissions to access the resource.

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            #endregion

            // This will Start the Application
            app.Run();
        }
    }
}
