using Microsoft.AspNetCore.Mvc;
using NoCodePlatform.Web.Application.Interfaces;
using NoCodePlatform.Web.Application.DTOs;

namespace NoCodePlatform.Web.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public async Task<IActionResult> Index()
        {
            // Şimdilik tüm projeleri göster, ileride kullanıcıya göre filtrelenecek
            var projects = await _projectService.GetAllProjectsAsync();
            return View(projects);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            dto.UserId = "admin"; // Şimdilik sabit, ileride auth'dan alınacak
            await _projectService.CreateProjectAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _projectService.DeleteProjectAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

