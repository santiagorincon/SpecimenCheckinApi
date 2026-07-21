using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Enums;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Data;

namespace SpecimenCheckinApi.Infrastructure.Repositories;

public class DiscrepancyRepository : IDiscrepancyRepository
{
    private readonly AppDbContext _context;

    public DiscrepancyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsOpenAsync(Guid specimenId)
    {
        return await _context.Discrepancies.AnyAsync(x =>
            x.SpecimenId == specimenId &&
            x.Status == DiscrepancyStatus.Open);
    }

    public async Task<int> CountOpenAsync(Guid manifestId)
    {
        return await _context.Discrepancies.CountAsync(x =>
            x.ManifestId == manifestId &&
            x.Status == DiscrepancyStatus.Open);
    }

    public async Task AddAsync(Discrepancy discrepancy)
    {
        await _context.Discrepancies.AddAsync(discrepancy);
    }

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();

    public async Task ResolveAsync(Guid specimenId)
    {
        var discrepancy = await _context.Discrepancies.FirstOrDefaultAsync(x =>
            x.SpecimenId == specimenId &&
            x.Status == DiscrepancyStatus.Open);

        if(discrepancy != null)
        {
            discrepancy.Status = DiscrepancyStatus.Resolved;
        }
    }

    public async Task ResolveManifestAsync(Guid manifestId)
    {
        await _context.Discrepancies.Where(x =>
            x.ManifestId == manifestId &&
            x.Status == DiscrepancyStatus.Open)
            .ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.Status, DiscrepancyStatus.Resolved));
    }
}