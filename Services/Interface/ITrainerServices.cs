using GymMangement.ViewModel;

namespace GymMangement.Services.Interface
{
    public interface ITrainerServices
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken cancellationToken = default);

        // Error is null when the delete succeeded
        Task<(bool Success, string? Error)> DeleteTrainerAsync(int id, CancellationToken cancellationToken = default);
    }
}
