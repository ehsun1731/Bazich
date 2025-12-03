using BGame.Entities.Gamenets;
using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Tools.StringsAndIntegers.StringNormalizer;
using BGame.Services.Users.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users;

public class EfUserRepository(EfDataContext context) : UserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public void Add(User user)
        => _users.Add(user);

    public async Task<bool> UsernameExists(string username)
    {
        username = username.NormalizeForCompare();
        return await _users.AnyAsync(u =>
            !u.IsDeleted &&
            u.Username.Trim().ToLower() == username
        );
    }

    public async Task<bool> GamerPhoneNumberExists(string phoneNumber)
        => await (from user in _users
            where user.PhoneNumber == phoneNumber && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).AnyAsync();

    public async Task<User?> FindByIdWithRoleDetails(string id)
        => await _users
            .Include(u => u.Roles)
            .ThenInclude(_=>_.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> FindByUsernameWithRoles(string username)
    {
        username = username.NormalizeForCompare();

        return await _users
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => 
                u.Username.Trim().ToLower() == username
            );
    }

    public async Task<bool> IdExists(string id)
        => await _users.AnyAsync(_ => _.Id == id);

    public async Task<User?> FindByIdAsGamer(string id)
        => await (from user in _users
            where user.Id == id && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).FirstOrDefaultAsync();

    public async Task<bool> GamerUsernameExists(string username)
    {
        username = username.NormalizeForCompare();

        return await (
            from user in _users
            where !user.IsDeleted &&
                  user.Username.Trim().ToLower() == username
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();
    }

    public async Task<bool> GamerEmailExists(string email)
    {
        email = email.NormalizeForCompare();

        return await (
            from user in _users
            where !user.IsDeleted &&
                  user.Email.Trim().ToLower() == email
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();
    }

    public async Task<User?> FindById(string id)
        => await _users.FirstOrDefaultAsync(_ => _.Id == id);

    public async Task<bool> GamenetNationalCodeExists(string nationalCode)
        => await (from user in _users
            where user.NationalCode == nationalCode && !user.IsDeleted
            join gamenet in context.Set<Gamenet>()
                on user.Id equals gamenet.UserId
            where !gamenet.IsDeleted
            select user).AnyAsync();

    public async Task<bool> GamenetPhoneNumberExists(string phoneNumber)
    =>await (from user in _users
        where user.PhoneNumber == phoneNumber && !user.IsDeleted
        join gamenet in context.Set<Gamenet>()
            on user.Id equals gamenet.UserId
        where !gamenet.IsDeleted
        select user).AnyAsync();

    public async Task<bool> GamenetEmailExists(string email)
    {
        email = email.NormalizeForCompare();

        return await (
            from user in _users
            where !user.IsDeleted &&
                  user.Email.Trim().ToLower() == email
            join gamenet in context.Set<Gamenet>()
                on user.Id equals gamenet.UserId
            where !gamenet.IsDeleted
            select user
        ).AnyAsync();
    }
}