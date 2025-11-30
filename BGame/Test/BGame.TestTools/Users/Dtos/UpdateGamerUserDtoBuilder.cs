using BGame.Services.Users.Contracts.DTOs.Request;

namespace BGame.TestTools.Users.Dtos;

public class UpdateGamerUserDtoBuilder
{
    private readonly UpdateGamerUserDto _dto;

    public UpdateGamerUserDtoBuilder()
    {
        _dto = new UpdateGamerUserDto()
        {
            FirstName = "bat",
            LastName = "man",
            Username = "JokerH8er",
            Email = "b4tm4n@gmail.com",
        };
    }

    public UpdateGamerUserDtoBuilder WithFirstName(string firstName)
    {
        _dto.FirstName = firstName;
        return this;
    }

    public UpdateGamerUserDtoBuilder WitLastName(string lastName)
    {
        _dto.LastName = lastName;
        return this;
    }

    public UpdateGamerUserDtoBuilder WithUsername(string username)
    {
        _dto.Username = username;
        return this;
    }

    public UpdateGamerUserDtoBuilder WithEmail(string email)
    {
        _dto.Email = email;
        return this;
    }

    public UpdateGamerUserDtoBuilder WithAvatar(string? avatar = null)
    {
        _dto.Avatar = avatar ?? "batman-personal-photo";
        return this;
    }

    public UpdateGamerUserDto Build()
    {
        return _dto;
    }
}