using SpecimenCheckinApi.Application.Interfaces;
using System.Security.Claims;

namespace SpecimenCheckinApi.Infrastructure.Authentication;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid LabId =>
        Guid.Parse(
            _httpContextAccessor.HttpContext!.User.FindFirst("labId")!.Value);

    public Guid UserId =>
        Guid.Parse(
            _httpContextAccessor.HttpContext!.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    public string Username =>
        _httpContextAccessor.HttpContext!.User.Identity!.Name!;
}