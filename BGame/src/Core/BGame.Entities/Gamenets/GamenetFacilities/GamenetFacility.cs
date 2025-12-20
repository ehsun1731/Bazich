namespace BGame.Entities.Gamenets.GamenetFacilities;

public class GamenetFacility
{
    public long Id { get; set; }
    public int FacilityId { get; set; }
    public long GamenetId { get; set; }
    public Gamenet Gamenet { get; set; } = default!;
}