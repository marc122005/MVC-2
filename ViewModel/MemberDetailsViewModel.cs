
namespace GymMangement.ViewModel
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }

        //current plan
        public string PlanName { get; set; }
        public string MembershipStatus { get; set; }
        public string MembershipStartDate { get; set; }
        public string MembershipEndDate { get; set; }

       
    }
}
