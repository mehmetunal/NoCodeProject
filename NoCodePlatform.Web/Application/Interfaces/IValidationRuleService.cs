using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Application.Interfaces
{
    /// <summary>
    /// Validasyon kuralı servisi interface
    /// </summary>
    public interface IValidationRuleService
    {
        Task<IEnumerable<ValidationRuleDto>> GetRulesByProjectIdAsync(int projectId);
        Task<ValidationRuleDto?> GetRuleByIdAsync(int id);
        Task<ValidationRuleDto> CreateRuleAsync(CreateValidationRuleDto dto);
        Task UpdateRuleAsync(ValidationRuleDto dto);
        Task DeleteRuleAsync(int id);
    }
}

