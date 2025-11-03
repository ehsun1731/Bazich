using BGame.Entities.Gamenets;
using BGame.Entities.Gamers;
using BGame.Entities.Gamers.GamerProperties;
using BGame.Entities.Infrastructure.Enums;

namespace BGame.TestTools.Gamers;

public class GamerBuilder
{
    private readonly Gamer _gamer;

    public GamerBuilder()
    {
        _gamer = new Gamer()
        {
            UserId = Guid.NewGuid().ToString(),
            NickName = "silver_hand",
            CityId = -1,
            InviteCode = "fake_invite_code",
            Gender = Gender.Male,
            BirthDate = new DateOnly(1990, 1, 1),
            Experience = new GamerExperience()
            {
                LevelId = -1
            }
        };
    }

    public GamerBuilder WithUserId(string userId)
    {
        _gamer.UserId = userId;
        return this;
    }

    public GamerBuilder WithNickName(string nickName)
    {
        _gamer.NickName = nickName;
        return this;
    }

    public GamerBuilder WithRank(int rank)
    {
        _gamer.Rank = rank;
        return this;
    }

    public GamerBuilder WithPlatformId(int platformId)
    {
        _gamer.Platforms = new List<GamerPlatform>()
        {
            new GamerPlatform()
            {
                PlatformId = platformId,
            }
        };
        return this;
    }

    public GamerBuilder WithCityId(int  cityId)
    {
        _gamer.CityId = cityId;
        return this;
    }

    public GamerBuilder WithInviteCode(string inviteCode)
    {
        _gamer.InviteCode = inviteCode;
        return this;
    }

    public GamerBuilder WithAvatar(string? avatar = null)
    {
        _gamer.Avatar = avatar;
        return this;
    }

    public GamerBuilder WithIsActive(bool isActive)
    {
        _gamer.IsActive = isActive;
        return this;
    }

    public GamerBuilder WithIsDeleted(bool isDeleted)
    {
        _gamer.IsDeleted = isDeleted;
        return this;
    }

    public GamerBuilder WithGender(Gender gender)
    {
        _gamer.Gender = gender;
        return this;
    }

    public GamerBuilder WithBirthDay(DateOnly birthDay)
    {
        _gamer.BirthDate = birthDay;
        return this;
    }

    public GamerBuilder WithExperience(GamerExperience experience)
    {
        _gamer.Experience = experience;
        return this;
    }

    public GamerBuilder WithGames(List<GamerGame>  games)
    {
        _gamer.Games = games;
        return this;    
    }

    public Gamer Build()
    {
        return _gamer;
    }
}