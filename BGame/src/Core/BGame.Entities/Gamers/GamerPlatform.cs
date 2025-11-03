namespace BGame.Entities.Gamers;

public class GamerPlatform
{
    public long Id { get; set; }
    public long GamerId { get; set; }
    public Gamer Gamer { get; set; } = default!;
    public int PlatformId { get; set; }
}