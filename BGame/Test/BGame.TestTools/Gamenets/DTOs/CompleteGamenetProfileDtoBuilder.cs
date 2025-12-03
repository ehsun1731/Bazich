using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.TestTools.Gamenets.DTOs;

public class CompleteGamenetProfileDtoBuilder
{
    private readonly CompleteGamenetProfileDto _dto;

    public CompleteGamenetProfileDtoBuilder()
    {
        _dto = new CompleteGamenetProfileDto()
        {
            Address = "golestan town",
            CityId = -1,
            Coordinate = new CompleteGamenetProfileCoordinateDto()
            {
                Lat = 1.1,
                Long = 2.2
            }
        };
    }

    public CompleteGamenetProfileDtoBuilder WithAddress(string address)
    {
        _dto.Address = address;
        return this;
    }


    public CompleteGamenetProfileDtoBuilder WithCityId(int cityId)
    {
        _dto.CityId = cityId;
        return this;
    }

    public CompleteGamenetProfileDtoBuilder WithCoordinate(
        double latitude,
        double longitude)
    {
        _dto.Coordinate.Lat = latitude;
        _dto.Coordinate.Long = longitude;
        return this;
    }

    public CompleteGamenetProfileDtoBuilder WithPlatformsAndCounts(List<int> platformIds)
    {
        _dto.PlatformsCount = platformIds.Select(_=>new CompleteGamenetProfilePlatformsCountDto
        {
            PlatformId = _,
            Count = 1
        }).ToList();
        return this;
    }

    public CompleteGamenetProfileDto Build()
    {
        return _dto;
    }
}