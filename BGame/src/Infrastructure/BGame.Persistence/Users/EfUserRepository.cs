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
        =>  context.Set<User>().Add(user);
    
    public async Task<bool> IsExistByUsername(string username)
    {
        return await context.Set<User>()
            .AnyAsync(u => u.Username == username);
    }

    public async Task<Role> FindGamerRole()
        => await context.Set<Role>()
            .Where(r => r.Title == "Gamer")
            .FirstAsync();
    

    public async Task<bool> IsExistByPhoneNumber(string phoneNumber)
    {
        return await context.Set<User>()
            .Where(u => u.IsDeleted == false)
            .AnyAsync(u => u.PhoneNumber == phoneNumber);
    }

    public async Task<User?> FindById(string userId)
    {
        return await context.Set<User>()
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }
    
    public async Task<User?> FindByUsername(string username)
    {
        return await context.Set<User>()
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<Role> FindGamenetRole()
        => await context.Set<Role>()
            .Where(r => r.Title == "Gamenet")
            .FirstAsync();

}