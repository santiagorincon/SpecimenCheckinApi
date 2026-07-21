using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Data;

namespace SpecimenCheckinApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        username = username.Trim().ToLowerInvariant();
        return await _context.Users
            .Include(x => x.Lab)
            .FirstOrDefaultAsync(x => x.Username == username);
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .Include(x => x.Lab)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(x => x.Username == username);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}