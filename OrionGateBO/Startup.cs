using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrionGate.DBL.Models;
using OrionGateBO.Middlewares;
using System;
namespace OrionGateBO
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment hostEnv)
        {
            Configuration = configuration;
            HostEnvironment = hostEnv;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment HostEnvironment { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = false;
            });

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
           .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, x =>
           {
               x.AccessDeniedPath = "/Account/AccessDenied/";
               x.LoginPath = "/Account/Login/";
           });
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
                // Set the secure flag to ensure cookies are only sent over HTTPS
                options.Secure = CookieSecurePolicy.Always;
            });
            services.AddControllersWithViews().AddRazorRuntimeCompilation();

            var config = Util.GetAppConfig(Configuration, HostEnvironment);
            services.Configure<AppConfig>(options =>
            {
                options.ConnectionString = config.ConnectionString;
                options.DatabaseType = config.DatabaseType;
                options.WorkingDir = config.WorkingDir;
                options.LogFile = config.LogFile;
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseSession();
            app.UseRouting();
            app.UseAuthorization();
            app.UseMiddleware<SecurityHeadersMiddleware>();
            app.UseWebSockets();
            app.UseWhen(context => context.Request.Path.StartsWithSegments("/OrionGateSTPA/Transfer/auth"), appBuilder =>
            {
                appBuilder.UseApiTokenGen();
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }



    }
}
