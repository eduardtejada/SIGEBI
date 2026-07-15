using Microsoft.EntityFrameworkCore;
using SIGEBI.Domain.Repository;
using SIGEBI.Persistence.Context;

namespace SIGEBI.Persistence.Base;

/// <summary>
/// Implementación genérica de las operaciones CRUD definidas en IBaseRepository{T}.
/// Cada repositorio específico hereda de esta clase para reutilizar la lógica
/// de acceso a datos común y agregar consultas propias de su entidad.
/// </summary>
public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly SIGEBIContext Context;
    protected readonly DbSet<T> DbSet;

    public BaseRepository(SIGEBIContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await DbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task AddAsync(T entity)
    {
        await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        DbSet.Update(entity);
        await Context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var entity = await DbSet.FindAsync(id);
        if (entity is null)
        {
            return;
        }

        DbSet.Remove(entity);
        await Context.SaveChangesAsync();
    }
}
