using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Domain.Interfaces;

public interface IDiscrepancyRepository
{
    Task<bool> ExistsOpenAsync(Guid specimenId);

    Task AddAsync(Discrepancy discrepancy);

    Task ResolveAsync(Guid specimenId);

    Task<int> CountOpenAsync(Guid manifestId);

    Task ResolveManifestAsync(Guid manifestId);

    Task SaveChangesAsync();
}