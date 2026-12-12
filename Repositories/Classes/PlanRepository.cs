using GymMangement.Contexts;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;

namespace GymMangement.Repositories.Classes
{
    public class PlanRepository : GeneraicRepository<Plans>, IPlanRepository
    {
        public PlanRepository(GymDBContext context) : base(context)
        {
        }
    }
}
