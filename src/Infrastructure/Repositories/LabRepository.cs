using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Data;

namespace SpecimenCheckinApi.Infrastructure.Repositories;

public class LabRepository : ILabRepository
{
    private readonly AppDbContext _context;

    public LabRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Lab>> GetAllAsync()
    {
        return await _context.Labs
            .OrderBy(l => l.Name)
            .ToListAsync();
    }

    public async Task<Lab?> GetByIdAsync(Guid id)
    {
        return await _context.Labs
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task AddAsync(Lab lab)
    {
        await _context.Labs.AddAsync(lab);
    }

    public Task UpdateAsync(Lab lab)
    {
        _context.Labs.Update(lab);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}