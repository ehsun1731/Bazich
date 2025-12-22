using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;

namespace BGame.TestTools.Gamenets.GamenetFacilities;

public class GamenetFacilityBuilder
{
    private readonly GamenetFacility _gamenetFacility;

    public GamenetFacilityBuilder()
    {
        _gamenetFacility = new GamenetFacility()
        {
            FacilityId = 1,
            GamenetId = 1,
        };
    }

    public GamenetFacilityBuilder WithGamenetId(long gamenetId)
    {
        _gamenetFacility.GamenetId = gamenetId;
        return this;
    }

    public GamenetFacilityBuilder WithGamenet(Gamenet gamenet)
    {
        _gamenetFacility.Gamenet = gamenet;
        return this;
    }

    public GamenetFacilityBuilder WithFacilityId(int facilityId)
    {
        _gamenetFacility.FacilityId = facilityId;
        return this;
    }

    public GamenetFacility Build()
    {
        return _gamenetFacility;
    }
}