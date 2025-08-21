
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaDanielVelin.Database;
using PruebaTecnicaDanielVelin.Repositories;
using PruebaTecnicaDanielVelin.Services;

namespace PruebaTecnicaDanielVelin
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<DatabaseContext>(
                options => options.UseNpgsql(builder.Configuration.GetConnectionString("development")));

            builder.Services.AddScoped<IClientService, ClientService>();
            builder.Services.AddScoped<ClientRepository>();

            builder.Services.AddScoped<IServiceApplicationService, ServiceApplicationService>();
            builder.Services.AddScoped<ServiceRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReact", policy =>
                {
                    policy.WithOrigins("http://localhost:5173")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();
            app.UseCors("AllowReact");

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
