using NoCodePlatform.Web.Application.DTOs;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;

namespace NoCodePlatform.Web.Application.Services
{
    /// <summary>
    /// API Endpoint servisi implementasyonu
    /// </summary>
    public class ApiEndpointService : IApiEndpointService
    {
        private readonly IApiEndpointRepository _endpointRepository;

        public ApiEndpointService(IApiEndpointRepository endpointRepository)
        {
            _endpointRepository = endpointRepository;
        }

        public async Task<IEnumerable<ApiEndpointDto>> GetEndpointsByProjectIdAsync(int projectId)
        {
            var endpoints = await _endpointRepository.GetEndpointsByProjectIdAsync(projectId);
            return endpoints.Select(MapToDto);
        }

        public async Task<ApiEndpointDto?> GetEndpointByIdAsync(int id)
        {
            var endpoint = await _endpointRepository.GetEndpointWithParametersAsync(id);
            return endpoint != null ? MapToDto(endpoint) : null;
        }

        public async Task<ApiEndpointDto> CreateEndpointAsync(CreateApiEndpointDto dto)
        {
            var endpoint = new ApiEndpoint
            {
                ProjectId = dto.ProjectId,
                Name = dto.Name,
                Method = dto.Method,
                Route = dto.Route,
                AuthenticationType = dto.AuthenticationType,
                ApiKey = dto.ApiKey,
                Version = dto.Version
            };

            var createdEndpoint = await _endpointRepository.AddAsync(endpoint);
            return MapToDto(createdEndpoint);
        }

        public async Task UpdateEndpointAsync(ApiEndpointDto dto)
        {
            var endpoint = await _endpointRepository.GetByIdAsync(dto.Id);
            if (endpoint == null)
                throw new KeyNotFoundException($"Endpoint bulunamadı: {dto.Id}");

            endpoint.Name = dto.Name;
            endpoint.Method = dto.Method;
            endpoint.Route = dto.Route;
            endpoint.AuthenticationType = dto.AuthenticationType;
            endpoint.ApiKey = dto.ApiKey;
            endpoint.Version = dto.Version;

            await _endpointRepository.UpdateAsync(endpoint);
        }

        public async Task DeleteEndpointAsync(int id)
        {
            await _endpointRepository.DeleteAsync(id);
        }

        // Helper metot - Entity'den DTO'ya dönüşüm
        private static ApiEndpointDto MapToDto(ApiEndpoint endpoint)
        {
            return new ApiEndpointDto
            {
                Id = endpoint.Id,
                ProjectId = endpoint.ProjectId,
                Name = endpoint.Name,
                Method = endpoint.Method,
                Route = endpoint.Route,
                AuthenticationType = endpoint.AuthenticationType,
                ApiKey = endpoint.ApiKey,
                Version = endpoint.Version,
                Parameters = endpoint.Parameters?.Select(p => new EndpointParameterDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    DataType = p.DataType,
                    IsRequired = p.IsRequired,
                    Description = p.Description
                }).ToList() ?? new List<EndpointParameterDto>(),
                Responses = endpoint.Responses?.Select(r => new EndpointResponseDto
                {
                    Id = r.Id,
                    StatusCode = r.StatusCode,
                    DataType = r.DataType,
                    Description = r.Description
                }).ToList() ?? new List<EndpointResponseDto>()
            };
        }
    }
}

