using NoCodePlatform.Web.Application.DTOs;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;

namespace NoCodePlatform.Web.Application.Services
{
    /// <summary>
    /// Proje servisi implementasyonu
    /// </summary>
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _projectRepository.GetAllAsync();
            return projects.Select(MapToDto);
        }

        public async Task<IEnumerable<ProjectDto>> GetProjectsByUserIdAsync(string userId)
        {
            var projects = await _projectRepository.GetProjectsByUserIdAsync(userId);
            return projects.Select(MapToDto);
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            return project != null ? MapToDto(project) : null;
        }

        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = dto.UserId
            };

            var createdProject = await _projectRepository.AddAsync(project);
            return MapToDto(createdProject);
        }

        public async Task UpdateProjectAsync(UpdateProjectDto dto)
        {
            var project = await _projectRepository.GetByIdAsync(dto.Id);
            if (project == null)
                throw new KeyNotFoundException($"Proje bulunamadı: {dto.Id}");

            project.Name = dto.Name;
            project.Description = dto.Description;
            project.Status = dto.Status;

            await _projectRepository.UpdateAsync(project);
        }

        public async Task DeleteProjectAsync(int id)
        {
            await _projectRepository.DeleteAsync(id);
        }

        public async Task<bool> ProjectExistsAsync(int id)
        {
            return await _projectRepository.ExistsAsync(id);
        }

        // Helper metot - Entity'den DTO'ya dönüşüm
        private static ProjectDto MapToDto(Project project)
        {
            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                UserId = project.UserId,
                Status = project.Status,
                CreatedDate = project.CreatedDate,
                UpdatedDate = project.UpdatedDate,
                IsActive = project.IsActive,
                DiagramCount = project.Diagrams?.Count ?? 0,
                ApiEndpointCount = project.ApiEndpoints?.Count ?? 0,
                ValidationRuleCount = 0 // Bu projeye bağlı değil, ayrı sorgulanmalı
            };
        }
    }
}

