using System.Security.AccessControl;

namespace BGame.Services.Gamers.Contracts.DTOs.Response;

public class GetGamerProfileQueryDto
{
    public string? Avatar { get; set; }
    public string Nickname { get; set; } = null!;
    public string Username { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public double TimePlay { get; set; } = 0.0;
    public GetPlatformDto Platform { get; set; }
    public LevelDto  Level { get; set; }
}

public class LevelDto
{
    public int Level { get; set; }
    public string Image { get; set; }
    public double Xp { get; set; }
    public double LevelMaxXp { get; set; }
}

public class GetPlatformDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Image { get; set; }
}