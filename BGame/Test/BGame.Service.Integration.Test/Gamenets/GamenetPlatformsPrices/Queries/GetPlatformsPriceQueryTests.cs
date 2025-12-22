using BGame.Persistence.Gamenets.GamenetPlatformsPrices.Queries;
using BGame.Services.Gamenets.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

namespace BGame.Service.Integration.Test.Gamenets.GamenetPlatformsPrices.Queries;

public class GetPlatformsPriceQueryTests : BusinessIntegrationTest
{
    private readonly GetPlatformsPriceQuery _sut;

    public GetPlatformsPriceQueryTests()
    {
        _sut = new EfGetPlatformsPriceQuery(SetupContext);
    }
    
}