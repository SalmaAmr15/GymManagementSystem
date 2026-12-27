using GymMangmentSystem.Helpers;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMailService
    {
        Task<bool> SendEmailAsync(Email email, CancellationToken ct = default);
    }
}
