using NoCodePlatform.Web.Domain.Common;
using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// API Endpoint entity - REST API endpoint tanımları
    /// </summary>
    public class ApiEndpoint : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ApiHttpMethod Method { get; set; } = ApiHttpMethod.GET;
        public string Route { get; set; } = string.Empty;
        public string RequestModel { get; set; } = string.Empty; // JSON formatında request model
        public string ResponseModel { get; set; } = string.Empty; // JSON formatında response model
        public AuthenticationType AuthenticationType { get; set; } = AuthenticationType.None;
        public string ApiKey { get; set; } = string.Empty;
        public string Version { get; set; } = "v1";
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
        public virtual ICollection<EndpointParameter> Parameters { get; set; } = new List<EndpointParameter>();
        public virtual ICollection<EndpointResponse> Responses { get; set; } = new List<EndpointResponse>();
    }
}

