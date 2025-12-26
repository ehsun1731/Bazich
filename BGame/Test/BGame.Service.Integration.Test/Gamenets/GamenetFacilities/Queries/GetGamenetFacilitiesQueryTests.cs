using BGame.Persistence.Gamenets.GamenetFacilities.Queries;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetFacilities;
using BGame.TestTools.Gamenets.GamenetFacilities.Facilities;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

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
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var facility1 = new FacilityBuilder()
            .Build();
        Save(facility1);
        var facility2 = new FacilityBuilder()
            .Build();
        Save(facility2);
        var gamenetFacility = new GamenetFacilityBuilder()
            .WithFacilityId(facility1.Id)
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(gamenetFacility);

        var result = await _sut.Execute(gamenet.Id);

        result.Should().HaveCount(2);
        result.Should().Contain(dto =>
            dto.Id == facility1.Id &&
            dto.Title == facility1.Title &&
            dto.IsActive == true);
        result.Should().Contain(dto =>
            dto.Id == facility2.Id &&
            dto.Title == facility2.Title &&
            dto.IsActive == false);
    }
    [Theory]
    [InlineData(-1)]
    public async Task Execute_should_return_empty_list_with_GetPlatformsPriceQueryDto_type_properly(long gamenetId)
    {
        
        Assert.Empty(
            Assert.IsType<List<GetGamenetFacilitiesQueryDto>>(
                await _sut.Execute(gamenetId)));
    }
}