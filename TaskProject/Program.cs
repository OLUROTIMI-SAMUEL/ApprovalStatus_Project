
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using TaskProject.Infrastructure;
using TaskProject.Services;

namespace TaskProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
              var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]);
              options.TokenValidationParameters = new TokenValidationParameters
            {
                 ValidateIssuer = false,
                 ValidateAudience = false,
                 ValidateIssuerSigningKey = true,
                 IssuerSigningKey = new SymmetricSecurityKey(key),
                  //
                  //
                 RoleClaimType = ClaimTypes.Role,
                 NameClaimType = ClaimTypes.NameIdentifier
                //  RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
                //  NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"

              };
            });
            //
            //
            //
            //
            //
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement{
                 {
                      new OpenApiSecurityScheme{
                      Reference = new OpenApiReference{
                      Type = ReferenceType.SecurityScheme,
                      Id = "Bearer"
                 }
              },
                       new string[]{}
             }});
            });

            //
            //
            //
            //
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();


            builder.Services.AddScoped<JwtService>();
            builder.Services.AddAutoMapper(typeof(Program));

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            //
            //
            builder.Services.AddCors(options =>
            {
                // options.AddPolicy("AllowAll", policy =>
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            /*
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            */

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseHttpsRedirection();

            //  app.UseCors("AllowAll");
            app.UseCors();


            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
