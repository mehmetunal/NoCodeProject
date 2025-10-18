using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Application.DTOs
{
    /// <summary>
    /// API Endpoint DTO
    /// </summary>
    public class ApiEndpointDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ApiHttpMethod Method { get; set; }
        public string Route { get; set; } = string.Empty;
        public AuthenticationType AuthenticationType { get; set; }
        public string ApiKey { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public List<EndpointParameterDto> Parameters { get; set; } = new();
        public List<EndpointResponseDto> Responses { get; set; } = new();
    }

    /// <summary>
    /// API Endpoint oluşturma DTO
    /// </summary>
    public class CreateApiEndpointDto
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ApiHttpMethod Method { get; set; }
        public string Route { get; set; } = string.Empty;
        public AuthenticationType AuthenticationType { get; set; }
        public string ApiKey { get; set; } = string.Empty;
        public string Version { get; set; } = "v1";
    }

    /// <summary>
    /// Endpoint parametre DTO
    /// </summary>
    public class EndpointParameterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// Endpoint yanıt DTO
    /// </summary>
    public class EndpointResponseDto
    {
        public int Id { get; set; }
        public int StatusCode { get; set; }
        public string DataType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}

