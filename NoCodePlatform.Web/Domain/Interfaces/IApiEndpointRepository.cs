using NoCodePlatform.Web.Domain.Entities;

namespace NoCodePlatform.Web.Domain.Interfaces
{
    /// <summary>
    /// API Endpoint repository interface
    /// </summary>
    public interface IApiEndpointRepository : IRepository<ApiEndpoint>
    {
        Task<IEnumerable<ApiEndpoint>> GetEndpointsByProjectIdAsync(int projectId);
        Task<ApiEndpoint?> GetEndpointWithParametersAsync(int endpointId);
    }
}

