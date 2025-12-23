namespace BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;

public class GetGamenetFacilitiesQueryDto
{
    public long Id { get; set; }
    public string Title { get; set; }
    public bool IsActive { get; set; }
}