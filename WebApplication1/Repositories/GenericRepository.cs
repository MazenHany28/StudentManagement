using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;

namespace WebApplication1.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class, IEntity
    {
        protected readonly StudentDBContext context;
        protected readonly DbSet<T> dbSet;

        public GenericRepository(StudentDBContext _context)
        {
            context = _context;
            dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {

            await dbSet.AddAsync(entity);
            await context.SaveChangesAsync();

        }

        public async Task DeleteAsync(T entity)
        {
            dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? Query = null)
        {
            IQueryable<T> query = dbSet;
            if (Query != null)
                query = Query(query);
            return await query.ToListAsync();

        }

        public async Task<T?> GetByIdAsync(int Id)
        {
            return await dbSet.FindAsync(Id);

        }

        public async Task UpdateAsync(T entity)
        {
            dbSet.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync() {

            await context.SaveChangesAsync();
        }

    }
}
