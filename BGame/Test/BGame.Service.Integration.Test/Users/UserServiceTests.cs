using BGame.Entities.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using BGame.TestTools.Users.Dtos;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BGame.Service.Integration.Test.Users;

public class UserServiceTests : BusinessIntegrationTest
{
    private readonly UserService _sut;
    private readonly Mock<DateTimeService> _dateTimeServiceMock;
    private readonly DateTime _dateTime;

    public UserServiceTests()
    {
        _dateTime = DateTime.UtcNow.TruncateMilliseconds();
        _dateTimeServiceMock = new Mock<DateTimeService>();
        _dateTimeServiceMock.Setup(d => d.Now()).Returns(_dateTime);
        _sut = UserServiceFactory.Generate(
            SetupContext,
            _dateTimeServiceMock.Object);
    }

    [Fact]
    public async Task
        Add_create_and_add_new_user_when_nullables_are_not_null_and_return_userId_properly()
    {
        var dto = new AddUserDtoBuilder()
            .WithEmail()
            .WithFirstName()
            .WithLastName()
            .WithNationalCode()
            .Build();

        var actual = await _sut.Add(dto);

        var expected = await ReadContext.Set<User>().SingleAsync();
        expected.Id.Should().Be(actual);
        expected.Username.Should().Be(dto.Username);
        expected.Password.Should().Be(dto.Password);
        expected.PhoneNumber.Should().Be(dto.PhoneNumber);
        expected.FirstName.Should().Be(dto.FirstName);
        expected.LastName.Should().Be(dto.LastName);
        expected.NationalCode.Should().Be(dto.NationalCode);
        expected.Email.Should().Be(dto.Email);
        expected.CreatedAt.Should().Be(_dateTime);
        expected.UpdatedAt.Should().BeNull();
        expected.Roles.Should().BeEmpty();
        expected.RecoveryOpportunities.Should().BeEmpty();
    }

    [Theory]
    [InlineData(null,"notNull")]
    [InlineData("notNull",null)]
    [InlineData("notNull","angry-batman")]
    [InlineData(null,null)]
    public async Task UpdateGamerUser_update_gamer_user_info_properly(
        string? currentAvatar,string? newAvatar)
    {
        var user = new UserBuilder()
            .WithFirstName()
            .WithLastName()
            .WithEmail()
            .WithAvatar(currentAvatar)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var secondUser = new UserBuilder()
            .Build();
        Save(secondUser);
        var updateUserDto = new UpdateGamerUserDto()
        {
            FirstName = "newFirstName",
            LastName = "newLastName",
            Username = "newUserName",
            Email = "batman@gmail.com",
            Avatar = newAvatar,
        };

        await _sut.UpdateGamerUser(user.Id, updateUserDto);

        var expectedUsers = await ReadContext.Set<User>()
            .Include(u => u.RecoveryOpportunities)
            .Include(u => u.Roles)
            .ToListAsync();
        expectedUsers.Count.Should().Be(2);
        expectedUsers.Should().ContainEquivalentOf(secondUser,
            options => options
                .Excluding(u => u.CreatedAt)
                .Excluding(u => u.UpdatedAt));
        expectedUsers.Should().Contain(u => u.Id == user.Id &&
                                            u.IsDeleted == user.IsDeleted &&
                                            u.IsActive == user.IsActive &&
                                            u.Password == user.Password &&
                                            u.NationalCode == user.NationalCode &&
                                            u.PhoneNumber == user.PhoneNumber &&
                                            u.CreatedAt == user.CreatedAt && 
                                            u.UpdatedAt == _dateTime &&   
                                            u.RecoveryOpportunities.Count == user.RecoveryOpportunities.Count &&
                                            u.Roles.Count == user.Roles.Count &&
                                            u.Email == updateUserDto.Email &&
                                            u.Username == updateUserDto.Username && //User(n)ame?
                                            u.FirstName == updateUserDto.FirstName &&
                                            u.LastName == updateUserDto.LastName);
    }
    
    [Theory]
    [InlineData("anything-except-email")]
    public async Task UpdateGamerUser_throw_InvalidEmailException_when_gamer_user_email_is_not_valid(string invalidEmail)
    {
        var user = new UserBuilder()
            .Build();
        Save(user);
        var updateUserDto = new UpdateGamerUserDto()
        {
            FirstName = "newFirstName",
            LastName = "newLastName",
            Username = "newUserName",
            Email = invalidEmail,
        };

        var expected = async () => await _sut.UpdateGamerUser(user.Id, updateUserDto);
        
        await expected.Should().ThrowExactlyAsync<InvalidEmailException>();
    }
    
    [Theory]
    [InlineData("fakeId")]
    public async Task UpdateGamerUser_throw_UserNotFoundException_when_gamer_user_not_found(string userId)
    {
        var updateUserDto = new UpdateGamerUserDto()
        {
            FirstName = "newFirstName",
            LastName = "newLastName",
            Username = "newUserName",
            Email = "batman@gmail.com"
        };

        var expected = async () => await _sut.UpdateGamerUser(userId, updateUserDto);
        
        await expected.Should().ThrowExactlyAsync<UserNotFoundException>();
    }
    
    [Theory]
    [InlineData("sameUsername")]
    public async Task UpdateGamerUser_throw_UserNameAlreadyExistsException_when_new_gamer_username_already_taken_with_another_gamer_user(
        string username)
    {
        var user = new UserBuilder()
            .WithUsername("firstOne")
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var secondUser = new UserBuilder()
            .WithUsername(username)
            .Build();
        Save(secondUser);
        var secondGamer = new GamerBuilder()
            .WithUserId(secondUser.Id)
            .Build();
            Save(secondGamer);
            var dto = new UpdateGamerUserDtoBuilder()
                .WithUsername(username)
                .Build();

        var expected = async () => await _sut.UpdateGamerUser(user.Id, dto);
        
        await expected.Should().ThrowExactlyAsync<UserNameAlreadyExistsException>();
    }
    
    [Theory]
    [InlineData("notChangedUsername")]
    public async Task UpdateGamerUser_update_gamer_user_when_username_has_not_changed_properly(
        string username)
    {
        var user = new UserBuilder()
            .WithUsername(username)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
            var dto = new UpdateGamerUserDtoBuilder()
                .WithUsername(username)
                .Build();

        var expected = async () => await _sut.UpdateGamerUser(user.Id, dto);

        await expected.Should().NotThrowAsync();
    }
    
    [Theory]
    [InlineData("notChangend@gmail.com")]
    public async Task UpdateGamerUser_throw_EmailAlreadyExistsException_when_new_gamer_user_email_already_taken_with_another_gamer_user(
        string email)
    {
        var user = new UserBuilder()
            .WithEmail("firstEmail")
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var secondUser = new UserBuilder()
            .WithEmail(email)
            .Build();
        Save(secondUser);
        var secondGamer = new GamerBuilder()
            .WithUserId(secondUser.Id)
            .Build();
        Save(secondGamer);
        var dto = new UpdateGamerUserDtoBuilder()
            .WithEmail(email)
            .Build();

        var expected = async () => await _sut.UpdateGamerUser(user.Id, dto);
        
        await expected.Should().ThrowExactlyAsync<EmailAlreadyExistsException>();
    }
    
    [Theory]
    [InlineData("notChhanged@gmail.com")]
    public async Task UpdateGamerUser_update_gamer_user_when_email_has_not_changed_properly(
        string email)
    {
        var user = new UserBuilder()
            .WithEmail(email)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var dto = new UpdateGamerUserDtoBuilder()
            .WithEmail(email)
            .Build();

        var expected = async () => await _sut.UpdateGamerUser(user.Id, dto);

        await expected.Should().NotThrowAsync();
    }
    
}