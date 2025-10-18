using Microsoft.AspNetCore.Mvc;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Controllers
{
    public class EndpointController : Controller
    {
        private readonly IApiEndpointService _endpointService;
        private readonly IProjectService _projectService;

        public EndpointController(IApiEndpointService endpointService, IProjectService projectService)
        {
            _endpointService = endpointService;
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
                var endpoints = await _endpointService.GetEndpointsByProjectIdAsync(projectId.Value);
                return View(endpoints);
            }

            return View(new List<ApiEndpointDto>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateApiEndpointDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var endpoint = await _endpointService.CreateEndpointAsync(dto);
            return RedirectToAction(nameof(Index), new { projectId = dto.ProjectId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int projectId)
        {
            await _endpointService.DeleteEndpointAsync(id);
            return RedirectToAction(nameof(Index), new { projectId });
        }
    }
}

