using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(
            ITrainerRepository trainerRepository,
            ISessionRepository sessionRepository,
            IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            var trainerViewModels = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerViewModels;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(T => T.Phone == createTrainerViewModel.Phone))
            {
                return false;
            }

            if (await _trainerRepository.AnyAsync(T => T.Email == createTrainerViewModel.Email))
            {
                return false;
            }

            var trainer = _mapper.Map<Trainer>(createTrainerViewModel);
            return await _trainerRepository.AddAsync(trainer) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, ct:ct);
            if (trainer is null)
            {
                return null;
            }
            var updateTrainerViewModel = _mapper.Map<UpdateTrainerViewModel>(trainer);
            return updateTrainerViewModel;
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null)
            {
                return false;
            }
            if (await _trainerRepository.AnyAsync(T => T.Phone == updateTrainerViewModel.Phone && T.Id != id, ct))
            {
                return false;
            }
            if (await _trainerRepository.AnyAsync(T => T.Email == updateTrainerViewModel.Email && T.Id != id, ct))
            {
                return false;
            }
            _mapper.Map(updateTrainerViewModel, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<DeleteTrainerViewModel?> GetTrainerToDeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, ct: ct);
            if (trainer is null)
            {
                return null;
            }
            var deleteTrainerViewModel = _mapper.Map<DeleteTrainerViewModel>(trainer);
            return deleteTrainerViewModel;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(T => T.Id == id, true , ct );
            if (trainer is null)
            {
                return false;
            }
            var flag = await _sessionRepository.AnyAsync(T => T.TrainerId == id , ct);
            if (flag)
            {
                return false;
            }
            return await _trainerRepository.DeleteAsync(trainer) > 0;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainersWithSessionsAsync(id, ct);
            if (trainer is null)
            {
                return null;
            }
            var trainerDetailsViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerDetailsViewModel;
        }

    }
}
