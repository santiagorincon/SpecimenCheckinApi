using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Domain.Interfaces;

public interface IManifestRepository
{
    Task<List<Manifest>> GetByLabAsync(Guid labId);

    Task<Manifest?> GetByIdAsync(Guid manifestId, Guid labId);

    Task UpdateAsync(Manifest manifest);

    Task SaveChangesAsync();
}