using NoCodePlatform.Web.Domain.Entities;

namespace NoCodePlatform.Web.Domain.Interfaces
{
    /// <summary>
    /// Validation Rule repository interface
    /// </summary>
    public interface IValidationRuleRepository : IRepository<ValidationRule>
    {
        Task<IEnumerable<ValidationRule>> GetRulesByProjectIdAsync(int projectId);
    }
}

