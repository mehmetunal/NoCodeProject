using NoCodePlatform.Web.Domain.Common;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Veritabanı tablo entity - Her tablo tanımı
    /// </summary>
    public class DatabaseTable : BaseEntity
    {
        public int DatabaseSchemaId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string Columns { get; set; } = string.Empty; // JSON formatında kolon bilgileri
        public string PrimaryKey { get; set; } = string.Empty;
        public string ForeignKeys { get; set; } = string.Empty; // JSON formatında foreign key bilgileri
        
        // Navigation Properties
        public virtual DatabaseSchema? DatabaseSchema { get; set; }
    }
}

