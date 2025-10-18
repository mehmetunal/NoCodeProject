using NoCodePlatform.Web.Domain.Entities;

namespace NoCodePlatform.Web.Domain.Interfaces
{
    /// <summary>
    /// Project repository interface - Proje özel metotlar
    /// </summary>
    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId);
        Task<IEnumerable<Project>> GetActiveProjectsAsync();
        Task<IEnumerable<Project>> GetProjectsWithRelationsAsync(string userId);
    }
}

