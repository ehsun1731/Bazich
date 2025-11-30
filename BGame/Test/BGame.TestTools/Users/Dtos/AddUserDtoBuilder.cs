using BGame.Services.Users.Contracts.DTOs.Request;

namespace BGame.TestTools.Users.Dtos;

public class AddUserDtoBuilder
{
    private readonly AddUserDto _dto;

    public AddUserDtoBuilder()
    {
        _dto = new AddUserDto()
        {
            Username = "good_batman",
            Password = "get_open_please",
            PhoneNumber = "09175306648"
        };
    }

    public AddUserDtoBuilder WithUsername(string username)
    {
        _dto.Username = username;
        return this;
    }

    public AddUserDtoBuilder WithPassword(string password)
    {
        _dto.Password = password;
        return this;
    }

    public AddUserDtoBuilder WithPhoneNumber(string phoneNumber)
    {
        _dto.PhoneNumber = phoneNumber;
        return this;
    }

    public AddUserDtoBuilder WithNationalCode(string? nationalCode = null)
    {
        _dto.NationalCode = nationalCode ?? "2282823206";
        return this;
    }

    public AddUserDtoBuilder WithFirstName(string? firstName = null)
    {
        _dto.FirstName = firstName ?? "bat";
        return this;
    }

    public AddUserDtoBuilder WithLastName(string? lastName = null)
    {
        _dto.LastName = lastName ?? "man";
        return this;
    }

    public AddUserDtoBuilder WithEmail(string? email = null)
    {
        _dto.Email = email ?? "batman@gamil.com";
        return this;
    }

    public AddUserDtoBuilder WithAvatar(string? avatar = null)
    {
        _dto.Email = avatar ?? "batman-blinking-image";
        return this;
    }

    public AddUserDto Build()
    {
        return _dto;
    }
}