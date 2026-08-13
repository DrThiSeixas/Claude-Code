namespace HoldingSaas.Infrastructure.Services;

public interface ITenantService
{
    Guid GetCurrentTenantId();
}
