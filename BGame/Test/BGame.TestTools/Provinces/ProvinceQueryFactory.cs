using BGame.Persistence.Locations.Provinces;
using BGame.Services.Locations.Provinces.Contracts;

namespace BGame.TestTools.Provinces;

public static class ProvinceQueryFactory
{
    public static ProvinceQuery Generate(
        EfDataContext context)
    {
        return new EfProvinceQuery(context);
    }
}