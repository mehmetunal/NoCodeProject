namespace NoCodePlatform.Web.Application.DTOs
{
    // Diagram kaydetme için DTO
    public class SaveDiagramDto
    {
        public int ProjectId { get; set; }
        public List<TableDto> Tables { get; set; } = new();
        public List<ConnectionDto> Connections { get; set; } = new();
    }

    // Tablo bilgisi
    public class TableDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public List<ColumnDto> Columns { get; set; } = new();
    }

    // Kolon bilgisi
    public class ColumnDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? DefaultValue { get; set; }
        public bool IsPrimaryKey { get; set; }
        public bool IsNullable { get; set; }
    }

    // İlişki bilgisi
    public class ConnectionDto
    {
        public long From { get; set; }
        public long To { get; set; }
        public string FromColumn { get; set; } = string.Empty;
        public string ToColumn { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "one-to-one" veya "one-to-many"
    }

    // Diagram yükleme için DTO
    public class DiagramDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public List<TableDto> Tables { get; set; } = new();
        public List<ConnectionDto> Connections { get; set; } = new();
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}

