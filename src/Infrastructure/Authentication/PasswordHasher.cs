using Microsoft.AspNetCore.Identity;
using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Infrastructure.Authentication;

public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(new User(), password);
    }

    public bool Verify(string password, string hash)
    {
        var result = _hasher.VerifyHashedPassword(
            new User(),
            hash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}