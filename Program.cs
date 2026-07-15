
using loginRegisterJWT.data;
using loginRegisterJWT.helpers;
using loginRegisterJWT.models;
using loginRegisterJWT.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace loginRegisterJWT
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // maping jwt
            builder.Services.Configure<jwt>(
             builder.Configuration.GetSection("JWT"));


            builder.Services.AddDbContext<ApplicationDbContext>(options =>
          options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<AplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddScoped<IAuthServic, AuthService>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    // أثناء التطوير فقط
                    options.RequireHttpsMetadata = false;

                    // هل يحتفظ بالـ Token بعد التحقق منه
                    options.SaveToken = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // التحقق من التوقيع
                        ValidateIssuerSigningKey = true,

                        // التحقق من الجهة المصدرة للـ Token
                        ValidateIssuer = true,

                        // التحقق من الجهة المستقبلة للـ Token
                        ValidateAudience = true,

                        // التحقق من تاريخ انتهاء الـ Token
                        ValidateLifetime = true,

                        // قيمة الـ Issuer الموجودة في appsettings.json
                        ValidIssuer = builder.Configuration["JWT:issuer"],

                        // قيمة الـ Audience الموجودة في appsettings.json
                        ValidAudience = builder.Configuration["JWT:Audinces"],

                        // المفتاح السري المستخدم في إنشاء والتحقق من الـ Token
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
                            };
                    }); 

                    var app = builder.Build();

                    // Configure the HTTP request pipeline.
                    if (app.Environment.IsDevelopment())
                    {
                        app.MapOpenApi();
                    }

                    app.UseSwagger();
                    app.UseSwaggerUI();

                    app.UseHttpsRedirection();

                    app.UseAuthentication();
                    app.UseAuthorization();


                    app.MapControllers();

                    app.Run();
                } 
    }
}
