using NoCodePlatform.Web.Domain.Enums;

namespace NoCodePlatform.Web.Application.DTOs
{
    /// <summary>
    /// Proje DTO - Veri transfer objesi
    /// </summary>
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; }

        // İlişkili veri sayıları
        public int DiagramCount { get; set; }
        public int ApiEndpointCount { get; set; }
        public int ValidationRuleCount { get; set; }
    }

    /// <summary>
    /// Proje oluşturma DTO
    /// </summary>
    public class CreateProjectDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Proje güncelleme DTO
    /// </summary>
    public class UpdateProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; }
    }
}

