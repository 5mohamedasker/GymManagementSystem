using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMemberViewModel, CancellationToken ct = default)
        {
            if(await _memberRepository.AnyAsync(M => M.Email == createMemberViewModel.Email))
            {
                return false;
            }
            if(await _memberRepository.AnyAsync(M => M.Phone == createMemberViewModel.Phone))
            {
                return false;
            }

            var member = new Member()
            {
                Name = createMemberViewModel.Name,
                Email = createMemberViewModel.Email,
                Phone = createMemberViewModel.Phone,
                DateOfBirth = createMemberViewModel.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Gender = createMemberViewModel.Gender,
                Address = new Address()
                {
                    BuildingNumber = createMemberViewModel.BuildingNumber,
                    Street = createMemberViewModel.Street,
                    City = createMemberViewModel.City,
                }
            };
            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
             var members = await _memberRepository.GetAllAsync(ct);

            var memberViewModels = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });

            return memberViewModels;
                
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id,ct);
            if (member is null)
            {
                return null;
            }

            var memberDetaialsViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("d"),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

            return memberDetaialsViewModel;
        }
    }
}
