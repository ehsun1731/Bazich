namespace BGame.Entities.Infrastructure.Entities.Coordinates;

public class Coordinate 
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public Coordinate() {}
    public Coordinate(double latitude, double longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
    
    
}