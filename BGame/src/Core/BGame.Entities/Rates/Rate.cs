namespace BGame.Entities.Rates;

public class Rate
{
    public required int GamenetId { get; set; }
    public required int GamerId { get; set; }
    public required decimal Value { get; set; }
}