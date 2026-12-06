using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.services.Classes;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Net.WebSockets;

namespace GymManagementSystem.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainerViewModels = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainerViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainerViewModel);
            }
            var result = await _trainerService.CreateTrainerAsync(createTrainerViewModel, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, " Email Or Phon already exists");
                return View(createTrainerViewModel);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update");
                return View(updateTrainerViewModel);
            }

            var flag = await _trainerService.UpdateTrainerAsync(id, updateTrainerViewModel, ct);
            if (!flag)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update");
                return View(updateTrainerViewModel);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var deleteTrainerViewModel = await _trainerService.GetTrainerToDeleteAsync(id, ct);
            if (deleteTrainerViewModel is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(deleteTrainerViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Trainer";
            }
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainerDetailsViewModel = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainerDetailsViewModel is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerDetailsViewModel);
        }






    }
}
