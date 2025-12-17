using Microsoft.EntityFrameworkCore;
using RA_Backend.Data;
using RA_Backend.Models;
using System.Text.Json;

namespace RA_Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ? CORS 
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod());
            });

            // ? DbContext 
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ? Controllers + Swagger 
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ? JSON casing
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.PropertyNameCaseInsensitive = true;
                options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

            var app = builder.Build();

            // ? Development tools
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // ? 1. CORS FIRST
            app.UseCors("AllowFrontend");

            // ? 2. HTTPS
            app.UseHttpsRedirection();

            // ? 3. CONTROLLERS BEFORE AUTH (Fixed order!)
            app.MapControllers();

            // ? 4. Authorization LAST (after controllers)
            app.UseAuthorization();

            app.Run();
        }
    }
}
