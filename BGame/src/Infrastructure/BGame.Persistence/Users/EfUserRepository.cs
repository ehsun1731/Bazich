using BGame.Entities.Gamers;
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
        => _users.Add(user);

    public async Task<bool> UsernameExists(string username)
        => await _users.AnyAsync(u => !u.IsDeleted && u.Username == username);

    public async Task<bool> GamerPhoneNumberExists(string phoneNumber)
        => await (from user in _users
            where user.PhoneNumber == phoneNumber && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).AnyAsync();

    public async Task<User?> FindById(string userId)
        => await _users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId);

    public async Task<User?> FindByUsernameWithRoles(string username)
        => await _users
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task<bool> IdExists(string userId)
        => await _users.AnyAsync(_ => _.Id == userId);

    public async Task<User?> FindByIdAsGamer(string userId)
        => await (from user in _users
            where user.Id == userId && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).FirstOrDefaultAsync();

    public async Task<bool> GamerUsernameExists(string username)
        => await (from user in _users
            where user.Username == username && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).AnyAsync();

    public async Task<bool> GamerEmailExists(string email)
        => await (from user in _users
            where user.Email == email && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).AnyAsync();
}