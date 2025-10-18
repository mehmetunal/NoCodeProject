using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Endpoint parametre entity - API endpoint parametreleri
    /// </summary>
    public class EndpointParameter : BaseEntity
    {
        public int ApiEndpointId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty; // String, Integer, Boolean, etc.
        public bool IsRequired { get; set; }
        public string Description { get; set; } = string.Empty;
        
        // Navigation Properties
        public virtual ApiEndpoint? ApiEndpoint { get; set; }
    }
}

