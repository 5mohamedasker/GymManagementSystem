using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership, int>, IMembershipRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public MembershipRepository(GymManagementSystemDbContext context) :base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlansAsync(Expression<Func<Membership, bool>>? expression = null, CancellationToken ct = default)
        {
            if (expression is null)
            {
                return await _context.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct);
            }
            else
            {
                return await _context.Memberships.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(expression).ToListAsync(ct);
            }
            
        }
    }
}
