using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts.DTOs.Requests;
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
        var facility1 = new FacilityBuilder()
            .Build();
        Save(facility1);
        var facility2 = new FacilityBuilder()
            .Build();
        Save(facility2);
        var dto = new UpdateFacilityDto()
        {
            Facilities =
            [
                new UpdateFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility1.Id,
                    IsActive = true
                },
                new UpdateFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility2.Id,
                    IsActive = false
                }
            ]
        };
            
        await _sut.Update(dto);
        
        var updatedFacilityIds = dto.Facilities
            .Select(x => x.Id)
            .ToList();
        var result = await Context.Set<Facility>()
            .Where(f => updatedFacilityIds.Contains(f.Id))
            .ToListAsync();
        result.Should().HaveCount(2);

        result.Should().ContainSingle(f => 
            f.Id == facility1.Id &&
            f.IsActive == true);
        result.Should().ContainSingle(f =>
            f.Id == facility2.Id && 
            f.IsActive == false);

    }
}