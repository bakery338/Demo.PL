using AutoMapper.Configuration.Annotations;
using Demo.BL.Mapper;
using Demo.BL.Repositery;
using Demo.BL.Services;
using Demo.DAL.Database;
using Demo.DAL.Entity;
using Demo.DAL.Extend;
using Demo.PL;
using Demo.PL.Language;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Serialization;
using System.Globalization;

namespace Demo.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            // Add services to the container.

            #region Configer Servies

            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(opt => {
                    opt.SerializerSettings.ContractResolver = new DefaultContractResolver();
                } )
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization(option =>
                {
                    option.DataAnnotationLocalizerProvider = (type, factory) =>
                    factory.Create(typeof(SharedResource));
                });

            //AddTransient
            //  builder.Services.AddTransient<IDepartmentServices, DepartmentServices
            //  
            

            builder.Services.AddScoped<IDepartmentServices, DepartmentServices>();
            builder.Services.AddScoped<IEmployeeServices, EmployeeServices>();

            builder.Services.AddScoped<ICounteryServices, CounteryServices>();
            builder.Services.AddScoped<ICityServices, CityServices>();
            builder.Services.AddScoped<IDistractServices, DistractServices>();
            builder.Services.AddScoped<IproduectServices, produectServices>();
            builder.Services.AddScoped<IAuthServices, AuthServices>();
            builder.Services.AddScoped(typeof(IGenaricRepositery<>), typeof(GenaricRepositery<>));


            #endregion

            #region Connection string
            var connectionstring = builder.Configuration.GetConnectionString("ApplicationConnection");
            builder.Services.AddDbContext<ApplicationContext>(option=>option.UseSqlServer(connectionstring));

            #endregion

            #region AoutMapper
            builder.Services.AddAutoMapper(x=>x.AddProfile(new DomainProfile()));
            #endregion
           

            #region MicrosoftIdentity

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,
                option =>
                {
                    option.LoginPath = new PathString("/Account/Login");
                    option.AccessDeniedPath = new PathString("/Account/Login");
                });

            builder.Services.AddIdentityCore<ApplicationUser>(option => option.SignIn.RequireConfirmedAccount = false)
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationContext>()
                .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>(TokenOptions.DefaultProvider);

            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(option =>
                {
                    option.Password.RequireDigit = false;
                    option.Password.RequiredLength = 6;
                    option.Password.RequireLowercase = false;
                    option.Password.RequireNonAlphanumeric = false;
                    option.Password.RequireUppercase = false;
                    option.User.RequireUniqueEmail = true;
                }).AddEntityFrameworkStores<ApplicationContext>();


            #endregion



            var app = builder.Build();
            #region Configration

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
                var  supportedCultures = new[]
                {
                   new CultureInfo("ar-EG"),
                   new CultureInfo("en-US")
                 };
                app.UseRequestLocalization( new RequestLocalizationOptions
                  {
                    DefaultRequestCulture=new RequestCulture("ar-EG"),
                    SupportedCultures=supportedCultures,
                    SupportedUICultures=supportedCultures,
                    RequestCultureProviders=new List<IRequestCultureProvider>
                    {
                      new QueryStringRequestCultureProvider(),
                      new CookieRequestCultureProvider()    
                    }
                   }
                
                );

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
             app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
            #endregion


         
        }
    }
}
