using NoCodePlatform.Web.Domain.Common;
using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Proje entity - Her kullanıcının birden fazla projesi olabilir
    /// </summary>
    public class Project : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; } = ProjectStatus.Active;

        // Navigation Properties
        public virtual ICollection<Diagram> Diagrams { get; set; } = new List<Diagram>();
        public virtual ICollection<DatabaseSchema> DatabaseSchemas { get; set; } = new List<DatabaseSchema>();
        public virtual ICollection<ApiEndpoint> ApiEndpoints { get; set; } = new List<ApiEndpoint>();
        public virtual ICollection<View> Views { get; set; } = new List<View>();
        public virtual ICollection<BusinessFlow> BusinessFlows { get; set; } = new List<BusinessFlow>();
    }
}

