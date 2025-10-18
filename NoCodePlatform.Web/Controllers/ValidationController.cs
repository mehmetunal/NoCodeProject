using Microsoft.AspNetCore.Mvc;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Controllers
{
    public class ValidationController : Controller
    {
        private readonly IValidationRuleService _validationService;
        private readonly IProjectService _projectService;

        public ValidationController(IValidationRuleService validationService, IProjectService projectService)
        {
            _validationService = validationService;
            _projectService = projectService;
        }

        public async Task<IActionResult> Index(int? projectId)
        {
            // Tüm projeleri al (dropdown için)
            var projects = await _projectService.GetAllProjectsAsync();
            ViewBag.Projects = projects;
            ViewBag.ProjectId = projectId;

            if (projectId.HasValue)
            {
                var rules = await _validationService.GetRulesByProjectIdAsync(projectId.Value);
                return View(rules);
            }

            return View(new List<ValidationRuleDto>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateValidationRuleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var rule = await _validationService.CreateRuleAsync(dto);
            return RedirectToAction(nameof(Index), new { projectId = dto.ProjectId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int projectId)
        {
            await _validationService.DeleteRuleAsync(id);
            return RedirectToAction(nameof(Index), new { projectId });
        }
    }
}

