using GymMangement.Services.Interface;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    public class TrainerController : Controller
    {
        readonly ITrainerServices _trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            _trainerServices = trainerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerServices.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerServices.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {id} not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (await _trainerServices.CreateTrainerAsync(model, ct))
                {
                    TempData["SuccessMessage"] = "Trainer created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Failed to create trainer.");
            }
            catch (DbUpdateException ex)
            {
                AddDatabaseErrors(ex);
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerServices.GetTrainerToUpdateAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {id} not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (await _trainerServices.UpdateTrainerAsync(id, model, ct))
                {
                    TempData["SuccessMessage"] = "Trainer updated successfully.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                ModelState.AddModelError(string.Empty, "Failed to update trainer.");
            }
            catch (DbUpdateException ex)
            {
                AddDatabaseErrors(ex);
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerServices.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {id} not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var (success, error) = await _trainerServices.DeleteTrainerAsync(id, ct);
            if (success)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        // Turns unique-index / check-constraint errors from SQL Server into form errors
        private void AddDatabaseErrors(DbUpdateException ex)
        {
            var dbError = ex.InnerException?.Message ?? ex.Message;

            if (dbError.Contains("IX_Trainers_Email"))
                ModelState.AddModelError("Email", "This email is already registered.");
            else if (dbError.Contains("IX_Trainers_Phone"))
                ModelState.AddModelError("Phone", "This phone number is already registered.");
            else if (dbError.Contains("CK_Email_Validation"))
                ModelState.AddModelError("Email", "Email format is not accepted (e.g. name@example.com).");
            else if (dbError.Contains("CK_Phone_Validation"))
                ModelState.AddModelError("Phone", "Phone must be 11 digits and start with 010, 011, 012 or 015.");
            else
                ModelState.AddModelError(string.Empty, "Could not save trainer: " + dbError);
        }
    }
}
