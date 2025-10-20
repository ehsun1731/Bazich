using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Gamenets.Staffs;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Entities.Users;

namespace BGame.TestTools.Gamenets;

public class GamenetBuilder
{
    private readonly Gamenet _gamenet;

    public GamenetBuilder()
    {
        _gamenet = new Gamenet()
        {
            UserId = "fake_user_id",
            Name = "fake_name",
            Licence = "fake_licence",
            Direction = new GamenetDirection()
            {
                Address = "fake_address",
                Coordinate = new Coordinate()
                {
                    Latitude = 1.2,
                    Longitude = 1.2
                },
                CityId = -1
            }
        };
    }

    public GamenetBuilder WithUserId(string userId)
    {
        _gamenet.UserId = userId;
        return this;
    }

    public GamenetBuilder WithName(string name)
    {
        _gamenet.Name = name;
        return this;
    }

    public GamenetBuilder WithLicence(string licence)
    {
        _gamenet.Licence = licence;
        return this;
    }

    public GamenetBuilder WithXp(int xp)
    {
        _gamenet.Xp = xp;
        return this;
    }

    public GamenetBuilder WithRank(int rank)
    {
        _gamenet.Rank = rank;
        return this;
    }

    public GamenetBuilder WithDescription(string? description = null)
    {
        _gamenet.Description = description ?? "something_about_something_else";
        return this;
    }

    public GamenetBuilder WithLandLinePhone(string? landLinePhone = null)
    {
        _gamenet.LandLinePhone = landLinePhone ?? "fake_land_line_phone";
        return this;
    }
    
    public GamenetBuilder WithAvatar(string? avatar = null)
    {
        _gamenet.Avatar = avatar ?? Guid.NewGuid().ToString();
        return this;
    }
    
    public GamenetBuilder WithBigPoster(string? bigPoster = null)
    {
        _gamenet.BigPoster = bigPoster??"fake_big_poster";
        return this;
    }
    
    public GamenetBuilder WithIsValid(bool isValid)
    {
        _gamenet.IsValid = isValid;
        return this;
    }
    
    public GamenetBuilder WithIsDeleted(bool isDeleted)
    {
        _gamenet.IsDeleted = isDeleted;
        return this;
    }
    
    public GamenetBuilder WithDirection(GamenetDirection direction)
    {
        _gamenet.Direction = direction;
        return this;
    }
    
    public GamenetBuilder WithPlatforms(List<GamenetPlatformCount> platforms)
    {
        _gamenet.Platforms = platforms;
        return this;
    }
    
    public GamenetBuilder WithGames(List<GamenetGame> games)
    {
        _gamenet.Games = games;
        return this;
    }

    public Gamenet Build()
    {
        return _gamenet;
    }
}