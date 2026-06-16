using _01_Core_SuperCardsFlows.Entities;

namespace _01_Core_SuperCardsFlows.Interfaces
{
    /// <summary>
    /// Coordinates repositories and commits changes as a single transaction.
    /// </summary>
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<CardCollection> CardCollections { get; }
        IGenericRepository<Cards> Cards { get; }
        IGenericRepository<Question> Questions { get; }
        IGenericRepository<Answer> Answers { get; }

        IGenericRepository<TEntity> Repository<TEntity>()
            where TEntity : BaseEntity;

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
