using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan,int> , IPlanRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public PlanRepository(GymManagementSystemDbContext context) : base(context)
        {
            _context = context;
        }

    }
}
