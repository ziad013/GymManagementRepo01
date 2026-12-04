using MVC01.ViewModels.Trainers;

namespace MVC01.Services.Intrefaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int TrainerId ,CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model,CancellationToken ct = default);

        Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int TrainerId,CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(int TrainerId,UpdateTrainerViewModel model,CancellationToken ct = default);

        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
