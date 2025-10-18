namespace NoCodePlatform.Web.Application.DTOs
{
    /// <summary>
    /// Database Schema DTO
    /// </summary>
    public class DatabaseSchemaDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<DatabaseTableDto> Tables { get; set; } = new();
    }

    /// <summary>
    /// Database Table DTO
    /// </summary>
    public class DatabaseTableDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public List<TableColumnDto> Columns { get; set; } = new();
        public string PrimaryKey { get; set; } = string.Empty;
        public List<ForeignKeyDto> ForeignKeys { get; set; } = new();
    }

    /// <summary>
    /// Tablo kolon DTO
    /// </summary>
    public class TableColumnDto
    {
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public bool IsNullable { get; set; }
        public bool IsPrimaryKey { get; set; }
        public bool IsIdentity { get; set; }
        public int? MaxLength { get; set; }
    }

    /// <summary>
    /// Foreign Key DTO
    /// </summary>
    public class ForeignKeyDto
    {
        public string ColumnName { get; set; } = string.Empty;
        public string ReferencedTable { get; set; } = string.Empty;
        public string ReferencedColumn { get; set; } = string.Empty;
    }
}

