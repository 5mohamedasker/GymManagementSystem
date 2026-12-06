using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagementSystem.services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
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

            var member = _mapper.Map<Member>(createMemberViewModel);

            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id,true,ct);
            if(member is null)
            {
                return false;
            }
            var flag = await _membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateOnly.FromDateTime(DateTime.Today) , ct);
            if (flag)
            {
                return false;
            }

            return await _memberRepository.DeleteAsync(member) > 0;
        
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
             var members = await _memberRepository.GetAllAsync(ct);

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberViewModels;
                
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id,ct);
            if (member is null)
            {
                return null;
            }

            var memberDetaialsViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberDetaialsViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, ct:ct);
            if(member is null)
            {
                return null;
            }
            var updateMemberViewModel = _mapper.Map<UpdateMemberViewModel>(member);
            return updateMemberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMemberViewModel, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id,true,ct);
            if( member is null)
            {
                return false;
            }
            if (await _memberRepository.AnyAsync(M => M.Email == updateMemberViewModel.Email && M.Id!=id , ct))
            {
                return false;
            }
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMemberViewModel.Phone && M.Id!=id , ct))
            {
                return false;
            }

            _mapper.Map(updateMemberViewModel,member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
