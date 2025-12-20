using BGame.Services.Common.DTOs;

namespace BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

public class GetAllCitiesByProvinceIdQueryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public CoordinateDto Coordinate { get; set; } = default!;
}