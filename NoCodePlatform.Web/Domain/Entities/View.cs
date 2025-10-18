using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// View entity - UI/Sayfa tasarımları
    /// </summary>
    public class View : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Components { get; set; } = string.Empty; // JSON formatında component listesi
        public string Layout { get; set; } = string.Empty; // JSON formatında layout bilgisi
        public string Template { get; set; } = string.Empty; // E-ticaret, Panel, Blog, etc.
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
    }
}

