using AutoMapper;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository,
            IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

            return planViewModels;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            bool hasCurrentMemberships = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateOnly.FromDateTime(DateTime.Today), ct);
            
            if (hasCurrentMemberships)
            {
                return null;
            }

            var editPlanViewModel = _mapper.Map<EditPlanViewModel>(plan);
            return editPlanViewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null)
            {
                return false;
            }

            bool hasCurrentMemberships = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateOnly.FromDateTime(DateTime.Today), ct);

            if (hasCurrentMemberships)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlaneAsync(int id, EditPlanViewModel editPlanViewModel, CancellationToken ct = default)
        {

            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            bool hasCurrentMemberships = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateOnly.FromDateTime(DateTime.Today), ct);

            if (hasCurrentMemberships)
            {
                return false;
            }

            _mapper.Map(editPlanViewModel,plan);

            int result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                return true;
            }
            return false;
        }

    }
}
