using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;

public class UpdateGamenetFacilityDto
{
    [Required]
    public List<UpdateFacilityItemDto> Facilities { get; set; } = [];
    public class UpdateFacilityItemDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
}