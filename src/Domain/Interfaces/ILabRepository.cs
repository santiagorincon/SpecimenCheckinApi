using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Domain.Interfaces;
public interface ILabRepository
{
    Task<List<Lab>> GetAllAsync();

    Task<Lab?> GetByIdAsync(Guid id);

    Task AddAsync(Lab lab);

    Task UpdateAsync(Lab lab);

    Task SaveChangesAsync();
}
