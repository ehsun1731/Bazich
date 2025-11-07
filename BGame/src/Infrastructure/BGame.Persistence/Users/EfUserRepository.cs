using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users;

public class EfUserRepository(EfDataContext context) : UserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();
    public void Add(User user)
        =>  _users.Add(entity: user);
    
    public async Task<bool> IsExistByUsername(string username)
    {
        return await _users
            .AnyAsync(predicate: u => u.Username == username);
    }

    public async Task<bool> IsExistByPhoneNumber(string phoneNumber)
    {
        return await _users
            .Where(predicate: u => u.IsDeleted == false)
            .AnyAsync(predicate: u => u.PhoneNumber == phoneNumber);
    }

    public async Task<User?> FindById(string userId)
    {
        return await _users
            .Include(navigationPropertyPath: u => u.Roles)
            .FirstOrDefaultAsync(predicate: u => u.Id == userId);
    }
    
    public async Task<User?> FindByUsername(string username)
    {
        return await _users
            .Include(navigationPropertyPath: u => u.Roles)
            .ThenInclude(navigationPropertyPath: ur => ur.Role)
            .FirstOrDefaultAsync(predicate: u => u.Username == username);
    }


    public async Task<bool> ExistsById(string userId)
        => await _users.AnyAsync(_ => _.Id == userId);
}