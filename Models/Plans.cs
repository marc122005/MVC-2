using System.Collections.ObjectModel;

namespace GymMangement.Models
{
    public class Plans : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public Collection<MemberShip> memberShips { get; set; }

    }
}
