namespace GymMangement.ViewModel
{
    public class MemberShipViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public DateTime StartDate{ get; set; }
        public DateTime EndDate { get; set; }
        public  string Status { get; set; }
        public int RemainingDays =>Math.Max(0, (int)(Math.Ceiling((EndDate - DateTime.Now).TotalDays)));
    }
}
