using BGame.Entities.Users;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using BGame.TestTools.Users.Dtos;
using BGame.TestTools.Users.Roles;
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
        AddGamerUser_create_and_add_new_user_when_nullables_are_not_null_and_return_userId_properly()
    {
        var email="test@test.com";
        var phoneNumber = "09003121380";
        var role = new RoleBuilder()
            .WithTitle("Gamer")
            .Build();
        Save(role);
        var user = new UserBuilder()
            .WithEmail(email)
            .WithPhoneNumber(phoneNumber)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        var dto = new AddGamerUserDtoBuilder()
            .WithEmail(email)
            .WithPhoneNumber(phoneNumber)
            .Build();

        var result = await _sut.AddGamerUser(dto);

        var expected = await ReadContext.Set<User>()
            .Include(_ => _.Roles)
            .ThenInclude(_=>_.Role)
            .Include(_ => _.RecoveryOpportunities)
            .ToListAsync();
        expected.Should().HaveCount(2);
        var expectedUser=expected.First(_=>_.Id == result);
        expectedUser.Id.Should().Be(result);
        expectedUser.Username.Should().Be(dto.Username);
        expectedUser.Password.Should().Be(dto.Password);
        expectedUser.PhoneNumber.Should().Be(dto.PhoneNumber);
        expectedUser.FirstName.Should().Be(dto.FirstName);
        expectedUser.LastName.Should().Be(dto.LastName);
        expectedUser.NationalCode.Should().BeNull();
        expectedUser.Email.Should().Be(dto.Email);
        expectedUser.Avatar.Should().BeNull();
        expectedUser.IsDeleted.Should().BeFalse();
        expectedUser.IsActive.Should().BeTrue();
        expectedUser.CreatedAt.Should().Be(_dateTime);
        expectedUser.UpdatedAt.Should().BeNull();
        expectedUser.IsComplete.Should().BeFalse();
        expectedUser.RecoveryOpportunities.Should().BeEmpty();
    }

    [Theory]
    [InlineData("anything-except-email")]
    public async Task
        AddGamerUser_throw_InvalidEmailException_when_gamer_user_email_is_not_valid(
            string invalidEmail)
    {
        var dto = new AddGamerUserDtoBuilder()
            .WithEmail(invalidEmail)
            .Build();
        
        var expected = async () => await _sut.AddGamerUser(dto);

        await expected.Should().ThrowExactlyAsync<InvalidEmailException>();
    }

    [Theory]
    [InlineData("not-phone-number")]
    [InlineData("1111111")]
    [InlineData("123123123")]
    [InlineData("0917")]
    [InlineData("0917123456")]
    public async Task
        AddGamerUser_throw_InvalidPhoneNumberException_when_gamer_user_phoneNumber_is_not_valid(
            string invalidPhoneNumber)
    {
        var dto = new AddGamerUserDtoBuilder()
            .WithPhoneNumber(invalidPhoneNumber)
            .Build();
        
        var expected = async () => await _sut.AddGamerUser(dto);

        await expected.Should().ThrowExactlyAsync<InvalidPhoneNumberException>();
    }
    
    [Theory]
    [InlineData("same-username")]
    public async Task
        AddGamerUser_throw_UsernameAlreadyExistsException_when_username_already_exists(
            string sameUsername)
    {
        var user = new UserBuilder()
            .WithUsername(sameUsername)
            .Build();
        Save(user);
        var dto = new AddGamerUserDtoBuilder()
            .WithUsername(sameUsername)
            .Build();
        
        var expected = async () => await _sut.AddGamerUser(dto);

        await expected.Should().ThrowExactlyAsync<UsernameAlreadyExistsException>();
    }

    [Theory]
    [InlineData("09332632293")]
    public async Task
        AddGamerUser_throw_PhoneNumberAlreadyExistsException_when_phoneNumber_already_exists(
            string samePhoneNumber)
    {
        var user = new UserBuilder()
            .WithPhoneNumber(samePhoneNumber)
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var dto = new AddGamerUserDtoBuilder()
            .WithPhoneNumber(samePhoneNumber)
            .Build();

        var expected = async () => await _sut.AddGamerUser(dto);

        await expected.Should()
            .ThrowExactlyAsync<PhoneNumberAlreadyExistsException>();
    }
    
    [Theory]
    [InlineData("design.not.exist@gmail.com")]
    public async Task
        AddGamerUser_throw_EmailAlreadyExistsException_when_email_already_exists(
            string sameEmail)
    {
        var user = new UserBuilder()
            .WithEmail(sameEmail)
            .Build();
        Save(user);
        var gamer=new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);
        var dto = new AddGamerUserDtoBuilder()
            .WithEmail(sameEmail)
            .Build();
        
        var expected = async () => await _sut.AddGamerUser(dto);

        await expected.Should().ThrowExactlyAsync<EmailAlreadyExistsException>();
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
        var updateUserDto = new UpdateGamerUserDtoBuilder()
            .WithAvatar(newAvatar)
            .Build();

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
        var updateUserDto = new UpdateGamerUserDtoBuilder()
            .WithEmail(invalidEmail)
            .Build();

        var expected = async () => await _sut.UpdateGamerUser(user.Id, updateUserDto);
        
        await expected.Should().ThrowExactlyAsync<InvalidEmailException>();
    }
    
    [Theory]
    [InlineData("fakeId")]
    public async Task UpdateGamerUser_throw_UserNotFoundException_when_gamer_user_not_found(string userId)
    {
        var updateUserDto = new UpdateGamerUserDtoBuilder().Build();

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
        
        await expected.Should().ThrowExactlyAsync<UsernameAlreadyExistsException>();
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

    [Fact]
    public async Task
        CompleteProfile_change_isComplete_status_to_true_properly()
    {
        var user = new UserBuilder()
            .WithIsCompleted(true)
            .Build();
        Save(user);

        await _sut.CompleteProfile(user.Id);

        var expected = await ReadContext.Set<User>().SingleAsync();
        expected.IsComplete.Should().BeTrue();
    }

    [Theory]
    [InlineData("fake-user-id")]
    public async Task
        CompleteProfile_throw_UserNotFoundException_when_userId_not_exists(string fakeUserId)
    {
        var expected = () => _sut.CompleteProfile(fakeUserId);

        await expected.Should().ThrowExactlyAsync<UserNotFoundException>();
    }

    [Fact]
    public async Task
        AddGamenetUser_should_add_gamenet_user_when_nullables_are_not_null_and_return_userId_properly()
    {
        var dto = new AddGamenetUserDtoBuilder()
            .WithNationalCode("3380435295")
            .WithEmail("123@gmail.com")
            .WithFirstName("ehsan")
            .WithLastName("kar")
            .Build();

        var result = await _sut.AddGamenetUser(dto);

        var expected = await ReadContext.Set<User>()
            .Include(_ => _.Roles)
            .ThenInclude(_=>_.Role)
            .Include(_ => _.RecoveryOpportunities)
            .SingleAsync();
        expected.Id.Should().Be(result);
        expected.Username.Should().Be(dto.Username);
        expected.Password.Should().Be(dto.Password);
        expected.PhoneNumber.Should().Be(dto.PhoneNumber);
        expected.Email.Should().Be(dto.Email);
        expected.FirstName.Should().Be(dto.FirstName);
        expected.LastName.Should().Be(dto.LastName);
        expected.NationalCode.Should().Be(dto.NationalCode);
        expected.Avatar.Should().BeNull();
        expected.IsDeleted.Should().BeFalse();
        expected.IsActive.Should().BeTrue();
        expected.CreatedAt.Should().Be(_dateTime);
        expected.UpdatedAt.Should().BeNull();
        expected.IsComplete.Should().BeFalse();
        expected.RecoveryOpportunities.Should().BeEmpty();
    }
    [Theory]
    [InlineData("invalid-email-address")]
    public async Task
        AddGamenetUser_throw_InvalidEmailException_when_gamenet_user_email_is_not_valid(
            string invalidEmail)
    {
        var dto = new AddGamenetUserDtoBuilder()
            .WithEmail(invalidEmail)
            .Build();
        
        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should().ThrowExactlyAsync<InvalidEmailException>();
    }
    [Theory]
    [InlineData("not-phone-number")]
    [InlineData("1111111")]
    [InlineData("123123123")]
    [InlineData("0917")]
    [InlineData("0917123456")]
    public async Task
        AddGamenetUser_throw_InvalidPhoneNumberException_when_gamenet_user_phoneNumber_is_not_valid(
            string invalidPhoneNumber)
    {
        var dto = new AddGamenetUserDtoBuilder()
            .WithPhoneNumber(invalidPhoneNumber)
            .Build();
        
        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should().ThrowExactlyAsync<InvalidPhoneNumberException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678901")]
    [InlineData("abcd567890")]
    [InlineData("12-3456789")]
    [InlineData("1111111111")]
    [InlineData("1234567890")]
    public async Task
        AddGamenetUser_throw_InvalidNationalCodeException_when_gamenet_user_nationalCOde_is_not_valid(
            string invalidNationalCode)
    {
        var dto = new AddGamenetUserDtoBuilder()
            .WithPhoneNumber(invalidNationalCode)
            .Build();

        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should().ThrowExactlyAsync<InvalidPhoneNumberException>();
    }

    [Theory]
    [InlineData("same-username")]
    public async Task
        AddGamenetUser_throw_UsernameAlreadyExistsException_when_username_already_exists(
            string sameUsername)
    {
        var user = new UserBuilder()
            .WithUsername(sameUsername)
            .Build();
        Save(user);
        var dto = new AddGamenetUserDtoBuilder()
            .WithUsername(sameUsername)
            .Build();

        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should().ThrowExactlyAsync<UsernameAlreadyExistsException>();
    }
    [Theory]
    [InlineData("09171234567")]
    public async Task
        AddGamenetUser_throw_PhoneNumberAlreadyExistsException_when_phoneNumber_already_exists(
            string samePhoneNumber)
    {
        var user = new UserBuilder()
            .WithPhoneNumber(samePhoneNumber)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        var dto = new AddGamenetUserDtoBuilder()
            .WithPhoneNumber(samePhoneNumber)
            .Build();

        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should()
            .ThrowExactlyAsync<PhoneNumberAlreadyExistsException>();
    }
    [Theory]
    [InlineData("3380435295")]
    public async Task
        AddGamenetUser_throw_NationalCodeAlreadyExistsException_when_phoneNumber_already_exists(
            string sameNationalCode)
    {
        var user = new UserBuilder()
            .WithNationalCode(sameNationalCode)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        var dto = new AddGamenetUserDtoBuilder()
            .WithNationalCode(sameNationalCode)
            .Build();

        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should()
            .ThrowExactlyAsync<NationalCodeAlreadyExistsException>();
    }
    [Theory]
    [InlineData("ehsans2vt@gmail.com")]
    public async Task
        AddGamenetUser_throw_EmailAlreadyExistsException_when_email_already_exists(
            string sameEmail)
    {
        var user = new UserBuilder()
            .WithEmail(sameEmail)
            .Build();
        Save(user);
        var gamenet = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamenet);
        var dto = new AddGamenetUserDtoBuilder()
            .WithEmail(sameEmail)
            .Build();

        var expected = async () => await _sut.AddGamenetUser(dto);

        await expected.Should()
            .ThrowExactlyAsync<EmailAlreadyExistsException>();
    }
    
    [Fact]
    public async Task CreateGamerBasicInfoWithHashedPassword_should_return_user_info_with_hashed_password_properly()
    {
        // Arrange
        var password = "MySecurePassword123!";
        var user = new UserBuilder()
            .WithUsername("gamer123")
            .WithPassword(password) // فرض بر این است که Repository پسورد رو هش کرده
            .Build();
        Save(user);
        var gamer = new GamerBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        // Act
        var result = await _sut.CreateGamerBasicInfoWithHashedPassword(user.Username, user.Password);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Username.Should().Be(user.Username);
        result.Email.Should().Be(user.Email);
        result.PhoneNumber.Should().Be(user.PhoneNumber);
        result.FirstName.Should().Be(user.FirstName);
        result.LastName.Should().Be(user.LastName);
        result.HashedPassword.Should().Be(user.Password);
        result.Roles.Should().BeEquivalentTo(user.Roles.Select(r => r.Role.Title));
    }

    [Theory]
    [InlineData("non-existent-username")]
    public async Task CreateGamerBasicInfoWithHashedPassword_should_throw_UserNotFoundException_when_user_not_found(string username)
    {
        // Act
        var act = async () => await _sut.CreateGamerBasicInfoWithHashedPassword(username, "anyPassword");

        // Assert
        await act.Should().ThrowExactlyAsync<UserNotFoundException>();
    }
    
    [Fact]
    public async Task CreateGamenetBasicInfoWithHashedPassword_should_return_user_info_with_hashed_password_properly()
    {
        // Arrange
        var password = "MySecurePassword123!";
        var user = new UserBuilder()
            .WithUsername("gamenet123")
            .WithPassword(password) // فرض بر این است که Repository پسورد رو هش کرده
            .Build();
        Save(user);
        var gamer = new GamenetBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(gamer);

        // Act
        var result = await _sut.CreateGamenetBasicInfoWithHashedPassword(user.Username, user.Password);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Username.Should().Be(user.Username);
        result.Email.Should().Be(user.Email);
        result.PhoneNumber.Should().Be(user.PhoneNumber);
        result.FirstName.Should().Be(user.FirstName);
        result.LastName.Should().Be(user.LastName);
        result.HashedPassword.Should().Be(user.Password);
        result.Roles.Should().BeEquivalentTo(user.Roles.Select(r => r.Role.Title));
    }

    [Theory]
    [InlineData("non-existent-username")]
    public async Task CreateGamerBasicInfoWithHashedPassword_should_throw_UserNotFoundException_when_gamenet_user_not_found(string username)
    {
        // Act
        var act = async () => await _sut.CreateGamenetBasicInfoWithHashedPassword(username, "anyPassword");

        // Assert
        await act.Should().ThrowExactlyAsync<UserNotFoundException>();
    }

}