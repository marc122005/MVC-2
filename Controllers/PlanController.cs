using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    public class PlanController : Controller
    {
        
        readonly private IPlanServices _planServices;
        public PlanController(IPlanServices planServices)
        {
            _planServices = planServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plansViewModel = await _planServices.GetAllPlansAsync();

            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var planViewModel = await _planServices.GetPlanToUpdateAsync(id, ct);

            if (planViewModel == null)
            {
                TempData["ErrorMessage"] = "this plan does not exist or is not active.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            EditPlanViewModel plan,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            var result = await _planServices.UpdatePlanAsync(id, plan, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update this plan. It may not exist, be inactive, or have active memberships."
                );

                return View(plan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";

            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planServices.TogglePlanStatusAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update plan status.";
            } 
            return RedirectToAction(nameof(Index)); 
        }
    }
}
