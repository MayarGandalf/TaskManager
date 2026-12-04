using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Data.Repositories;

/// <summary>
/// Реализация репозитория пользователей на EF Core.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    /// <summary>Создаёт репозиторий, использующий указанный контекст.</summary>
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<User?> GetByIdAsync(int id) => await _context.Users.FirstOrDefaultAsync(user => user.Id == id);

    /// <inheritdoc/>
    public async Task<User?> GetByEmailAsync(string email) => await _context.Users.FirstOrDefaultAsync(user => user.Email == email);

    /// <inheritdoc/>
    public async Task<bool> ExistsByEmailAsync(string email) => await _context.Users.AnyAsync(user => user.Email == email);

    /// <inheritdoc/>
    public async Task AddAsync(User user) => await _context.Users.AddAsync(user);

    /// <inheritdoc/>
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}