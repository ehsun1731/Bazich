using BGame.Entities.Users;
using BGame.Entities.Users.RecoveryOpportunities;

namespace BGame.TestTools.Users;

public class UserBuilder
{
    private readonly User _user;

    public UserBuilder()
    {
        _user = new User()
        {
            Id = Guid.NewGuid().ToString(),
            Username = "mrWho-"+Guid.NewGuid(),
            Password = "get_OPEN_please",
            FirstName = "Mr.",
            LastName = "Nobody",
            Email = "mr.nobody@gmail.com",
            PhoneNumber = "09171231234",
            CreatedAt = DateTime.UtcNow
        };
    }

    public UserBuilder WithFirstName(string firstName)
    {
        _user.FirstName = firstName;
        return this;
    }

    public UserBuilder WithLastName(string lastName)
    {
        _user.LastName = lastName;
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

    public UserBuilder WithEmail(string email)
    {
        _user.Email = email;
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

    public UserBuilder WithRecoveryOpportunities(List<RecoveryOpportunity> recoveryOpportunities)
    {
        _user.RecoveryOpportunities = recoveryOpportunities;
        return this;
    }

    public UserBuilder WithRoles(List<UserRole> roles)
    {
        _user.Roles = roles;
        return this;
    }

    public UserBuilder WithNationalCode(string? nationalCode=null)
    {
        _user.NationalCode = nationalCode??"3510228547";
        return this;
    }
    
    public User Build()
    {
        return _user;
    }
}