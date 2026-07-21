using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}