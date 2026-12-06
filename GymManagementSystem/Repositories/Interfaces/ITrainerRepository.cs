using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer,int>
    {
        Task<Trainer?> GetTrainersWithSessionsAsync(int id, CancellationToken ct = default);

    }
}
