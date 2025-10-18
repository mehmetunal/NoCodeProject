using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// İş akışı entity - Business logic flow tanımları
    /// </summary>
    public class BusinessFlow : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FlowData { get; set; } = string.Empty; // JSON formatında flow diagram verisi
        public string Triggers { get; set; } = string.Empty; // JSON formatında trigger bilgileri
        public string Actions { get; set; } = string.Empty; // JSON formatında action bilgileri
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
    }
}

