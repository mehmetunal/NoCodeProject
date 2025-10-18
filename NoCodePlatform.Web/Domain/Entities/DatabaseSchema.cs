using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Veritabanı şema entity - Tablo ve ilişki tanımları
    /// </summary>
    public class DatabaseSchema : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TablesJson { get; set; } = string.Empty; // JSON formatında tablo bilgileri (TableDto listesi)
        public string ConnectionsJson { get; set; } = string.Empty; // JSON formatında ilişki bilgileri (ConnectionDto listesi)
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
        public virtual ICollection<DatabaseTable> DatabaseTables { get; set; } = new List<DatabaseTable>();
    }
}

