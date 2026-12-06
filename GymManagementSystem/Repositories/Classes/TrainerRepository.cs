using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModels.Trainers;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer, int>, ITrainerRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public TrainerRepository(GymManagementSystemDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Trainer?> GetTrainersWithSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _context.Trainers.Include(T => T.Sessions).FirstOrDefaultAsync(T => T.Id == id);
        }
    }
}