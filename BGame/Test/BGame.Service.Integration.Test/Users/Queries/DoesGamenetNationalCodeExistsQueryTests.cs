using BGame.Entities.Users;
using BGame.Persistence.Users.Queries;
using BGame.Services.Users.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamers;
using BGame.TestTools.Users;
using LoanManagement.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Users.Queries;

public class DoesGamenetNationalCodeExistsQueryTests : BusinessIntegrationTest
{
    private readonly DoesGamenetNationalCodeExistsQuery _sut;

    public DoesGamenetNationalCodeExistsQueryTests()
    {
        _sut = new EfDoesGamenetNationalCodeExistsQuery(SetupContext);
    }
    
    [Fact]
    public async Task
        Execute_return_false_if_NationalCode_not_exists_as_a_gamenet_or_if_exists_it_is_deleted_properly()
    {
        //Arrange
        var nationalCode = "228012341234";
        var deletedGamenetUser = new UserBuilder()
            .WithNationalCode(nationalCode)
            .WithIsDeleted(true)
            .Build();
        Save(deletedGamenetUser);
        var deletedGamenet = new GamenetBuilder()
            .WithUserId(deletedGamenetUser.Id)
            .Build();
        Save(deletedGamenet);
        var gamerUser = new GamerBuilder()
            .WithUserId(nationalCode)
            .Build();
        Save(gamerUser);
        
        //Act
        
        var result= await _sut.Execute(nationalCode);
    }
}