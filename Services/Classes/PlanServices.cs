
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;

namespace GymMangement.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanServices(
            IPlanRepository planRepository,
            IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllPlans(ct);

            return plans.Select(p => new PlanViewModel
            {
                id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanById(id, ct);

            if (plan == null || !plan.IsActive)
                return null;

            var hasActiveMembership =
                await _memberShipRepository.AnyAsync(
                    m => m.PlansId == id &&
                         m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
                return null;

            return new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
        }

        

        public async Task<bool> UpdatePlanAsync(
            int id,
            EditPlanViewModel plan,
            CancellationToken ct = default)
        {
            if (plan == null)
                return false;

            var planFromDb =
                await _planRepository.GetPlanById(id, ct);

            if (planFromDb == null || !planFromDb.IsActive)
                return false;

            var hasActiveMembership =
                await _memberShipRepository.AnyAsync(
                    m => m.PlansId == id &&
                         m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
                return false;

            planFromDb.Name = plan.Name;
            planFromDb.Description = plan.Description;
            planFromDb.Price = plan.Price;
            planFromDb.DurationDays = plan.DurationDays;

            var result = await _planRepository.UpdateAsync(ct);

            return result > 0;
        }

        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanById(id, ct);
            if (plan == null)
                return false;
            plan.IsActive = !plan.IsActive;
            var result = await _planRepository.UpdateAsync(ct);
            return result > 0;
        }
    }
}
