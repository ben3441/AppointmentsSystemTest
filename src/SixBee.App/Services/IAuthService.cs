using SixBee.App.Models;

namespace SixBee.App.Services;

public interface IAuthService
{
    Task<AdminUser?> ValidateCredentialsAsync(string email, string password);
}
