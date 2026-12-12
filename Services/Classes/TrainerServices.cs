using AutoMapper;
using GymMangement.Models;
using GymMangement.Repositories.Interfaces;
using GymMangement.Services.Interface;
using GymMangement.ViewModel;

namespace GymMangement.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        readonly ITrainerRepository _trainerRepository;
        readonly IMapper _mapper;

        public TrainerServices(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(cancellationToken: cancellationToken);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            return trainer == null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default)
        {
            var trainer = _mapper.Map<Trainer>(model);   // HireDate is filled by the DB default (GETDATE())
            var result = await _trainerRepository.AddAsync(trainer, cancellationToken);
            return result > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            return trainer == null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (trainer == null)
            {
                return false;
            }

            // copies Email/Phone/Specialty + Address onto the existing trainer (Name is ignored)
            _mapper.Map(model, trainer);

            var result = await _trainerRepository.UpdateAsync(trainer, cancellationToken);
            return result > 0;
        }

        public async Task<(bool Success, string? Error)> DeleteTrainerAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (trainer == null)
            {
                return (false, $"Trainer with ID {id} not found.");
            }

            if (await _trainerRepository.HasSessionsAsync(id, cancellationToken))
            {
                return (false, "This trainer has sessions on record, so they can't be deleted.");
            }

            var result = await _trainerRepository.DeleteAsync(trainer, cancellationToken);
            return result > 0 ? (true, null) : (false, "Failed to delete trainer.");
        }
    }
}
