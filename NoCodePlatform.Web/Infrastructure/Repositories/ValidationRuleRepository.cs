using Microsoft.EntityFrameworkCore;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;
using NoCodePlatform.Web.Infrastructure.Data;

namespace NoCodePlatform.Web.Infrastructure.Repositories
{
    /// <summary>
    /// Validation Rule repository implementasyonu
    /// </summary>
    public class ValidationRuleRepository : Repository<ValidationRule>, IValidationRuleRepository
    {
        public ValidationRuleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ValidationRule>> GetRulesByProjectIdAsync(int projectId)
        {
            return await _dbSet
                .Where(r => r.ProjectId == projectId && r.IsActive)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }
    }
}

