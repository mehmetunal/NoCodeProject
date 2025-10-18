using Microsoft.AspNetCore.Mvc;
using NoCodePlatform.Web.Application.DTOs;
using NoCodePlatform.Web.Application.Interfaces;

namespace NoCodePlatform.Web.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IDiagramService _diagramService;

        public DatabaseController(IProjectService projectService, IDiagramService diagramService)
        {
            _projectService = projectService;
            _diagramService = diagramService;
        }

        public async Task<IActionResult> Index(int? projectId)
        {
            // Tüm projeleri al (dropdown için)
            var projects = await _projectService.GetAllProjectsAsync();
            ViewBag.Projects = projects;
            ViewBag.SelectedProjectId = projectId;

            return View();
        }

        /// <summary>
        /// Diagram'ı kaydeder
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveDiagram([FromBody] SaveDiagramDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Geçersiz veri!" });
                }

                var result = await _diagramService.SaveDiagramAsync(dto);
                return Ok(new { success = true, message = "Diagram başarıyla kaydedildi!", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        /// <summary>
        /// Projeye ait diagram'ı yükler
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDiagram(int projectId)
        {
            try
            {
                var diagram = await _diagramService.GetDiagramByProjectIdAsync(projectId);
                
                if (diagram == null)
                {
                    return Ok(new { success = true, data = (DiagramDto?)null });
                }

                return Ok(new { success = true, data = diagram });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        /// <summary>
        /// Diagram'ı siler
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> DeleteDiagram(int diagramId)
        {
            try
            {
                var result = await _diagramService.DeleteDiagramAsync(diagramId);
                
                if (result)
                {
                    return Ok(new { success = true, message = "Diagram başarıyla silindi!" });
                }

                return NotFound(new { success = false, message = "Diagram bulunamadı!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }
    }
}

