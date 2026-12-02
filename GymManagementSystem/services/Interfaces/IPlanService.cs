using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlaneAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
        
    }
}
