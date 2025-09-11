namespace BGame.Entities.Gamenets.Platforms;

public class Platform
{
    public int Id { get; set; }
    public int GamenetId { get; set; }
    public Gamenet Gamenet { get; set; }
    public int Ps4Count { get; set; }
    public int Ps5Count { get; set; }
    public int ComputerCount { get; set; }
    public int XboxCount { get; set; }
}