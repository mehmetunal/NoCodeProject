using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Endpoint yanıt entity - API endpoint yanıt tanımları
    /// </summary>
    public class EndpointResponse : BaseEntity
    {
        public int ApiEndpointId { get; set; }
        public int StatusCode { get; set; } // 200, 400, 404, 500, etc.
        public string DataType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Schema { get; set; } = string.Empty; // JSON formatında schema
        
        // Navigation Properties
        public virtual ApiEndpoint? ApiEndpoint { get; set; }
    }
}

