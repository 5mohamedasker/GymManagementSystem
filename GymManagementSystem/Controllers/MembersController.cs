using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Net.WebSockets;

namespace GymManagementSystem.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var viewModelMembers = await _memberService.GetAllMembersAsync(ct);
            return View(viewModelMembers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMemberViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(createMemberViewModel);
            }
            var result = await _memberService.CreateMemberAsync(createMemberViewModel, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, " Email Or Phon already exists");
                return View(createMemberViewModel);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel updateMemberViewModel, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update");
                return View(updateMemberViewModel);
            }

            var result = await _memberService.UpdateMemberAsync(id, updateMemberViewModel, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update");
                return View(updateMemberViewModel);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Details), new { id = id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Member";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
