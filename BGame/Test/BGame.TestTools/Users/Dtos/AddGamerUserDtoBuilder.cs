using BGame.Services.Users.Contracts.DTOs.Request;

namespace BGame.TestTools.Users.Dtos;

public class AddGamerUserDtoBuilder
{
    private readonly AddGamerUserDto _dto;

    public AddGamerUserDtoBuilder()
    {
        _dto = new AddGamerUserDto()
        {
            Username = "good_batman",
            Password = "get_open_please",
            PhoneNumber = "09175306648",
            Email = "batman@gamil.com",
            FirstName = "bat",
            LastName = "man"
        };
    }

    public AddGamerUserDtoBuilder WithUsername(string username)
    {
        _dto.Username = username;
        return this;
    }

    public AddGamerUserDtoBuilder WithPassword(string password)
    {
        _dto.Password = password;
        return this;
    }

    public AddGamerUserDtoBuilder WithPhoneNumber(string phoneNumber)
    {
        _dto.PhoneNumber = phoneNumber;
        return this;
    }

    public AddGamerUserDtoBuilder WithFirstName(string firstName)
    {
        _dto.FirstName = firstName;
        return this;
    }

    public AddGamerUserDtoBuilder WithLastName(string lastName)
    {
        _dto.LastName = lastName;
        return this;
    }

    public AddGamerUserDtoBuilder WithEmail(string email)
    {
        _dto.Email = email;
        return this;
    }

    public AddGamerUserDto Build()
    {
        return _dto;
    }
}