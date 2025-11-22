using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;
using BGame.Services.Users.Exceptions;
using BGame.Services.Users.Roles.Contracts;

namespace BGame.Services.Users;

public class UserAppService(
    UnitOfWork unitOfWork,
    DateTimeService dateTimeService,
    UserRepository repository,
    RoleRepository roleRepository) : UserService
{
    public async Task<string> Add(AddUserDto dto)
    {
        await StopIfUsernameIsDuplicate(dto.Username);
        await StopIfPhoneNumberIsDuplicate(dto.PhoneNumber);
        var user = new User
        {
            Username = dto.Username,
            Password = dto.Password,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            CreatedAt = dateTimeService.Now(),
            NationalCode = dto.NationalCode
        };


        repository.Add(user: user);
        await unitOfWork.Save();

        return user.Id;
    }

    private async Task StopIfPhoneNumberIsDuplicate(string phoneNumber)
    {
        if (await repository.IsExistByPhoneNumber(phoneNumber))
            throw new DuplicatePhoneNumberException();
    }

    public async Task<BaseUserInformationDto> AddGamerRole(string userId)
    {
        var user = await repository.FindById(userId);
        var gamerRole = await roleRepository.FindGamerRole();

        user!.Roles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = gamerRole.Id
        });

        await unitOfWork.Save();

        return new BaseUserInformationDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = user.Roles.Select(selector: r => r.Role.Title).ToList()
        };
    }

    private async Task StopIfUsernameIsDuplicate(string username)
    {
        if (await repository.IsExistByUsername(username: username))
            throw new DuplicateUsernameException();
    }

    public async Task<FindUserResponseDto> FindByUsername(string username)
    {
        var user = await repository
            .FindByUsername(username: username);


        return new FindUserResponseDto
        {
            UserId = user?.Id,
            FirstName = user?.FirstName,
            LastName = user?.LastName,
            PhoneNumber = user?.PhoneNumber,
            Roles = user != null
                ? user.Roles.Select(selector: r => r.Role.Title).ToList()
                : new List<string>(),
            IsExist = user != null,
            Password = user?.Password
        };
    }

    public async Task<BaseUserInformationDto> AddGamenetRole(string userId)
    {
        var user = await repository.FindById(userId: userId);
        var gamenetRole = await roleRepository.FindGamenetRole();

        user!.Roles.Add(item: new UserRole
        {
            UserId = user.Id,
            RoleId = gamenetRole.Id
        });

        await unitOfWork.Save();

        return new BaseUserInformationDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = user.Roles.Select(selector: r => r.Role.Title).ToList()
        };
    }

    public async Task Update(UpdateUserDto updateUserDto, string userId)
    {
        await StopIfUserIdNotFound(userId);
        var user = await repository.FindById(userId);
        
        user.Username = updateUserDto.UserName;
        user.Email = updateUserDto.Email;
        user.FirstName = updateUserDto.FirstName;
        user.LastName = updateUserDto.LastName;
        user.UpdatedAt = dateTimeService.UtcNow();
        
        await unitOfWork.Save();
    }

    private async Task StopIfUserIdNotFound(string userId)
        => _ = !await repository.ExistsById(userId)
            ? throw new UserNotFoundException()
            : true;
}