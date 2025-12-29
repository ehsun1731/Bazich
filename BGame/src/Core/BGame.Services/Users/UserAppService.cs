using System.Security.Cryptography;
using BGame.Entities.Users;
using BGame.Entities.Users.Roles;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Tools.StringsAndIntegers.RandomGenerator;
using BGame.Services.Common.Tools.StringsAndIntegers.StringValidator;
using BGame.Services.Common.Tools.UpdateExtentions;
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
    public async Task<string> AddGamerUser(AddGamerUserDto dto)
    {
        StopIfEmailIsNotValid(dto.Email);
        StopIfPhoneNumberIsNotValid(dto.PhoneNumber);
        await StopIfUsernameAlreadyExists(dto.Username);
        await StopIfGamerEmailAlreadyExistsException(dto.Email);
        await StopIfPhoneNumberAlreadyExists(dto.PhoneNumber);
        
        var inviteCode = RandomStringGenerator.InviteCode(
                dto.PhoneNumber.Substring(dto.PhoneNumber.Length - 2));
        
        var user = new User
        {
            Username = dto.Username,
            Password = dto.Password,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            CreatedAt = dateTimeService.Now(),
            InviteCode = inviteCode
        };

        repository.Add(user: user);
        await unitOfWork.Save();

        return user.Id;
    }

    public async Task<BaseUserInformationDto> AddGamerRole(string id)
    {
        var user = await repository.FindByIdWithRoleDetails(id);
        var gamerRole = await roleRepository.FindGamerRoleId();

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
            Roles = user.Roles.Select(r => r.Role.Title).ToList()
        };
    }

    public async Task<FindUserResponseDto> FindByUsername(string username)
    {
        var user = await repository
            .FindByUsernameWithRoles(username);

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

    public async Task<BaseUserInformationDto> AddGamenetRole(string id, long gamenetId)
    {
        var user = await repository.FindByIdWithRoleDetails(id);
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
            GamenetId = gamenetId.ToString(),
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = user.Roles.Select(r => r.Role.Title).ToList()
        };
    }

    public async Task UpdateGamerUser(string userId, UpdateGamerUserDto dto)
    {
        StopIfEmailIsNotValid(dto.Email);
        var user = await repository.FindByIdAsGamer(userId);
        StopIfUserNotFound(user);
        if (user!.Username != dto.Username)
           await StopIfGamerUserNameAlreadyExists(dto.Username);
        if (user.Email != dto.Email)
           await StopIfGamerEmailAlreadyExistsException(dto.Email);
        

        var isUpdated = false;
        isUpdated |= UpdateExtensions.SetIfChanged(user.Username,
            dto.Username, v => user.Username = v);
        isUpdated |= UpdateExtensions.SetIfChanged(user.Avatar, dto.Avatar,
            v => user.Avatar = v);
        isUpdated |= UpdateExtensions.SetIfChanged(user.Email, dto.Email,
            v => user.Email = v);
        isUpdated |= UpdateExtensions.SetIfChanged(user.FirstName,
            dto.FirstName,
            v => user.FirstName = v);
        isUpdated |= UpdateExtensions.SetIfChanged(user.LastName, dto.LastName,
            v => user.LastName = v);
        if (isUpdated)
        {
            user.UpdatedAt = dateTimeService.Now();
            await unitOfWork.Save();
        }
    }

    public async Task CompleteProfile(string id)
    {
        var user = await repository.FindById(id);
        StopIfUserNotFound(user);

        user!.IsComplete = true;

        await unitOfWork.Save();
    }

    public async Task<string> AddGamenetUser(AddGamenetUserDto dto)
    {
        StopIfEmailIsNotValid(dto.Email);
        StopIfPhoneNumberIsNotValid(dto.PhoneNumber);
        StopIfNationalCodeIsNotValid(dto.NationalCode);
        await StopIfUsernameAlreadyExists(dto.Username);
        await StopIfGamenetPhoneNumberAlreadyExists(dto.PhoneNumber);
        await StopIfGamenetNationalCodeIsAlreadyExists(dto.NationalCode);
        await StopIfGamenetEmailAlreadyExists(dto.Email);
        
        var inviteCode = RandomStringGenerator.InviteCode(
            dto.PhoneNumber.Substring(dto.PhoneNumber.Length - 2));

        var gamenetUser = new User()
        {
            Username = dto.Username,
            Password = dto.Password,
            PhoneNumber = dto.PhoneNumber,
            InviteCode = inviteCode,
            NationalCode = dto.NationalCode,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            CreatedAt = dateTimeService.Now(),
        };

        repository.Add(user: gamenetUser);
        await unitOfWork.Save();

        return gamenetUser.Id;
    }

    public async Task<BaseUserInformationWithHashedPasswordDto> 
        CreateGamerBasicInfoWithHashedPassword(string username, string password)
    {
        var user = await repository.FindGamerByUsernameWithRoles(username);
        StopIfUserNotFound(user);
        return new BaseUserInformationWithHashedPasswordDto()
        {
            Id = user!.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            HashedPassword = user.Password,
            Roles = user.Roles.Select(r => r.Role.Title).ToList()
        };
    }

    public async Task<BaseUserInformationWithHashedPasswordDto> CreateGamenetBasicInfoWithHashedPassword(string username,
        string password)
    {
        var user = await repository.FindGamenetByUsernameWithRoles(username);
        StopIfUserNotFound(user);
        return new BaseUserInformationWithHashedPasswordDto()
        {
            Id = user!.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            HashedPassword = user.Password,
            Roles = user.Roles.Select(r => r.Role.Title).ToList()
        };
    }

    private async Task StopIfGamenetPhoneNumberAlreadyExists(string phoneNumber)
        => _ = await repository.GamenetPhoneNumberExists(phoneNumber)
            ? throw new PhoneNumberAlreadyExistsException()
            : true;
    
    private async Task StopIfGamenetEmailAlreadyExists(string email)
        => _ = await repository.GamenetEmailExists(email)
            ? throw new EmailAlreadyExistsException()
            : true;
    
    private async Task StopIfGamenetNationalCodeIsAlreadyExists(string nationalCode)
        => _ = await repository.GamenetNationalCodeExists(nationalCode)
            ? throw new NationalCodeAlreadyExistsException()
            : true;
    
    private void StopIfNationalCodeIsNotValid(string nationalCode)
        => _ = !nationalCode.IsValidIrNationalId()
            ? throw new InvalidNationalCodeException()
            : true;

    private void StopIfPhoneNumberIsNotValid(string phoneNumber)
        => _ = !phoneNumber.IsValidIrPhoneNumber()
            ? throw new InvalidPhoneNumberException()
            : true;

    private async Task StopIfGamerEmailAlreadyExistsException(string email)
        => _ = await repository.GamerEmailExists(email)
            ? throw new EmailAlreadyExistsException()
            : true;

    private async Task StopIfGamerUserNameAlreadyExists(string username)
        => _ = await repository.GamerUsernameExists(username)
            ? throw new UsernameAlreadyExistsException()
            : true;

    private void StopIfEmailIsNotValid(string email)
        => _ = !email.IsValidEmail()
            ? throw new InvalidEmailException()
            : true;

    private void StopIfUserNotFound(User? user)
        => _ = user is null
            ? throw new UserNotFoundException()
            : true;
    
    
    private async Task StopIfUsernameAlreadyExists(string username)
    {
        if (await repository.UsernameExists(username))
            throw new UsernameAlreadyExistsException();
    }
    
    
    private async Task StopIfPhoneNumberAlreadyExists(string phoneNumber)
    {
        if (await repository.GamerPhoneNumberExists(phoneNumber))
            throw new PhoneNumberAlreadyExistsException();
    }
}