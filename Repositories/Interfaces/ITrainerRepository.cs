using GymMangement.Models;

namespace GymMangement.Repositories.Interfaces
{
    public interface ITrainerRepository : IGeneraicRepository<Trainer>
    {
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken cancellationToken = default);
    }
}
