using NoCodePlatform.Web.Application.DTOs;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Domain.Entities;
using NoCodePlatform.Web.Domain.Interfaces;

namespace NoCodePlatform.Web.Application.Services
{
    /// <summary>
    /// Validasyon kuralı servisi implementasyonu
    /// </summary>
    public class ValidationRuleService : IValidationRuleService
    {
        private readonly IValidationRuleRepository _ruleRepository;

        public ValidationRuleService(IValidationRuleRepository ruleRepository)
        {
            _ruleRepository = ruleRepository;
        }

        public async Task<IEnumerable<ValidationRuleDto>> GetRulesByProjectIdAsync(int projectId)
        {
            var rules = await _ruleRepository.GetRulesByProjectIdAsync(projectId);
            return rules.Select(MapToDto);
        }

        public async Task<ValidationRuleDto?> GetRuleByIdAsync(int id)
        {
            var rule = await _ruleRepository.GetByIdAsync(id);
            return rule != null ? MapToDto(rule) : null;
        }

        public async Task<ValidationRuleDto> CreateRuleAsync(CreateValidationRuleDto dto)
        {
            var rule = new ValidationRule
            {
                ProjectId = dto.ProjectId,
                Name = dto.Name,
                DataType = dto.DataType,
                MinLength = dto.MinLength,
                MaxLength = dto.MaxLength,
                IsRequired = dto.IsRequired,
                Pattern = dto.Pattern,
                ErrorMessage = dto.ErrorMessage
            };

            var createdRule = await _ruleRepository.AddAsync(rule);
            return MapToDto(createdRule);
        }

        public async Task UpdateRuleAsync(ValidationRuleDto dto)
        {
            var rule = await _ruleRepository.GetByIdAsync(dto.Id);
            if (rule == null)
                throw new KeyNotFoundException($"Validasyon kuralı bulunamadı: {dto.Id}");

            rule.Name = dto.Name;
            rule.DataType = dto.DataType;
            rule.MinLength = dto.MinLength;
            rule.MaxLength = dto.MaxLength;
            rule.IsRequired = dto.IsRequired;
            rule.Pattern = dto.Pattern;
            rule.ErrorMessage = dto.ErrorMessage;

            await _ruleRepository.UpdateAsync(rule);
        }

        public async Task DeleteRuleAsync(int id)
        {
            await _ruleRepository.DeleteAsync(id);
        }

        // Helper metot - Entity'den DTO'ya dönüşüm
        private static ValidationRuleDto MapToDto(ValidationRule rule)
        {
            return new ValidationRuleDto
            {
                Id = rule.Id,
                ProjectId = rule.ProjectId,
                Name = rule.Name,
                DataType = rule.DataType,
                MinLength = rule.MinLength,
                MaxLength = rule.MaxLength,
                IsRequired = rule.IsRequired,
                Pattern = rule.Pattern,
                ErrorMessage = rule.ErrorMessage
            };
        }
    }
}

