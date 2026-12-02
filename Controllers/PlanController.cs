using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(
            IPlanRepository planRepository,
            IMemberShipRepository memberShipRepository
            )
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            
            var plans = await _planRepository.GetAllPlans();

            var plansViewModel = plans.Select(p => new PlanViewModel
            {
                id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });

            return View(plansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanById(id, ct);

            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "this plan does not exist or is not active.";

                return RedirectToAction(nameof(Index));
            }

            var flag = await _memberShipRepository.AnyAsync(m => m.PlansId == id && m.EndDate > DateTime.Now, ct);
            if (flag)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan because there are active memberships associated with it.";
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };


            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan,CancellationToken ct = default)
        {
            // check if the model state is valid
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var planFromDb = await _planRepository.GetPlanById(id, ct);

            if (planFromDb == null || !planFromDb.IsActive)
            {
                ModelState.AddModelError("", "This plan does not exist or is not active.");
                return View(plan);
            }

            var flag = await _memberShipRepository.AnyAsync(
                m => m.PlansId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                ModelState.AddModelError("",
                    "Cannot edit this plan because it has active memberships.");

                return View(plan);
            }

           

            planFromDb.Name = plan.Name;
            planFromDb.Description = plan.Description;
            planFromDb.Price = plan.Price;
            planFromDb.DurationDays = plan.DurationDays;

            try
            {
                var result = await _planRepository.UpdateAsync(ct);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Plan updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Failed to update the plan.");
                return View(plan);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("",
                    "Database error: Could not update the plan. Please check your data.");

                return View(plan);
            }
        }
    }
}
