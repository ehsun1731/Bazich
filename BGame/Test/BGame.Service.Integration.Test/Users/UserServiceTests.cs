using BGame.Entities.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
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

    [Fact]
    public async Task Update_update_user_info_properly()
    {
        var user = new UserBuilder()
            .Build();
        Save(user);
        var fakeUser = new UserBuilder()
            .Build();
        Save(fakeUser);
        var updateUserDto = new UpdateUserDto()
        {
            FirstName = "newFirstName",
            LastName = "newLastName",
            UserName = "newUserName",
            Email = "newEmail",
        };

        await _sut.Update(updateUserDto, user.Id);

        var expectedUsers = await ReadContext.Set<User>()
            .Include(user => user.RecoveryOpportunities)
            .Include(user => user.Roles)
            .ToListAsync();
        expectedUsers.Count.Should().Be(2);
        expectedUsers.Should().ContainEquivalentOf(fakeUser,
            options => options
                .Excluding(u => u.CreatedAt)
                .Excluding(u => u.UpdatedAt));
        expectedUsers.Should().Contain(u => u.Id == user.Id &&
                                            u.IsDeleted == user.IsDeleted &&
                                            u.IsActive == user.IsActive &&
                                            u.Password == user.Password &&
                                            u.NationalCode == user.NationalCode &&
                                            u.PhoneNumber == user.PhoneNumber &&
                                            //   u.CreatedAt == user.CreatedAt && 
                                            //  u.UpdatedAt == user.UpdatedAt &&   
                                            u.RecoveryOpportunities.Count == user.RecoveryOpportunities.Count &&
                                            u.Roles.Count == user.Roles.Count &&
                                            u.Email == updateUserDto.Email &&
                                            u.Username == updateUserDto.UserName && //User(n)ame?
                                            u.FirstName == updateUserDto.FirstName &&
                                            u.LastName == updateUserDto.LastName);
    }
    [Theory]
    [InlineData("fakeId")]
    public async Task Update_throw_GamerNotFoundException_when_gamer_not_found(string gamerId)
    {
        var updateUserDto = new UpdateUserDto()
        {
            FirstName = "newFirstName",
            LastName = "newLastName",
            UserName = "newUserName",
            Email = "newEmail",
        };

        var expected = async () => await _sut.Update(updateUserDto, gamerId);
        
        await expected.Should().ThrowExactlyAsync<UserNotFoundException>();
    }
    
}