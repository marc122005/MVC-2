using GymMangement.Services.Interface;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberShips = await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(memberShips);
        }

        // /Membership/Create?memberId=5 pre-selects the member (used by Member > Details)
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct = default)
        {
            var model = await _memberShipService.GetCreateModelAsync(memberId, ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var (success, error) = await _memberShipService.CreateMemberShipAsync(model, ct);
                if (success)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, error!);
            }

            await _memberShipService.FillSelectListsAsync(model, ct);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct = default)
        {
            var (success, error) = await _memberShipService.CancelMemberShipAsync(memberId, ct);
            if (success)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = error;

            return RedirectToAction(nameof(Index));
        }
    }
}
