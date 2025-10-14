using BGame.Persistence.Locations.Provinces;
using BGame.Services.Provinces.Contracts;

namespace BGame.TestTools.Provinces;

public static class ProvinceQueryFactory
{
    public static ProvinceQuery Generate(
        EfDataContext context)
    {
        return new EfProvinceQuery(context);
    }
}