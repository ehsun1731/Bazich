namespace BGame.Services.Locations.Provinces.Contracts.DTOs.Query;

public class GetAllCitiesByProvinceIdQueryDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public GetCoordinateDto Coordinate { get; set; }
}

public class GetCoordinateDto
{
    public double Lat { get; set; }
    public double Long { get; set; }
}