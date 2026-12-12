using AutoMapper;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;

namespace GymMangement.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public PlanServices(
            IPlanRepository planRepository,
            IMemberShipRepository memberShipRepository,
            IMapper mapper)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken: ct);

            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken: ct);

            if (plan == null || !plan.IsActive)
                return null;

            var hasActiveMembership =
                await _memberShipRepository.AnyAsync(
                    m => m.PlansId == id &&
                         m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
                return null;

            return _mapper.Map<EditPlanViewModel>(plan);
        }

        

        public async Task<bool> UpdatePlanAsync(
            int id,
            EditPlanViewModel plan,
            CancellationToken ct = default)
        {
            if (plan == null)
                return false;

            var planFromDb =
                await _planRepository.GetByIdAsync(id, tracking: true, cancellationToken: ct);

            if (planFromDb == null || !planFromDb.IsActive)
                return false;

            var hasActiveMembership =
                await _memberShipRepository.AnyAsync(
                    m => m.PlansId == id &&
                         m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
                return false;

            _mapper.Map(plan, planFromDb);

            var result = await _planRepository.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, tracking: true, cancellationToken: ct);
            if (plan == null)
                return false;
            plan.IsActive = !plan.IsActive;
            var result = await _planRepository.SaveChangesAsync(ct);
            return result > 0;
        }
    }
}
