using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Application.Interfaces
{
    /// <summary>
    /// API Endpoint servisi interface
    /// </summary>
    public interface IApiEndpointService
    {
        Task<IEnumerable<ApiEndpointDto>> GetEndpointsByProjectIdAsync(int projectId);
        Task<ApiEndpointDto?> GetEndpointByIdAsync(int id);
        Task<ApiEndpointDto> CreateEndpointAsync(CreateApiEndpointDto dto);
        Task UpdateEndpointAsync(ApiEndpointDto dto);
        Task DeleteEndpointAsync(int id);
    }
}

