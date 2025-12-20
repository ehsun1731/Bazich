namespace BGame.Entities.Gamenets.GamenetFacilities;

public class GamenetFacility
{
    public long Id { get; set; }
    public int FacilityId { get; set; }
    public long GamenetId { get; set; }
    public required Gamenet Gamenet { get; set; }
}