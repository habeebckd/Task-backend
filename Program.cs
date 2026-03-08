using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using test_backend.Domain.Interfaces;
using test_backend.Infrastructure.Data;
using test_backend.Infrastructure.Repositories;
using test_backend.Middleware;

namespace test_backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // -----------------------------
            // Database
            // -----------------------------
            builder.Services.AddSingleton<IDbConnectionFactory>(sp =>
                new SqlConnectionFactory(
                    builder.Configuration.GetConnectionString("DefaultConnection")!
                ));

            // -----------------------------
            // Repositories
            // -----------------------------
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IBorrowRepository, BorrowRepository>();

            // -----------------------------
            // MediatR
            // -----------------------------
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

            // -----------------------------
            // Fluent Validation
            // -----------------------------
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

            // -----------------------------
            // Controllers
            // -----------------------------
            builder.Services.AddControllers();

            // -----------------------------
            // JWT Authentication
            // -----------------------------
            //var jwtKey = builder.Configuration["Jwt:Key"];

            //builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //    .AddJwtBearer(options =>
            //    {
            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,
            //            ValidateAudience = true,
            //            ValidateLifetime = true,
            //            ValidateIssuerSigningKey = true,

            //            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            //            ValidAudience = builder.Configuration["Jwt:Audience"],

            //            IssuerSigningKey = new SymmetricSecurityKey(
            //                Encoding.UTF8.GetBytes(jwtKey!)
            //            )
            //        };
            //    });

            //builder.Services.AddAuthorization();

            // -----------------------------
            // Swagger (Basic)
            // -----------------------------
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // -----------------------------
            // Global Exception Middleware
            // -----------------------------
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // -----------------------------
            // Swagger
            // -----------------------------
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // -----------------------------
            // Middleware
            // -----------------------------
            app.UseHttpsRedirection();

            //app.UseAuthentication();
            //app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}