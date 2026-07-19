namespace BGame.Entities.Gamenets;

public class GamenetBigPoster
{
    public long Id { get; set; }
    public long GamenetId { get; set; }
    public string BigPoster { get; set; } = default!;
    public Gamenet Gamenet { get; set; } = default!;
}