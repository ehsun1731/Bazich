using BGame.Entities.Infrastructure.Enums;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.TestTools.Gamers.DTOs;

public class AddGamerDtoBuilder
{
    private readonly AddGamerDto _dto;

    public AddGamerDtoBuilder()
    {
        _dto = new AddGamerDto()
        {
            UserId = Guid.NewGuid().ToString(),
            NickName = "SilverHand",
            BirthDate = new DateOnly(2025, 08, 23),
            Gender = Gender.Other,
            PlatformId = -1,
            CityId = -1
        };
    }

    public AddGamerDtoBuilder WithNickName(string nickName)
    {
        _dto.NickName = nickName;
        return this;
    }

    public AddGamerDtoBuilder WithUserId(string userId)
    {
        _dto.UserId = userId;
        return this;
    }

    public AddGamerDtoBuilder WithPlatformId(int platformId)
    {
        _dto.PlatformId = platformId;
        return this;
    }

    public AddGamerDtoBuilder WithCityId(int cityId)
    {
        _dto.CityId = cityId;
        return this;
    }

    public AddGamerDtoBuilder WithAvatar(string? avatar=null)
    {
        _dto.Avatar = avatar ?? Guid.NewGuid().ToString();
        return this;
    }

    public AddGamerDtoBuilder WithGender(Gender gender)
    {
        _dto.Gender = gender;
        return this;
    }

    public AddGamerDtoBuilder WithBirthDate(DateOnly birthDate)
    {
        _dto.BirthDate = birthDate;
        return this;
    }

    public AddGamerDtoBuilder WithGameIds(List<int> gameIds)
    {
        _dto.GameIds = gameIds;
        return this;
    }

    public AddGamerDto Build()
    {
        return _dto;
    }
}
