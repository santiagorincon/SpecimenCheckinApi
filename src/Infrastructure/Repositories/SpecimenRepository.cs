using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Data;

namespace SpecimenCheckinApi.Infrastructure.Repositories;

public class SpecimenRepository : ISpecimenRepository
{
    private readonly AppDbContext _context;

    public SpecimenRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Specimen?> GetByIdAsync(
        Guid manifestId,
        Guid specimenId,
        Guid labId)
    {
        return await _context.Specimens
            .Include(x => x.Manifest)
            .FirstOrDefaultAsync(x =>
                x.Id == specimenId &&
                x.ManifestId == manifestId &&
                x.Manifest.LabId == labId);
    }

    public Task UpdateAsync(Specimen specimen)
    {
        _context.Specimens.Update(specimen);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}