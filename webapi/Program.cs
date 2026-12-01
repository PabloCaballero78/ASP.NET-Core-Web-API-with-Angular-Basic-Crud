using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace webapi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            ApplyMigrations(host);
            host.Run();
        }

        // Aplica las migraciones de EF Core al iniciar (reintenta mientras SQL Server arranca)
        private static void ApplyMigrations(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<webapi.Data.AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            for (var intento = 1; intento <= 20; intento++)
            {
                try
                {
                    db.Database.Migrate();
                    logger.LogInformation("Migraciones aplicadas correctamente.");
                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning("Base de datos no disponible (intento {Intento}/20): {Mensaje}", intento, ex.Message);
                    System.Threading.Thread.Sleep(5000);
                }
            }
            throw new Exception("No se pudo conectar a la base de datos.");
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
