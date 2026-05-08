using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrionGate.DBL.Models;
using OrionGateSTPA.Middlewares;

namespace OrionGateSTPA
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

            services.AddControllers();
            services.Configure<FormOptions>(o =>
            {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
            });
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = Microsoft.AspNetCore.Http.SameSiteMode.None;
                // Set the secure flag to ensure cookies are only sent over HTTPS
                options.Secure = CookieSecurePolicy.Always;
            });
            var config = Util.GetAppConfig(Configuration, HostEnvironment);
            services.Configure<AppConfig>(options =>
            {
                options.ConnectionString = config.ConnectionString;
                options.DatabaseType = config.DatabaseType;
                options.WorkingDir = config.WorkingDir;
                options.LogFile = config.LogFile;
            });
            services.AddControllersWithViews().AddNewtonsoftJson().AddRazorRuntimeCompilation();


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseAuthorization();
            app.UseMiddleware<SecurityHeadersMiddleware>();

            //app.UseWhen(context => context.Request.Path.StartsWithSegments("/request/CreateAuthheader"), appBuilder =>
            //{
            //    appBuilder.UseApiTokenGen();
            //}); 

            app.UseWhen(context => context.Request.Path.StartsWithSegments("/Operation/auth"), appBuilder =>
            {
                appBuilder.UseApiTokenGen();
            });

            app.UseWhen(context => context.Request.Path.StartsWithSegments("/Operation"), appBuilder =>
            {
                appBuilder.UseApiAppAuth();
            });
            //app.UseWhen(context => context.Request.Path.StartsWithSegments("/api/v1/Customer"), appBuilder =>
            //{
            //    appBuilder.UseApiAppAuth();
            //});

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

            });


        }
    }
}
