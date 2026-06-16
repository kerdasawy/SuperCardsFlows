using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace _02_DataAccess_SuperCardsFlows.Data
{
    /// <summary>
    /// Creates the DbContext for EF Core design-time commands, such as migrations.
    /// </summary>
    public class SuperCardsFlowsDbContextFactory : IDesignTimeDbContextFactory<SuperCardsFlowsDbContext>
    {
        public SuperCardsFlowsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SuperCardsFlowsDbContext>();
            optionsBuilder.UseSqlite("Data Source=supercardsflows.db");

            return new SuperCardsFlowsDbContext(optionsBuilder.Options);
        }
    }
}
