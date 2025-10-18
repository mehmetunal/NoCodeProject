using NoCodePlatform.Web.Domain.Common;
using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Domain.Entities
{
    /// <summary>
    /// Validasyon kuralı entity - Form validasyon kuralları
    /// </summary>
    public class ValidationRule : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ValidationDataType DataType { get; set; } = ValidationDataType.Text;
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public bool IsRequired { get; set; }
        public string Pattern { get; set; } = string.Empty; // Regex pattern
        public string ErrorMessage { get; set; } = string.Empty;
        
        // Navigation Properties
        public virtual Project? Project { get; set; }
    }
}

