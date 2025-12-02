using BGame.Entities.Gamenets;
using BGame.Services.Gamenets;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets;

public class GamenetServiceTests : BusinessIntegrationTest
{
    private readonly GamenetService _sut;

    public GamenetServiceTests()
    {
        _sut = GamenetServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Add_should_add_gamenet_with_primary_required_information_properly()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(user.Id)
            .Build();

        await _sut.Add(dto);

        var expected = await ReadContext.Set<Gamenet>().SingleAsync();
        expected.UserId.Should().Be(user.Id);
        expected.Name.Should().Be(dto.Name);
        expected.Licence.Should().Be(dto.Licence);
        expected.LandLinePhone.Should().Be(dto.LandLinePhone);
        expected.Description.Should().BeNull();
        expected.Rank.Should().Be(0);
        expected.Xp.Should().Be(0);
        expected.IsDeleted.Should().Be(false);
        expected.IsValid.Should().Be(true);
        expected.BigPoster.Should().BeNull();
        expected.Description.Should().BeNull();
    }

    [Theory]
    [InlineData("invalid-userId")]
    public async Task Add_should_throw_UserNotFoundException_if_userId_does_not_exist(string userId)
    {
        var dto = new AddGamenetDtoBuilder()
            .WithUserId(userId)
            .Build();
        
        var expected = async () => await _sut.Add(dto);
        
        await expected.Should()
            .ThrowExactlyAsync<UserNotFoundException>();
        
        
    }
}