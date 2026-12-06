using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership,int>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlansAsync(Expression<Func<Membership,bool>>? expression = null, CancellationToken ct = default);
    }
}
