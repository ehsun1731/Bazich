namespace BGame.Entities.Infrastructure.Entities.Coordinates;

public class Coordinate : ValueObject
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public Coordinate() {}
    public Coordinate(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
}