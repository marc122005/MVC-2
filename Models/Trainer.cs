using GymMangement.Models.Enums;
using System.Collections.ObjectModel;

namespace GymMangement.Models
{
    public class Trainer : GymUser
    {
        // createdat >>>> HireDate
        public Speciality Speciality { get; set; }

        public Collection<Session> Sessions { get; set; } = new Collection<Session>();
    }
}
