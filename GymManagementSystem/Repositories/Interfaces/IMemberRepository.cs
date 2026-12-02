using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member,bool>> expression, CancellationToken ct = default);
    }
}
