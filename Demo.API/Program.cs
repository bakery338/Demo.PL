
using Demo.BL.Helper;
using Demo.BL.Mapper;
using Demo.BL.Repositery;
using Demo.BL.Services;
using Demo.DAL.Database;
using Demo.DAL.Extend;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace Demo.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configuring Services
            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(setup =>
            {
            setup.SwaggerDoc(
                "v1", new OpenApiInfo { Title = "Demo API", Version = "v1" });

            var jwtSecurityScheme = new OpenApiSecurityScheme
                    {
                    Scheme="bearer",
                    BearerFormat= "JWT",
                    Name="JWT Authentication",
                    In= ParameterLocation.Header,
                    Type= SecuritySchemeType.Http,
                    Description="Put **_ONLY_** your JWT Bearer token on textbox below!",
                    Reference=new OpenApiReference
                        {
                        Id= JwtBearerDefaults.AuthenticationScheme,
                        Type= ReferenceType.SecurityScheme
                        }
                    };
                setup.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
                setup.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                    { jwtSecurityScheme,Array.Empty<string>() }
                    });
            });





            #endregion


            #region Application Services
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
            builder.Services.AddDbContext<ApplicationContext>(option => option.UseSqlServer(connectionstring));

            #endregion

            #region AoutMapper
            builder.Services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));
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

            builder.Services.AddCors();

            #region JWT configuration
            builder.Services.Configure<JwtHelper>(builder.Configuration.GetSection("JWT"));
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    ValidAudience = builder.Configuration["JWT:Audience"],

                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])),
                    ClockSkew = TimeSpan.Zero
                };
            });

            #endregion

            var app = builder.Build();

            #region Configure
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors(options => options
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            #endregion


            app.Run();
        }
    }
}
