using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMembersAndPlansAsync(ct: ct);

            var membershipViewModel = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            
            return membershipViewModel;
        }
    }
}
