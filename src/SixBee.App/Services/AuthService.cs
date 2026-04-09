using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SixBee.App.Data;
using SixBee.App.Models;

namespace SixBee.App.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<AdminUser> _passwordHasher = new();

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AdminUser?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _db.AdminUsers
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
