using MVC01.ViewModels.Sessions;

namespace MVC01.Services.Intrefaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(string? search = null, CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<TrainerDropdownViewModel>> GetTrainersDropdownAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model,CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(UpdateSessionViewModel model, CancellationToken ct = default);
        Task<DeleteSessionViewModel?> GetSessionForDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);

    }
}
