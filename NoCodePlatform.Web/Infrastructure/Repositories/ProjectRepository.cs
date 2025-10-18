using Microsoft.EntityFrameworkCore;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;
using NoCodePlatform.Web.Infrastructure.Data;

namespace NoCodePlatform.Web.Infrastructure.Repositories
{
    /// <summary>
    /// Project repository implementasyonu
    /// </summary>
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId)
        {
            return await _dbSet
                .Where(p => p.UserId == userId && p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _dbSet
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsWithRelationsAsync(string userId)
        {
            return await _dbSet
                .Include(p => p.Diagrams)
                .Include(p => p.DatabaseSchemas)
                .Include(p => p.ApiEndpoints)
                .Include(p => p.Views)
                .Include(p => p.BusinessFlows)
                .Where(p => p.UserId == userId && p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }
    }
}

