using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Application.Interfaces
{
    /// <summary>
    /// Proje servisi interface
    /// </summary>
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<IEnumerable<ProjectDto>> GetProjectsByUserIdAsync(string userId);
        Task<ProjectDto?> GetProjectByIdAsync(int id);
        Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
        Task UpdateProjectAsync(UpdateProjectDto dto);
        Task DeleteProjectAsync(int id);
        Task<bool> ProjectExistsAsync(int id);
    }
}

