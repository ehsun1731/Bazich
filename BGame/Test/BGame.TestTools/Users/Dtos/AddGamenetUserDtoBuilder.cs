using BGame.Services.Users.Contracts.DTOs.Request;

namespace BGame.TestTools.Users.Dtos;

public class AddGamenetUserDtoBuilder
{
    private readonly AddGamenetUserDto _dto;

    public AddGamenetUserDtoBuilder()
    {
        _dto = new AddGamenetUserDto()
        {
            Username = "tigers2vt",
            Password = "123123",
            PhoneNumber = "09171234567",
            NationalCode = "3380435295",
            Email = "ehsan@gamil.com",
            FirstName = "ehsan",
            LastName = "kar"
        };
    }

    public AddGamenetUserDtoBuilder WithUsername(string username)
    {
        _dto.Username = username;
        return this;
    }

    public AddGamenetUserDtoBuilder WithPassword(string password)
    {
        _dto.Password = password;
        return this;
    }

    public AddGamenetUserDtoBuilder WithPhoneNumber(string phoneNumber)
    {
        _dto.PhoneNumber = phoneNumber;
        return this;
    }
    public AddGamenetUserDtoBuilder WithNationalCode(string nationalCode)
    {
        _dto.NationalCode = nationalCode;
        return this;
    }

    public AddGamenetUserDtoBuilder WithFirstName(string firstName)
    {
        _dto.FirstName = firstName;
        return this;
    }

    public AddGamenetUserDtoBuilder WithLastName(string lastName)
    {
        _dto.LastName = lastName;
        return this;
    }

    public AddGamenetUserDtoBuilder WithEmail(string email)
    {
        _dto.Email = email;
        return this;
    }

    public AddGamenetUserDto Build()
    {
        return _dto;
    }
}