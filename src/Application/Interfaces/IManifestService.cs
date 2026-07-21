using SpecimenCheckinApi.Application.DTOs;

namespace SpecimenCheckinApi.Application.Interfaces;

public interface IManifestService
{
    Task<List<ManifestDto>> GetManifests(Guid labId);

    Task<ManifestDetailDto?> GetManifest(Guid manifestId, Guid labId);

    Task ReceiveSpecimen(Guid manifestId, Guid specimenId, Guid labId);

    Task FlagSpecimen(Guid manifestId, Guid specimenId, Guid labId);

    Task CloseManifest(Guid manifestId, Guid labId);
}