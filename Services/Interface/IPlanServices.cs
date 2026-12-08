using GymMangement.ViewModel;

namespace GymMangement.Services.Interface
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel planViewModel, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);
    }
}
