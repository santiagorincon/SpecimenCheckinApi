using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Data;

namespace SpecimenCheckinApi.Infrastructure.Repositories;

public class ManifestRepository : IManifestRepository
{
    private readonly AppDbContext _context;

    public ManifestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Manifest>> GetByLabAsync(Guid labId)
    {
        return await _context.Manifests
        .Include(m => m.Specimens)
        .Include(m => m.Discrepancies)
        .Where(m => m.LabId == labId)
        .ToListAsync();
    }

    public async Task<Manifest?> GetByIdAsync(Guid manifestId, Guid labId)
    {
        return await _context.Manifests
            .Include(x => x.Specimens)
            .Include(x => x.Discrepancies)
            .FirstOrDefaultAsync(x =>
                x.Id == manifestId &&
                x.LabId == labId);
    }

    public Task UpdateAsync(Manifest manifest)
    {
        _context.Manifests.Update(manifest);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}