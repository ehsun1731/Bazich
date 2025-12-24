namespace BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;

public class GetGamenetFacilitiesQueryDto
{
    public long Id { get; set; }
    public string Title { get; set; } = default!;
    public bool IsActive { get; set; }
}