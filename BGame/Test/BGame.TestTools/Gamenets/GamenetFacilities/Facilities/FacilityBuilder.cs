using BGame.Entities.Gamenets.GamenetFacilities.Facilities;

namespace BGame.TestTools.Gamenets.GamenetFacilities.Facilities;

public class FacilityBuilder
{
    private readonly Facility _facility;

    public FacilityBuilder()
    {
        _facility = new Facility()
        {
            Title = "Test Facility",
        };
    }

    public FacilityBuilder WithTitle(string title)
    {
        _facility.Title = title;
        return this;
    }

    public Facility Build()
    {
        return _facility;
    }
}