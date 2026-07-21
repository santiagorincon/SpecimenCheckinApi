namespace SpecimenCheckinApi.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    Guid LabId { get; }
    string Username { get; }
}