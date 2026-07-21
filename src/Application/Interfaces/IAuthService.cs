using SpecimenCheckinApi.Application.DTOs.Auth;

namespace SpecimenCheckinApi.Application.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);

    Task<LoginResponse> LoginAsync(LoginRequest request);
}