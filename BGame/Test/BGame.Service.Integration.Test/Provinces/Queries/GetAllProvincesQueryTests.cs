using BGame.Entities.Locations.Cities;
using BGame.Entities.Locations.Provinces;
using BGame.Persistence.Locations.Provinces.Queries;
using BGame.Services.Locations.Provinces.Contracts;
using BGame.Services.Locations.Provinces.Contracts.Queries;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;

namespace BGame.Service.Integration.Test.Provinces.Queries;

public class GetAllProvincesQueryTests : BusinessIntegrationTest
{
    private readonly GetAllProvincesQuery _sut;

    public GetAllProvincesQueryTests()
    {
        _sut = new EfGetAllProvincesQuery(SetupContext);
    }

    [Fact]
    public async Task GetProvinces_get_all_provinces_properly()
    {
        var province1 = new Province
        {
            Name = "fars"
        };
        Save(province1);
        var province2 = new Province
        {
            Name = "tehran"
        };
        Save(province2);

        var actual = await _sut.Execute();

        actual.Should().NotBeNull();
        actual.Should().HaveCount(2);
        actual.Should().ContainSingle(p => p.Name == province1.Name && p.Id == province1.Id);
        actual.Should().ContainSingle(p => p.Name == province2.Name && p.Id == province2.Id);
    }

    
}