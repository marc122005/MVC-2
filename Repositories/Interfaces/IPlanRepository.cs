using GymMangement.Models;

namespace GymMangement.Repositories.Interfaces
{
    public interface IPlanRepository 
    {
        Task<List<Plans>> GetAllPlans(CancellationToken ct);
        Task<Plans?> GetPlanById(int id , CancellationToken ct);
        Task AddAsync(Plans plan);
        Task SaveAsync();
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
