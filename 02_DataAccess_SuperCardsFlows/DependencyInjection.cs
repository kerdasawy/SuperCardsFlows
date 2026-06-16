using _01_Core_SuperCardsFlows.Interfaces;
using _02_DataAccess_SuperCardsFlows.Data;
using _02_DataAccess_SuperCardsFlows.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace _02_DataAccess_SuperCardsFlows
{
    /// <summary>
    /// Registers data access services for SQLite.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddSuperCardsFlowsDataAccess(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<SuperCardsFlowsDbContext>(options =>
                options.UseSqlite(connectionString));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
