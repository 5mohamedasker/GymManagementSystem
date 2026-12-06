using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session,int> , ISessionRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public SessionRepository(GymManagementSystemDbContext context) :base(context)
        {
            _context = context;
        }

    }
}
