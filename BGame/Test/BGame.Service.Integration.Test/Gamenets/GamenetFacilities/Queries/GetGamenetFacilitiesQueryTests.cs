using BGame.Persistence.Gamenets.GamenetFacilities.Queries;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamenets.GamenetFacilities.Queries;

public class GetGamenetFacilitiesQueryTests : BusinessIntegrationTest
{
    private readonly GetGamenetFacilitiesQuery _sut;

    public GetGamenetFacilitiesQueryTests()
    {
        _sut = new EfGetGamenetFacilitiesQuery(SetupContext);
    }

    [Fact]
    public async Task Execute_should_return_gamenet_facilities_properly()
    {
        var gamenetUserId = "";
        var result = await _sut.Execute(gamenetUserId);
    }
}