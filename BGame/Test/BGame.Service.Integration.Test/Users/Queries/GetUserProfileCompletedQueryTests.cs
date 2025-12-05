using BGame.Persistence.DataContext;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Users.Queries;

public class GetUserProfileCompletedQueryTests : BusinessIntegrationTest
{
    private readonly GetUserProfileCompletedQuery _sut;

    public GetUserProfileCompletedQueryTests()
    {
        _sut = new EfGetUserProfileCompletedQuery(SetupContext);
    }
    
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Execute_should_return_isComplete_properly(bool completed)
    {
        var user = new UserBuilder()
            .WithIsCompleted(completed)
            .Build();
        Save(user);

        var expected = await _sut.Execute(user.Id);

        expected.Completed.Should().Be(user.IsComplete);
    }
    
    [Fact]
    public async Task Execute_should_return_false_completed_when_user_profile_is_completed_but_deleted_properly()
    {
        var user = new UserBuilder()
            .WithIsCompleted(true)
            .WithIsDeleted(true)
            .Build();
        Save(user);

        var expected = await _sut.Execute(user.Id);

        expected.Completed.Should().BeFalse();
    }
}