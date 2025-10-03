using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Entities.Users.UserRoles;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users;

public class EfUserRepository(EfDataContext context) : UserRepository
{
    public void Add(User user)
        =>  context.Set<User>().Add(entity: user);
    
    public async Task<bool> IsExistByUsername(string username)
    {
        return await context.Set<User>()
            .AnyAsync(predicate: u => u.Username == username);
    }

    public async Task<Role> FindGamerRole()
        => await context.Set<Role>()
            .Where(predicate: r => r.Title == "Gamer")
            .FirstAsync();
    

    public async Task<bool> IsExistByPhoneNumber(string phoneNumber)
    {
        return await context.Set<User>()
            .Where(predicate: u => u.IsDeleted == false)
            .AnyAsync(predicate: u => u.PhoneNumber == phoneNumber);
    }

    public async Task<User?> FindById(string userId)
    {
        return await context.Set<User>()
            .Include(navigationPropertyPath: u => u.Roles)
            .FirstOrDefaultAsync(predicate: u => u.Id == userId);
    }
    
    public async Task<User?> FindByUsername(string username)
    {
        return await context.Set<User>()
            .Include(navigationPropertyPath: u => u.Roles)
            .ThenInclude(navigationPropertyPath: ur => ur.Role)
            .FirstOrDefaultAsync(predicate: u => u.Username == username);
    }

    public async Task<Role> FindGamenetRole()
        => await context.Set<Role>()
            .Where(predicate: r => r.Title == "Gamenet")
            .FirstAsync();

}