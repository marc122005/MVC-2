using GymMangement.Services.Interface;
using GymMangement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    public class MemberController : Controller
    {
        readonly IMemberServices _memberServices;
        public MemberController(IMemberServices memberServices)
        {
            _memberServices = memberServices;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var members = await _memberServices.GetAllMembersAsync();
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberServices.GetByIdMembersAsync(id, cancellationToken);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MemberCreateViewModel memberCreateViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(memberCreateViewModel);
            }
            bool result;
            try
            {
                result = await _memberServices.CreateMemberAsync(memberCreateViewModel, ct);
            }
            catch (DbUpdateException ex)
            {
                var dbError = ex.InnerException?.Message ?? ex.Message;

                if (dbError.Contains("IX_Members_Email"))
                    ModelState.AddModelError(nameof(memberCreateViewModel.Email), "This email is already registered.");
                else if (dbError.Contains("IX_Members_Phone"))
                    ModelState.AddModelError(nameof(memberCreateViewModel.Phone), "This phone number is already registered.");
                else if (dbError.Contains("CK_Email_Validation"))
                    ModelState.AddModelError(nameof(memberCreateViewModel.Email), "Email format is not accepted (e.g. name@example.com).");
                else if (dbError.Contains("CK_Phone_Validation"))
                    ModelState.AddModelError(nameof(memberCreateViewModel.Phone), "Phone must be 11 digits and start with 010, 011, 012 or 015.");
                else
                    ModelState.AddModelError(string.Empty, "Could not save member: " + dbError);

                return View(memberCreateViewModel);
            }

            if (result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to create member.");
                return View(memberCreateViewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberServices.GetMemberToUpdateAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, MemberUpdateViewModel memberUpdateViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(memberUpdateViewModel);
            }
            try
            {
                var result = await _memberServices.UpdateMemberAsync(id, memberUpdateViewModel, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Member updated successfully.";
                    return RedirectToAction(nameof(Details), new { id } );
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Failed to update member.");
                    return View(memberUpdateViewModel);
                }

            }
            catch (DbUpdateException ex)
            {
                var dbError = ex.InnerException?.Message ?? ex.Message;
                if (dbError.Contains("IX_Members_Email"))
                    ModelState.AddModelError(nameof(memberUpdateViewModel.Email), "This email is already registered.");
                else if (dbError.Contains("IX_Members_Phone"))
                    ModelState.AddModelError(nameof(memberUpdateViewModel.Phone), "This phone number is already registered.");
                else if (dbError.Contains("CK_Email_Validation"))
                    ModelState.AddModelError(nameof(memberUpdateViewModel.Email), "Email format is not accepted (e.g., user@domain.com)");
                return View(memberUpdateViewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberServices.GetByIdMembersAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, MemberDetailsViewModel model, CancellationToken cancellationToken = default)
        {
            var member = await _memberServices.GetByIdMembersAsync(id, cancellationToken: cancellationToken);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found";
                return RedirectToAction("Index");
            }
            var result = await _memberServices.DeleteMemberAsync(id, cancellationToken);

            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                return RedirectToAction("Details", new { id });
            }
        }
    }
}
