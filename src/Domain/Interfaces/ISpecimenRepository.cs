using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Domain.Interfaces;

public interface ISpecimenRepository
{
    Task<Specimen?> GetByIdAsync(Guid manifestId, Guid specimenId, Guid labId);

    Task UpdateAsync(Specimen specimen);

    Task SaveChangesAsync();
}