using GymMangement.Models.Enums;

namespace GymMangement.Models
{
    public class GymUser : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBrith { get; set; }
        public Gender Gender { get; set; }
        public Address? Address { get; set; }
    }
}
