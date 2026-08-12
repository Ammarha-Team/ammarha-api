using ammarha.API.Middlewares;
using ammarha.Application;
using ammarha.Infrastructure;
using ammarha.Infrastructure.Extensions;
using ammarha.Infrastructure.Persistence;
using ammarha.Infrastructure.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ammarha.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.ConfigureInfrastructureServices(builder.Configuration);
            builder.Services.ConfigureApplicationServices();

            builder.Services.AddSignalR();

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy =>
                    {
                        policy.WithOrigins("https://localhost:7197")
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials();
                    });
            });

            var app = builder.Build();

            // Auto-apply pending migrations
            using (var scope = app.Services.CreateScope())
            {
                var ammarhaDb = scope.ServiceProvider.GetRequiredService<AmmarhaDbContext>();
                await ammarhaDb.Database.MigrateAsync();
            }

            await app.Services.SeedDatabaseAsync();

            // Configure the HTTP request pipeline.

            //if (app.Environment.IsDevelopment())
            //{
            app.UseSwagger();
                app.UseSwaggerUI();
            //}

            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.UseAuthorization();

            app.MapHub<ChatHub>("/chatHub");

            app.MapControllers();

            app.Run();
        }
    }
}
