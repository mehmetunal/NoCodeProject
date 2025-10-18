using NoCodePlatform.Web.Domain.Common;
using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Diyagram entity - Database, API, View, Business Flow diyagramları
    /// </summary>
    public class Diagram : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DiagramType Type { get; set; } = DiagramType.Database;
        public string Data { get; set; } = string.Empty; // JSON formatında diyagram verisi
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
    }
}

