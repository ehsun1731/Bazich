using System.Security.Cryptography.X509Certificates;
using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Exceptions;
using BGame.TestTools.Gamenets;
using BGame.TestTools.Gamenets.GamenetFacilities;
using BGame.TestTools.Gamenets.GamenetFacilities.Facilities;
using BGame.TestTools.Gamenets.GamenetPlatformCounts;
using BGame.TestTools.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Gamenets.GamenetFacilities;

public class GamenetFacilityServiceTests : BusinessIntegrationTest
{
    private readonly GamenetFacilityService _sut;

    public GamenetFacilityServiceTests()
    {
        _sut=GamenetFacilityServiceFactory.Generate(SetupContext);
    }

    [Fact]
    public async Task Update_should_update_facilities_properly()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var facility1 = new FacilityBuilder().Build();
        Save(facility1);
        var facility2 = new FacilityBuilder().Build();
        Save(facility2);
        var facility3 = new FacilityBuilder().Build();
        Save(facility3);
        var gamenetFacility = new GamenetFacilityBuilder()
            .WithGamenetId(gamenet.Id)
            .WithFacilityId(facility1.Id)
            .Build();
        Save(gamenetFacility);
        var gamenetFacility2 = new GamenetFacilityBuilder()
            .WithGamenetId(gamenet.Id)
            .WithFacilityId(facility2.Id)
            .Build();
        Save(gamenetFacility2);
        var dto = new UpdateGamenetFacilityDto()
        {
            Facilities =
            [
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility1.Id,
                    IsActive = false
                },
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility2.Id,
                    IsActive = true
                },
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility3.Id,
                    IsActive = true
                }
            ]
        };

        await _sut.Update(dto, gamenet.Id);

        var result = await ReadContext.Set<Gamenet>()
            .Include(_ => _.Facilities)
            .SingleOrDefaultAsync();
        result!.Facilities.Should().HaveCount(2);
        result.Facilities.Should().ContainSingle(x =>
            x.FacilityId == facility2.Id);
        result.Facilities.Should().ContainSingle(x =>
            x.FacilityId == facility3.Id);
        result.Facilities.Should().NotContain(x =>
            x.FacilityId == facility1.Id);
    }

    [Fact]
    public async Task Update_can_not_deActive_vipFacility_when_some_stupid_gamenetPlatformsPrice_used_this_mother_flower_isVip()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var facility1 = new FacilityBuilder()
            .WithTitle("اتاق VIP")
            .Build();
        Save(facility1);
        var gamenetFacility = new GamenetFacilityBuilder()
            .WithGamenetId(gamenet.Id)
            .WithFacilityId(facility1.Id)
            .Build();
        Save(gamenetFacility);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(platformCount);
        var platformsPrice = new GamenetPlatformPricesBuilder()
            .WithGamenetPlatformCountId(platformCount.Id)
            .WithIsVip()
            .Build();
        Save(platformsPrice);
        var dto = new UpdateGamenetFacilityDto()
        {
            Facilities =
            [
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility1.Id,
                    IsActive = false
                }
            ]
        };

        await _sut.Update(dto, gamenet.Id);

        var result = await ReadContext.Set<Gamenet>()
            .Include(_ => _.Facilities)
            .SingleOrDefaultAsync();
        result!.Facilities.Should().HaveCount(1);
        result.Facilities.Should().ContainSingle(x =>
            x.FacilityId == facility1.Id);
    }

    [Theory]
    [InlineData(-1)]
    public async Task
        Update_should_throw_GamenetNotFoundException_when_gamenet_not_found(long gamenetId)
    {
        var facility = new FacilityBuilder().Build();
        Save(facility);
        var dto = new UpdateGamenetFacilityDto()
        {
            Facilities =
            [
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = facility.Id,
                    IsActive = false
                }
            ]
        };

        Func<Task> act = () => _sut.Update(dto, gamenetId);

        await act.Should()
            .ThrowExactlyAsync<GamenetNotFoundException>();
    }
    [Theory]
    [InlineData(-1)]
    public async Task
        Update_should_throw_SomeFacilitiesNotFoundException_when_gamenet_not_found(int fakeFacilityId)
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var dto = new UpdateGamenetFacilityDto()
        {
            Facilities =
            [
                new UpdateGamenetFacilityDto.UpdateFacilityItemDto
                {
                    Id = fakeFacilityId,
                    IsActive = false
                }
            ]
        };

        Func<Task> act = () => _sut.Update(dto, gamenet.Id);

        await act.Should()
            .ThrowExactlyAsync<SomeFacilitiesNotFoundException>();
    }

    [Fact]
    public async Task x_should_add_correctly_lol()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var facility = new FacilityBuilder()
            .WithTitle("vip")
            .Build();
        Save(facility);
        var dto = new VipFacilityAssignmentDto()
        {
            IsVip = true
        };
        
        await _sut.VipFacilityAssignment(dto, gamenet.Id);
        
        var expected =ReadContext.Set<Gamenet>()
            .Include(g => g.Facilities)
            .Single();
        expected.Facilities.Should().HaveCount(1);
        expected.Facilities.Should().Contain(gamenetFacility =>
            gamenetFacility.FacilityId == facility.Id);
    }
    [Fact]
    public async Task x_shouldnt_add_if_vipFacility_exists_lol()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var facility = new FacilityBuilder()
            .WithTitle("vip")
            .Build();
        Save(facility);
        var gamenetFacility = new GamenetFacilityBuilder()
            .WithFacilityId(facility.Id)
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(gamenetFacility);
        var dto = new VipFacilityAssignmentDto()
        {
            IsVip = true
        };
        
        await _sut.VipFacilityAssignment(dto, gamenet.Id);
        
        var expected =ReadContext.Set<Gamenet>()
            .Include(g => g.Facilities)
            .Single();
        expected.Facilities.Should().HaveCount(1);
        expected.Facilities.Should().Contain(gFacility =>
            gFacility.FacilityId == facility.Id);
    }
    [Fact]
    public async Task x_shouldnt_add_if_vipPlatformPrice_exists_lOoOol()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var platformCount = new GamenetPlatformCountsBuilder()
            .WithGamenetId(gamenet.Id)
            .Build();
        Save(platformCount);
        var platformPrice = new GamenetPlatformPricesBuilder()
            .WithIsVip()
            .WithGamenetPlatformCountId(platformCount.Id)
            .Build();   
        Save(platformPrice);
            
        var dto = new VipFacilityAssignmentDto()
        {
            IsVip = true
        };
        
        await _sut.VipFacilityAssignment(dto, gamenet.Id);
        
        var expected =ReadContext.Set<Gamenet>()
            .Include(g => g.Facilities)
            .Single();
        expected.Facilities.Should().HaveCount(0);
        
    }
    [Fact]
    public async Task x_shouldnt_add_if_dto_isvip_false_loooool()
    {
        var gamenet = new GamenetBuilder().Build();
        Save(gamenet);
        var dto = new VipFacilityAssignmentDto()
        {
            IsVip = false
        };
        
        await _sut.VipFacilityAssignment(dto, gamenet.Id);
        
        var expected =ReadContext.Set<Gamenet>()
            .Include(g => g.Facilities)
            .Single();
        expected.Facilities.Should().HaveCount(0);
       
    }

    [Theory]
    [InlineData(-1,true)]
    [InlineData(-1,false)]
    public async Task
        x_should_throw_GamenetNotFoundException_when_gamenet_not_found(
            long gamenetId,bool isVip)
    {
        var dto = new VipFacilityAssignmentDto()
        {
            IsVip = isVip
        };

        var result = async () => await _sut.VipFacilityAssignment(dto, gamenetId);

        await result.Should()
            .ThrowAsync<GamenetNotFoundException>();
    }
    
}