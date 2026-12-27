using GymMangmentSystem.ViewModels.Sessions;

namespace GymMangmentSystem.Services.Interface
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<string?> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default);

        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
    }
}
