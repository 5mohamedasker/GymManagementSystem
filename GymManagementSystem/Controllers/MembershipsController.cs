using GymManagementSystem.services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var membershipViewModels = await _membershipService.GetAllMembershipsAsync(ct);
            return View(membershipViewModels);
        }
    }
}
