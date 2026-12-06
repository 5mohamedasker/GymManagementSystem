using GymManagementSystem.Data.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member,int> , IMemberRepository
    {
        private readonly GymManagementSystemDbContext _context;

        public MemberRepository(GymManagementSystemDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
