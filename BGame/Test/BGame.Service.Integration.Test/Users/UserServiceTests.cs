using BGame.Entities.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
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
}