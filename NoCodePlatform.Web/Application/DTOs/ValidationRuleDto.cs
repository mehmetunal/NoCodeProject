using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Application.DTOs
{
    /// <summary>
    /// Validasyon kuralı DTO
    /// </summary>
    public class ValidationRuleDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ValidationDataType DataType { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public bool IsRequired { get; set; }
        public string Pattern { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Validasyon kuralı oluşturma DTO
    /// </summary>
    public class CreateValidationRuleDto
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ValidationDataType DataType { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public bool IsRequired { get; set; }
        public string Pattern { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}

