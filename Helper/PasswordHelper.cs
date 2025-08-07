
using DTOS;
using Microsoft.AspNetCore.Identity;

namespace Helper;

public static class PasswordHelper
{
    public static string HashPassword(string plainPassword)
    {
        var hasher = new PasswordHasher<UserRegisterDto>();
        return hasher.HashPassword(null!, plainPassword); // null porque no necesitas una instancia real para el hash
    }

    public static bool VerifyPassword(string hashedPassword, string plainPassword)
    {
        var hasher = new PasswordHasher<UserRegisterDto>();
        var result = hasher.VerifyHashedPassword(null!, hashedPassword, plainPassword);
        return result == PasswordVerificationResult.Success;
    }
}
