using BGame.TestTools.Infrastructure.DataBaseConfig.Integration.Fixtures;

namespace BGame.TestTools.Infrastructure.DataBaseConfig.Integration;

public class BusinessIntegrationTest : EFDataContextDatabaseFixture
{
    protected EfDataContext Context { get; init; }
    protected EfDataContext SetupContext { get; init; }
    protected EfDataContext ReadContext { get; init; }
    protected string TenantId { get; } = "Tenant_Id";

    protected BusinessIntegrationTest(string? tenantId = null)
    {
        if (tenantId != null)
        {
            TenantId = tenantId;
        }

        SetupContext = CreateDataContext(tenantId: TenantId);
        Context = CreateDataContext(tenantId: TenantId);
        ReadContext = CreateDataContext(tenantId: TenantId);
    }

    protected void Save<T>(T entity)
        where T : class
    {
        Context.Manipulate(manipulate: _ => _.Add(entity: entity));
    }

    protected void Save<T>(params T[] entities)
        where T : class
    {
        foreach (var entity in entities)
        {
            Context.Save(entity: entity);
        }
    }
}