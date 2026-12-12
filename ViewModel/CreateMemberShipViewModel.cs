using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GymMangement.ViewModel
{
    public class CreateMemberShipViewModel
    {
        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
        public int MemberId { get; set; }

        [Display(Name = "Plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Choose a plan.")]
        public int PlanId { get; set; }

        [Display(Name = "Start date")]
        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        // Dropdown options, filled by the service (not posted back)
        [ValidateNever]
        public IEnumerable<SelectListItem> Members { get; set; } = [];

        [ValidateNever]
        public IEnumerable<SelectListItem> Plans { get; set; } = [];
    }
}
