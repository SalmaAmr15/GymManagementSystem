
using GymMangmentSystem.Data_Seeding;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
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
            var result = await _trainerService.GetAllTrainersAsync(ct);
            return View(result);
        }

        [HttpGet]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        public async Task<IActionResult> Create(
            CreateTrainerViewModel trainer,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(trainer);

            var result = await _trainerService.CreateTrainerAsync(trainer, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists");

                return View(trainer);
            }

            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer == null)
                return NotFound();

            return View(trainer);
        }

        [HttpGet]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        public async Task<IActionResult> Edit(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer == null)
                return NotFound();

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        public async Task<IActionResult> Edit(
            TrainerDetailsViewModel trainer,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(trainer);

            var result = await _trainerService.UpdateTrainerAsync(trainer, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone already exists, specialty is invalid, or trainer was not found.");

                return View(trainer);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View("Delete", trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = IdentityDataSeeding.SuperAdminRole)]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(
            int id,
            CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Trainer could not be deleted. The trainer may have sessions on record.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}