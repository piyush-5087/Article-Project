using Blocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFrameworkCore;

// ============================================================
// 1. REPOSITORY CONTRACT
// ============================================================
//
// This interface defines the COMMON operations that a repository
// should provide for any entity.
//
// TEntity is the entity type we are working with.
//
// Example:
//     IRepository<Article>
//     IRepository<Journal>
//     IRepository<Person>
//
// The constraint:
//
//     where TEntity : class, IEntity
//
// means TEntity must:
//     1. Be a reference type (class)
//     2. Implement IEntity
//
// IEntity presumably provides common things such as Id.
//
// IMPORTANT:
// This interface only DEFINES the contract.
// It does not contain the EF Core implementation.
//
public interface IRepository<TEntity>
    where TEntity : class, IEntity
{
    // Find an entity by its primary key.
    //
    // Internally this can use EF Core's FindAsync().
    //
    // Example:
    // IRepository<Article>
    //     -> Task<Article?> GetByIdAsync(int id)
    //
    Task<TEntity?> GetByIdAsync(int id);


    // Another way of retrieving an entity by Id.
    //
    // The implementation below uses:
    //
    //     Query().SingleOrDefaultAsync(e => e.Id == id)
    //
    // instead of EF Core's FindAsync().
    //
    Task<TEntity?> FindByIdAsync(int id);


    // Add a new entity to the DbContext.
    //
    // IMPORTANT:
    // AddAsync() normally only adds the entity to EF's change tracker.
    // The actual database INSERT happens when SaveChangesAsync()
    // is called.
    //
    Task<TEntity> AddAsync(TEntity entity);


    // Mark an existing entity as modified.
    //
    // Again, the actual UPDATE happens when SaveChangesAsync()
    // is called.
    //
    TEntity Update(TEntity entity);


    // Mark an entity for deletion.
    //
    // The actual DELETE happens when SaveChangesAsync()
    // is called.
    //
    void Remove(TEntity entity);


    // Delete an entity directly by its Id.
    //
    // This implementation uses a direct SQL DELETE rather than
    // first loading the entity into EF Core.
    //
    Task<bool> DeleteByIdAsync(int id);


    // Commit all pending EF Core changes to the database.
    //
    Task<int> SaveChangesAsync(CancellationToken ct);
}


// ============================================================
// 2. GENERIC REPOSITORY IMPLEMENTATION
// ============================================================
//
// This is the reusable EF Core implementation.
//
// There are TWO generic types:
//
//     TContext
//         = the EF Core DbContext
//
//     TEntity
//         = the entity this repository works with
//
// Example:
//
//     Repository<SubmissionDbContext, Article>
//
// means:
//
//     TContext = SubmissionDbContext
//     TEntity  = Article
//
// Another example:
//
//     Repository<SubmissionDbContext, Journal>
//
// means:
//
//     TContext = SubmissionDbContext
//     TEntity  = Journal
//
// ------------------------------------------------------------
//
// Constraints:
//
//     where TContext : DbContext
//
// means TContext must be an EF Core DbContext.
//
//     where TEntity : class, IEntity
//
// means TEntity must be a class implementing IEntity.
//
public class RepositoryBase<TContext, TEntity>
    where TContext : DbContext
    where TEntity : class, IEntity
{
    // --------------------------------------------------------
    // The actual EF Core DbContext.
    //
    // If:
    //
    //     TContext = SubmissionDbContext
    //
    // then this is effectively:
    //
    //     SubmissionDbContext _dbContext
    //
    // --------------------------------------------------------
    protected readonly TContext _dbContext;


    // --------------------------------------------------------
    // The DbSet for whatever TEntity happens to be.
    //
    // This is the MOST IMPORTANT line to understand.
    //
    // Instead of writing:
    //
    //     _dbContext.Articles
    //
    // we use:
    //
    //     _dbContext.Set<TEntity>()
    //
    // EF Core returns the appropriate DbSet based on TEntity.
    //
    // If TEntity = Article:
    //
    //     _dbContext.Set<Article>()
    //         -> DbSet<Article>
    //
    // If TEntity = Journal:
    //
    //     _dbContext.Set<Journal>()
    //         -> DbSet<Journal>
    //
    // Therefore this generic repository can work with
    // different entities without knowing their names.
    //
    // --------------------------------------------------------
    protected readonly DbSet<TEntity> _entity;


    // --------------------------------------------------------
    // Constructor
    // --------------------------------------------------------
    //
    // The DbContext is supplied through Dependency Injection.
    //
    // Then we obtain the appropriate DbSet for TEntity.
    //
    public RepositoryBase(TContext dbContext)
    {
        _dbContext = dbContext;

        // Get the DbSet corresponding to TEntity.
        //
        // If TEntity = Article:
        //
        //     _entity = _dbContext.Set<Article>();
        //
        // which is effectively the generic equivalent of:
        //
        //     _dbContext.Articles
        //
        _entity = _dbContext.Set<TEntity>();
    }


    // --------------------------------------------------------
    // Expose the DbContext
    // --------------------------------------------------------
    //
    // This allows derived repositories to access the context
    // if they need it.
    //
    public TContext Context => _dbContext;


    // --------------------------------------------------------
    // Expose the DbSet
    // --------------------------------------------------------
    //
    // This gives access to the DbSet represented by TEntity.
    //
    // "virtual" means a derived repository can override this
    // property if required.
    //
    // Example:
    //
    //     Repository<SubmissionDbContext, Article>
    //
    //     Entity -> DbSet<Article>
    //
    public virtual DbSet<TEntity> Entity => _entity;


    // --------------------------------------------------------
    // Query()
    // --------------------------------------------------------
    //
    // Returns the DbSet as IQueryable<TEntity>.
    //
    // DbSet<TEntity> implements IQueryable<TEntity>, so we can
    // build LINQ queries on top of it.
    //
    // "virtual" allows a specific repository to customize the
    // base query.
    //
    // For example, a derived ArticleRepository could potentially
    // override this and add Include(), filters, etc.
    //
    protected virtual IQueryable<TEntity> Query() => _entity;


    // --------------------------------------------------------
    // Get the actual database table name for TEntity.
    // --------------------------------------------------------
    //
    // EF Core knows how each entity is mapped to a database table.
    //
    // This asks EF Core:
    //
    //     "What table is TEntity mapped to?"
    //
    // Example:
    //
    //     TEntity = Article
    //
    // might result in:
    //
    //     "Articles"
    //
    // This is later used by DeleteByIdAsync().
    //
    public string TableName =>
        _dbContext.Model
            .FindEntityType(typeof(TEntity))
            ?.GetTableName()!;


    // ========================================================
    // 3. FIND BY ID
    // ========================================================
    //
    // This uses EF Core's FindAsync().
    //
    // If TEntity = Article:
    //
    //     _entity.FindAsync(id)
    //
    // is effectively:
    //
    //     _dbContext.Set<Article>().FindAsync(id)
    //
    // which is conceptually the same EF Core operation you are
    // already familiar with:
    //
    //     _dbContext.Articles.FindAsync(id)
    //
    // --------------------------------------------------------
    public virtual async Task<TEntity?> FindByIdAsync(int id)
        => await _entity.FindAsync(id);


    // ========================================================
    // 4. GET BY ID
    // ========================================================
    //
    // This performs a LINQ query instead of using FindAsync().
    //
    // Query()
    //     -> DbSet<TEntity>
    //
    // SingleOrDefaultAsync()
    //     -> query the database for the entity whose Id matches
    //
    // If TEntity = Article, conceptually:
    //
    //     _dbContext.Set<Article>()
    //         .SingleOrDefaultAsync(e => e.Id == id);
    //
    // --------------------------------------------------------
    public virtual async Task<TEntity?> GetByIdAsync(int id)
        => await Query()
            .SingleOrDefaultAsync(e => e.Id == id);


    // ========================================================
    // 5. ADD
    // ========================================================
    //
    // Add the entity to EF Core's change tracker.
    //
    // IMPORTANT:
    //
    // This does NOT necessarily execute INSERT immediately.
    //
    // The database operation happens when:
    //
    //     SaveChangesAsync()
    //
    // is called.
    //
    // If TEntity = Article:
    //
    //     _entity.AddAsync(article)
    //
    // is equivalent to:
    //
    //     _dbContext.Articles.AddAsync(article)
    //
    // --------------------------------------------------------
    public virtual async Task<TEntity?> AddAsync(TEntity entity, CancellationToken ct=default)
        => (await _entity.AddAsync(entity,ct)).Entity;


    // ========================================================
    // 6. UPDATE
    // ========================================================
    //
    // Marks the entity as modified in EF Core.
    //
    // Again, the actual SQL UPDATE occurs when
    // SaveChangesAsync() is called.
    //
    // If TEntity = Article:
    //
    //     _entity.Update(article)
    //
    // is equivalent to:
    //
    //     _dbContext.Articles.Update(article)
    //
    // --------------------------------------------------------
    public virtual TEntity Update(TEntity entity)
        => _entity.Update(entity).Entity;


    // ========================================================
    // 7. REMOVE
    // ========================================================
    //
    // Marks the entity for deletion.
    //
    // The actual DELETE occurs when SaveChangesAsync()
    // is called.
    //
    // --------------------------------------------------------
    public virtual void Remove(TEntity entity)
        => _entity.Remove(entity);


    // ========================================================
    // 8. DELETE BY ID
    // ========================================================
    //
    // This is different from Remove().
    //
    // Instead of:
    //
    //     1. Loading the entity
    //     2. Tracking it
    //     3. Calling Remove()
    //     4. Calling SaveChanges()
    //
    // this directly executes a SQL DELETE statement.
    //
    // TableName gives us the table mapped to TEntity.
    //
    // So conceptually, if:
    //
    //     TEntity = Article
    //     TableName = Articles
    //     id = 10
    //
    // the SQL becomes approximately:
    //
    //     DELETE FROM Articles WHERE Id = 10
    //
    // --------------------------------------------------------
    public virtual async Task<bool> DeleteByIdAsync(int id)
    {
        var rowsAffected =
            await _dbContext.Database
                .ExecuteSqlInterpolatedAsync(
                    $"DELETE FROM {TableName} WHERE Id={id}");

        // If at least one database row was deleted,
        // return true.
        //
        // If no row existed with that Id, return false.
        //
        return rowsAffected > 0;
    }


    // ========================================================
    // 9. SAVE CHANGES
    // ========================================================
    //
    // This is the actual database commit.
    //
    // For example:
    //
    //     AddAsync(article)
    //     Update(article)
    //     Remove(article)
    //
    // only modifies EF Core's tracked state.
    //
    // SaveChangesAsync() sends the required INSERT/UPDATE/DELETE
    // commands to the database.
    //
    // --------------------------------------------------------
    public async Task<int> SaveChangesAsync(CancellationToken ct)
        => await _dbContext.SaveChangesAsync(ct);
}