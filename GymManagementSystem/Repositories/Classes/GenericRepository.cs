using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Formats.Tar;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly GymManagementSystemDbContext _context;

        public GenericRepository(GymManagementSystemDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }


        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().FindAsync([id], ct);
        }


        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }


        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }


        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }


        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            if (tracking)
            {
                return await _context.Set<TEntity>().AsTracking().FirstOrDefaultAsync(expression, ct);
            }
            else
            {
                return await _context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(expression, ct);
            }
        }


        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().AnyAsync(expression, ct);
        }


        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
