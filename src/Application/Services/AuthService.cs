using SpecimenCheckinApi.Application.Exceptions;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Application.DTOs.Auth;
using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Interfaces;

namespace SpecimenCheckinApi.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ILabRepository _labRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        ILabRepository labRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _labRepository = labRepository;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        if (await _userRepository.UsernameExistsAsync(username))
        {
            throw new BadRequestException("Username already exists.");
        }

        if (!Guid.TryParse(request.LabId, out var labId))
        {
            throw new BadRequestException("Invalid LabId.");
        }

        var lab = await _labRepository.GetByIdAsync(labId);
        if (lab == null)
        {
            throw new BadRequestException("Invalid LabId.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Username = username,
            LabId = labId,
            PasswordHash = _passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByUsernameAsync(username);

        if (user is null)
            throw new UnauthorizedException("Invalid username or password.");

        var validPassword = _passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!validPassword)
            throw new UnauthorizedException("Invalid username or password.");

        user.LastLogin = DateTime.UtcNow;

        await _userRepository.SaveChangesAsync();

        return new LoginResponse
        {
            Token = _jwtService.GenerateToken(user),
            Expiration = DateTime.UtcNow.AddMinutes(60)
        };
    }
}