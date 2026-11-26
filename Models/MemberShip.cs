using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace GymMangement.Models
{
    public class MemberShip : BaseEntity<int>
    {
        public int MemberId { get; set; } // FK
        public Member member { get; set; }

        public int PlansId { get; set; } // FK
        public Plans Plans { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" 
                                : EndDate < DateTime.Now ? "Expired" 
                                : "Active";

    }
}
