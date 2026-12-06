using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.services.Interfaces
{
    public interface IMembershipService
    {

        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
