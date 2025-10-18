using Microsoft.EntityFrameworkCore;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;
using NoCodePlatform.Web.Infrastructure.Data;

namespace NoCodePlatform.Web.Infrastructure.Repositories
{
    /// <summary>
    /// API Endpoint repository implementasyonu
    /// </summary>
    public class ApiEndpointRepository : Repository<ApiEndpoint>, IApiEndpointRepository
    {
        public ApiEndpointRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ApiEndpoint>> GetEndpointsByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Where(e => e.ProjectId == projectId && e.IsActive)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<ApiEndpoint?> GetEndpointWithParametersAsync(int endpointId)
        {
            return await _dbSet
                .Include(e => e.Parameters)
                .Include(e => e.Responses)
                .FirstOrDefaultAsync(e => e.Id == endpointId && e.IsActive);
        }
    }
}

