using _01_Core_SuperCardsFlows.Entities;
using _01_Core_SuperCardsFlows.Interfaces;
using _02_DataAccess_SuperCardsFlows.Data;

namespace _02_DataAccess_SuperCardsFlows.Repositories
{
    /// <summary>
    /// EF Core unit of work that shares one DbContext across repositories.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SuperCardsFlowsDbContext _context;
        private readonly Dictionary<Type, object> _repositories = [];

        public UnitOfWork(SuperCardsFlowsDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Category> Categories => Repository<Category>();
        public IGenericRepository<CardCollection> CardCollections => Repository<CardCollection>();
        public IGenericRepository<Cards> Cards => Repository<Cards>();
        public IGenericRepository<Question> Questions => Repository<Question>();
        public IGenericRepository<Answer> Answers => Repository<Answer>();

        public IGenericRepository<TEntity> Repository<TEntity>()
            where TEntity : BaseEntity
        {
            var entityType = typeof(TEntity);

            if (!_repositories.TryGetValue(entityType, out var repository))
            {
                repository = new GenericRepository<TEntity>(_context);
                _repositories.Add(entityType, repository);
            }

            return (IGenericRepository<TEntity>)repository;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
            GC.SuppressFinalize(this);
        }
    }
}
