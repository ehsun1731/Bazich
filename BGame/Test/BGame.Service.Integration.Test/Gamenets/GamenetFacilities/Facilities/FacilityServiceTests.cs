using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts.DTOs.Requests;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetFacilities;
using BGame.TestTools.Gamenets.GamenetFacilities.Facilities;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetFacilities.Facilities;

public class FacilityServiceTests : BusinessIntegrationTest
{
    private readonly FacilityService _sut;

    public FacilityServiceTests()
    {
        _sut=FacilityServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Update_should_update_facilities_properly()
    {
        var gamenet = new GamenetBuilder()
            .Build();
        Save(gamenet);
        var facility1 = new FacilityBuilder()
            .Build();
        Save(facility1);
        var facility2 = new FacilityBuilder()
            .Build();
        Save(facility2);
        var gamenetFacility = new GamenetFacilityBuilder()
            .WithGamenetId(gamenet.Id)
            .WithFacilityId(facility1.Id)
            .Build();
        Save(gamenetFacility);
        var dto = new UpdateFacilityDto()
        {
            Facilities =
            [
                new UpdateFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility1.Id,
                    IsActive = false
                },
                new UpdateFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility2.Id,
                    IsActive = true
                }
            ]
        };

        await _sut.Update(dto, gamenet.Id);

        var result =await  Context.Set<Gamenet>()
            .Include(_ => _.Facilities)
            .FirstOrDefaultAsync(x => x.Id == gamenet.Id);
        result!.Facilities.Should().HaveCount(1);
        result.Facilities.Should().ContainSingle(x =>
            x.FacilityId == facility2.Id);
        result.Facilities.Should().NotContain(x =>
            x.FacilityId == facility1.Id);

    }
}