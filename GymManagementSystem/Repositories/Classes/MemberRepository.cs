using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public MemberRepository(GymManagementSystemDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Add(member);
            return await SaveAsync(ct);
    
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
            return await _context.Members.AnyAsync(expression, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await _context.Members.FindAsync(id, ct);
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
