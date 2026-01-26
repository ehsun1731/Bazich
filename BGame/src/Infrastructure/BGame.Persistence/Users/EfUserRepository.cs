using BGame.Entities.Gamenets;
using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Tools.StringsAndIntegers.StringNormalizer;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Response;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users;

public class EfUserRepository(EfDataContext context) : UserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public void Add(User user)
        => _users.Add(user);

    public async Task<bool> UsernameExists(string username)
        => await _users.AnyAsync(u =>
            !u.IsDeleted && 
            u.Username.ToLower().Trim() == username.ToLower().Trim());

    public async Task<bool> GamerPhoneNumberExists(string phoneNumber)
        => await (from user in _users
            where user.PhoneNumber == phoneNumber  && 
                  !user.IsDeleted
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
        => await _users
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == username
            );
    

    public async Task<bool> IdExists(string id)
        => await _users.AnyAsync(_ => _.Id == id && !_.IsDeleted);

    public async Task<User?> FindByIdAsGamer(string id)
        => await (from user in _users
            where user.Id == id && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user).FirstOrDefaultAsync();

    public async Task<bool> GamerUsernameExists(string username)
        => await (
            from user in _users
            where !user.IsDeleted &&
                  user.Username.ToLower().Trim() ==
                  username.ToLower().Trim()
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();

    public async Task<bool> GamerEmailExists(string email)
        => await (
            from user in _users
            where !user.IsDeleted &&
                  user.Email.ToLower().Trim() ==
                  email.ToLower().Trim()
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();
  

    public async Task<User?> FindById(string id)
        => await _users.FirstOrDefaultAsync(_ => _.Id == id);

    public async Task<bool> GamenetNationalCodeExists(string nationalCode)
        => await (from user in _users
            where user.NationalCode == nationalCode &&
                  !user.IsDeleted
            join gamenet in context.Set<Gamenet>()
                on user.Id equals gamenet.UserId
            where !gamenet.IsDeleted
            select user).AnyAsync();

    public async Task<bool> GamenetPhoneNumberExists(string phoneNumber)
    =>await (from user in _users
        where user.PhoneNumber == phoneNumber &&
              !user.IsDeleted
        join gamenet in context.Set<Gamenet>()
            on user.Id equals gamenet.UserId
        where !gamenet.IsDeleted
        select user).AnyAsync();

    public async Task<bool> GamenetEmailExists(string email)
        => await (
            from user in _users
            where !user.IsDeleted &&
                  user.Email.ToLower().Trim() ==
                  email.ToLower().Trim()
            join gamenet in context.Set<Gamenet>()
                on user.Id equals gamenet.UserId
            where !gamenet.IsDeleted
            select user
        ).AnyAsync();

    public async Task<bool> IdBlocked(string userId)
        => await _users.AnyAsync(_ =>
            _.Id == userId && _.IsBlocked);

    public async Task<User?> FindGamerByUsernameWithRoles(string username)
        => await (
            from user in _users
                .Include(u => u.Roles)
                .ThenInclude(ur => ur.Role)
            where user.Username == username
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            select user
        ).FirstOrDefaultAsync();

    public async Task<User?> FindGamenetByUsernameWithRoles(string username)
        => await (
            from user in _users
                .Include(u => u.Roles)
                .ThenInclude(ur => ur.Role)
            where user.Username == username
            join gamenet in context.Set<Gamenet>()
                on user.Id equals gamenet.UserId
            select user
        ).FirstOrDefaultAsync();

    public async Task<BaseUserInformationDto?> GetUserBasicInfo(string userId)
        => await _users.Where(user => user.Id == userId)
            .Select(user => new BaseUserInformationDto()
            {
                Id = user.Id,
                Username = user.Username,
                PhoneNumber = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Roles = user.Roles.Select(r => r.Role.Title).ToList()
            }).FirstOrDefaultAsync();
}