namespace EmbScheduler.Core.Interfaces;

public interface ITenantResolver
{
    int GetTenantId();
    string GetTenantIdentifier();
}
