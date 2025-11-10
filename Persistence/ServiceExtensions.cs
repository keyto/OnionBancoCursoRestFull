using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public  static class ServiceExtensions
    {
        public static void AddPersistenceInfrastructure(this IServiceCollection services,IConfiguration configuration) 
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
                configuration.GetConnectionString("ConnectionString"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            #region repositories 
            // Registra una implementación genérica de repositorio (MyRepositoryAsync<T>) para cualquier interfaz genérica (IRepositoryAsync<T>).
            // Con AddTransient cada solicitud recibe una nueva instancia.
            services.AddTransient(typeof(IRepositoryAsync<>),typeof(MyRepositoryAsync<>));
            #endregion


            #region caching
            // https://www.youtube.com/watch?v=t9XyhYbU1N8
            // Configura el servicio de caché distribuida utilizando Redis.
            services.AddStackExchangeRedisCache(options => {
                options.Configuration = configuration.GetValue<String>("Caching:RedisConnection");      // la cogo del appsetting.json
            });

            #endregion
        }
    }
}
