using BGame.Entities.Users;
using BGame.Entities.Users.RecoveryOpportunities;
using BGame.Services.Common.Tools.DateTimes;

namespace BGame.TestTools.Users;

public class UserBuilder
{
    private readonly User _user;

    public UserBuilder()
    {
        _user = new User()
        {
            Id = Guid.NewGuid().ToString(),
            Username = "mrWho-" + Guid.NewGuid(),
            Password = "get_OPEN_please",
            InviteCode = "fake_invite_code",
            PhoneNumber = "09171231234",
            CreatedAt = DateTime.UtcNow.TruncateMilliseconds()
        };
    }

    public UserBuilder WithFirstName(string? firstName = null)
    {
        _user.FirstName = firstName ?? "Mr.";
        return this;
    }

    public UserBuilder WithInviteCode(string inviteCode)
    {
        _user.InviteCode = inviteCode;
        return this;
    }

    public UserBuilder WithLastName(string? lastName = null)
    {
        _user.LastName = lastName ?? "Nobody";
        return this;
    }

    public UserBuilder WithUsername(string username)
    {
        _user.Username = username;
        return this;
    }

    public UserBuilder WithPassword(string password)
    {
        _user.Password = password;
        return this;
    }

    public UserBuilder WithEmail(string? email = null)
    {
        _user.Email = email ?? "mr.nobody@gmail.com";
        return this;
    }

    public UserBuilder WithPhoneNumber(string phoneNumber)
    {
        _user.PhoneNumber = phoneNumber;
        return this;
    }

    public UserBuilder WithCreatedAt(DateTime createdAt)
    {
        _user.CreatedAt = createdAt;
        return this;
    }

    public UserBuilder WithUpdatedAt(DateTime? updatedAt = null)
    {
        _user.UpdatedAt = updatedAt ?? DateTime.UtcNow;
        return this;
    }

    public UserBuilder WithIsDeleted(bool isDeleted)
    {
        _user.IsDeleted = isDeleted;
        return this;
    }

    public UserBuilder WithIsActive(bool isActive)
    {
        _user.IsActive = isActive;
        return this;
    }

    public UserBuilder WithIsBlocked(bool isBlocked)
    {
        _user.IsBlocked = isBlocked;
        return this;
    }

    public UserBuilder WithRecoveryOpportunities(List<RecoveryOpportunity> recoveryOpportunities)
    {
        _user.RecoveryOpportunities = recoveryOpportunities.ToHashSet();
        return this;
    }

    public UserBuilder WithRoles(List<UserRole> roles)
    {
        _user.Roles = roles.ToHashSet();
        return this;
    }

    public UserBuilder WithNationalCode(string? nationalCode = null)
    {
        _user.NationalCode = nationalCode ?? "3510228547";
        return this;
    }

    public UserBuilder WithAvatar(string? avatar = null)
    {
        _user.Avatar = avatar ?? "batman's-cry";
        return this;
    }
    
    public User Build()
    {
        return _user;
    }

    public UserBuilder WithIsCompleted(bool completed)
    {
        _user.IsComplete = completed;
        return this;
    }
}