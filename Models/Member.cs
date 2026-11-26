using System.Collections.ObjectModel;

namespace GymMangement.Models
{
    public class Member : GymUser
    {
        // createdat >>>> JoinDate
        public string? Photo { get; set; }

        public Collection<MemberShip> memberShips { get; set; }
    }
}
